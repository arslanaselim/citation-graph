using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace ArticleGraphAnalysisApp
{
    public partial class AnalizFormu : Form
    {
        // Global veri
        private GraphModel globalGraph;

        // Bu pencerede şu an görünür olanlar
        private List<Node> visibleNodes = new List<Node>();

        // Düğümlerin BU PENCEREDEKİ konumları
        private Dictionary<Node, PointF> nodePositions = new Dictionary<Node, PointF>();


        // Hangi düğümün hangi renkte olacağını tutan sözlük
        private Dictionary<Node, Color> nodeColors = new Dictionary<Node, Color>();
        // -----------------------------------

        // Görsel Ayarlar
        private float zoomScale = 1.0f;
        private Node hoveredNode = null;
        private Random rnd = new Random();

        private bool isUndirectedView = false;


        public AnalizFormu(GraphModel graph, Node startNode)
        {
            InitializeComponent();
            globalGraph = graph;

            // Olayları Bağla
            pbSubGraph.Paint += PbSubGraph_Paint;
            pbSubGraph.MouseClick += PbSubGraph_MouseClick;
            pbSubGraph.MouseMove += PbSubGraph_MouseMove;

            // Zoom için dış panel (pnlCanvas) kontrolü
            if (Controls.Find("pnlCanvas", true).Length > 0)
                ((Panel)Controls.Find("pnlCanvas", true)[0]).MouseWheel += AnalizFormu_MouseWheel;

            InitializeGraph(startNode);
        }

        private void InitializeGraph(Node startNode)
        {
            pbSubGraph.Width = 2000;
            pbSubGraph.Height = 2000;

            visibleNodes.Add(startNode);
            nodePositions[startNode] = new PointF(pbSubGraph.Width / 2, pbSubGraph.Height / 2);

            // Başlangıç düğümü Kırmızı olsun (Kaydetmesek de ExpandNode düzeltecek ama olsun)
            nodeColors[startNode] = Color.Red;

            ExpandNode(startNode);
        }

        private void ExpandNode(Node center)
        {
            // 1. ÖNCE: Mevcutları Maviye Çek
            foreach (var node in visibleNodes)
            {
                nodeColors[node] = Color.LightBlue;
            }

            // 2. Tıklananı Kırmızı Yap
            nodeColors[center] = Color.Red;

            // Hesaplamayı yap
            var result = globalGraph.CalculateHIndexMetrics(center);
            PointF centerPos = nodePositions[center];
            bool anyAdded = false;

            foreach (var neighbor in result.hCore)
            {
                if (!visibleNodes.Contains(neighbor))
                {
                    visibleNodes.Add(neighbor);
                    anyAdded = true;

                    // Yeni gelen Turuncu olsun
                    nodeColors[neighbor] = Color.Orange;


                    PointF bestPos = PointF.Empty;
                    bool spotFound = false;
                    int attempts = 0; // Sonsuz döngüye girmesin diye deneme sınırı

                    // En fazla 50 kere denesin, boş yer arayıp dursun
                    while (!spotFound && attempts < 50)
                    {
                        attempts++;

                        // Rastgele bir konum üret
                        double angle = rnd.NextDouble() * Math.PI * 2;
                        double dist = 100 + rnd.Next(150); // 100 ile 250 arası uzaklık
                        float nx = centerPos.X + (float)(Math.Cos(angle) * dist);
                        float ny = centerPos.Y + (float)(Math.Sin(angle) * dist);
                        PointF candidate = new PointF(nx, ny);

                        // Şimdi kontrol et: Bu 'candidate' noktası diğerlerine çok yakın mı?
                        bool collision = false;
                        foreach (var existingNode in visibleNodes)
                        {
                            // Kendisiyle kıyaslama
                            if (existingNode == neighbor) continue;

                            // Henüz konumu atanmamışsa geç
                            if (!nodePositions.ContainsKey(existingNode)) continue;

                            PointF p = nodePositions[existingNode];

                            // Mesafe hesabı
                            float dx = candidate.X - p.X;
                            float dy = candidate.Y - p.Y;
                            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

                            // Eğer 60 pikselden yakınsa çarpışma var demektir!
                            // (Düğüm çapı 40px + 20px boşluk payı)
                            if (distance < 60)
                            {
                                collision = true;
                                break; // Bu deneme yandı, döngüden çık
                            }
                        }

                        // Eğer kimseye çarpmadıysa burası güvenlidir
                        if (!collision)
                        {
                            bestPos = candidate;
                            spotFound = true;
                        }
                    }

                    // Eğer 50 denemede bile yer bulamazsa (çok kalabalıksa) son bulduğu yere koy
                    if (!spotFound)
                    {
                        // Rastgele bir yere koy gitsin, yapacak bir şey yok
                        double angle = rnd.NextDouble() * Math.PI * 2;
                        double dist = 200;
                        bestPos = new PointF(centerPos.X + (float)(Math.Cos(angle) * dist),
                                             centerPos.Y + (float)(Math.Sin(angle) * dist));
                    }

                    nodePositions[neighbor] = bestPos;
                    // ---------------------------------------------
                }
            }

            pbSubGraph.Invalidate();
            UpdateStatistics();

            string msg = $"Makale: {center.Article.Id}\nH-Index: {result.hIndex}\nH-Median: {result.hMedian}\n" +
                         $"Eklenen Yeni Düğüm: {(anyAdded ? "Var (Turuncu)" : "Yok")}";

            MessageBox.Show(msg, "Analiz Sonucu");
        }

        private void UpdateStatistics()
        {
            int totalNodes = visibleNodes.Count;
            int totalEdges = 0;

            Node mostCited = null; int maxCitedVal = -1;
            Node mostRef = null; int maxRefVal = -1;

            Dictionary<Node, int> localInDegree = new Dictionary<Node, int>();
            Dictionary<Node, int> localOutDegree = new Dictionary<Node, int>();

            foreach (var n in visibleNodes) { localInDegree[n] = 0; localOutDegree[n] = 0; }

            foreach (var source in visibleNodes)
            {
                foreach (var edge in source.OutgoingEdges)
                {
                    if (visibleNodes.Contains(edge.Target) && edge.Type == EdgeType.Citation)
                    {
                        totalEdges++;
                        localOutDegree[source]++;
                        localInDegree[edge.Target]++;
                    }
                }
            }

            foreach (var n in visibleNodes)
            {
                if (localInDegree[n] > maxCitedVal) { maxCitedVal = localInDegree[n]; mostCited = n; }
                if (localOutDegree[n] > maxRefVal) { maxRefVal = localOutDegree[n]; mostRef = n; }
            }

            string stats = $"--- GÖRÜNÜR GRAF İSTATİSTİKLERİ ---\n\n" +
                           $"Düğüm Sayısı: {totalNodes}\n" +
                           $"Toplam Kenar: {totalEdges}\n\n" +
                           $"En Çok Atıf Alan:\n{(mostCited?.Article.Id ?? "-")}\n(Sayısı: {maxCitedVal})\n\n" +
                           $"En Çok Atıf Veren:\n{(mostRef?.Article.Id ?? "-")}\n(Sayısı: {maxRefVal})";

            if (Controls.Find("lblStats", true).Length > 0)
                Controls.Find("lblStats", true)[0].Text = stats;
        }

        private void PbSubGraph_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.ScaleTransform(zoomScale, zoomScale);

            // 1. KENARLARI ÇİZ
            // 1. KENARLARI ÇİZ
            Pen arrowPen = new Pen(Color.Black, 1); // Önce DÜZ ÇİZGİ olarak oluştur

            // Eğer Yönsüz Modda DEĞİLSEK (Normal moddaysak), o zaman ok ucu tak
            if (!isUndirectedView)
            {
                arrowPen.CustomEndCap = new AdjustableArrowCap(3, 3, true);
            }


            foreach (var node in visibleNodes)
            {
                PointF p1 = nodePositions[node];

                foreach (var edge in node.OutgoingEdges)
                {
                    if (visibleNodes.Contains(edge.Target))
                    {
                        PointF p2 = nodePositions[edge.Target];

                        // Ok ucu hesaplama
                        float dx = p2.X - p1.X;
                        float dy = p2.Y - p1.Y;
                        float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                        float radius = 20;

                        if (dist > radius)
                        {
                            float ratio = (dist - radius) / dist;
                            PointF newP2 = new PointF(p1.X + dx * ratio, p1.Y + dy * ratio);

                            if (edge.Type == EdgeType.Citation)
                                e.Graphics.DrawLine(arrowPen, p1, newP2);
                        }
                    }
                }
            }

            // 2. DÜĞÜMLERİ ÇİZ
            foreach (var node in visibleNodes)
            {
                PointF pos = nodePositions[node];
                float r = 20;

                // --- RENK SEÇİMİ (BURASI DEĞİŞTİ) ---
                Color baseColor = Color.LightBlue; // Varsayılan Mavi

                // Sözlükte rengi varsa onu kullan
                if (nodeColors.ContainsKey(node))
                {
                    baseColor = nodeColors[node];
                }

                // Fare üzerindeyse SARI yap, değilse kendi rengini kullan
                Brush b = (node == hoveredNode) ? Brushes.Yellow : new SolidBrush(baseColor);
                // ------------------------------------

                e.Graphics.FillEllipse(b, pos.X - r, pos.Y - r, r * 2, r * 2);
                e.Graphics.DrawEllipse(Pens.Black, pos.X - r, pos.Y - r, r * 2, r * 2);

                string lbl = node.Article.Id.Length > 5 ? node.Article.Id.Substring(node.Article.Id.Length - 5) : node.Article.Id;
                e.Graphics.DrawString(lbl, SystemFonts.DefaultFont, Brushes.Black, pos.X - 10, pos.Y - 5);
            }

            // 3. Tooltip
            // AnalizFormu.cs -> PbSubGraph_Paint içinde:

            // 3. Tooltip
            if (hoveredNode != null)
            {
                // --- BURAYI GÜNCELLİYORUZ ---
                string info = $"ID: {hoveredNode.Article.Id}\n" +
                              $"Title: {hoveredNode.Article.Title}\n" +
                              $"Citations: {hoveredNode.Article.CitationCount}\n" + // Atıfı da ekleyelim, faydalı
                              $"Betweenness: {hoveredNode.CentralityScore:F2}";      // <-- EKLENEN SATIR
                                                                                     // ----------------------------

                // Kodun geri kalanı (MeasureString, DrawRectangle vs.) AYNEN KALIYOR...
                SizeF size = e.Graphics.MeasureString(info, SystemFonts.DefaultFont);
                PointF pos = nodePositions[hoveredNode];

                RectangleF rect = new RectangleF(pos.X + 25, pos.Y - 10, size.Width + 5, size.Height + 5);
                e.Graphics.FillRectangle(Brushes.White, rect);
                e.Graphics.DrawRectangle(Pens.Black, Rectangle.Round(rect));
                e.Graphics.DrawString(info, SystemFonts.DefaultFont, Brushes.Black, rect.X, rect.Y);
            }
        }

        private void PbSubGraph_MouseClick(object sender, MouseEventArgs e)
        {
            if (hoveredNode != null)
            {
                // Tıklayınca Genişlet (Yeni renk mantığıyla)
                ExpandNode(hoveredNode);
            }
        }

        private void PbSubGraph_MouseMove(object sender, MouseEventArgs e)
        {
            float mx = e.X / zoomScale;
            float my = e.Y / zoomScale;
            bool found = false;

            foreach (var node in visibleNodes)
            {
                PointF pos = nodePositions[node];
                float dx = mx - pos.X;
                float dy = my - pos.Y;
                if (dx * dx + dy * dy < 400)
                {
                    hoveredNode = node;
                    found = true;
                    break;
                }
            }
            if (!found) hoveredNode = null;
            pbSubGraph.Invalidate();
        }

        private void AnalizFormu_MouseWheel(object sender, MouseEventArgs e)
        {
            if (Control.ModifierKeys == Keys.Control)
            {
                if (e.Delta > 0) zoomScale += 0.1f;
                else zoomScale -= 0.1f;
                if (zoomScale < 0.1f) zoomScale = 0.1f;

                int size = (int)(2000 * zoomScale);
                pbSubGraph.Width = size;
                pbSubGraph.Height = size;

                pbSubGraph.Invalidate();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // Sadece ekrandaki düğümler arasında, YÖNSÜZ komşulukları bulur
        private List<Node> GetLocalUndirectedNeighbors(Node n)
        {
            List<Node> neighbors = new List<Node>();

            // 1. Giden Kenarlar (Hedef ekranda mı?)
            foreach (var edge in n.OutgoingEdges)
            {
                if (visibleNodes.Contains(edge.Target) && !neighbors.Contains(edge.Target))
                {
                    neighbors.Add(edge.Target);
                }
            }

            // 2. Gelen Kenarlar (Kaynak ekranda mı?) -> Yönsüz olduğu için bunu da alıyoruz
            foreach (var edge in n.IncomingEdges)
            {
                if (visibleNodes.Contains(edge.Source) && !neighbors.Contains(edge.Source))
                {
                    neighbors.Add(edge.Source);
                }
            }

            return neighbors;
        }

        private void btnBetweenness_Click(object sender, EventArgs e)
        {
            if (visibleNodes.Count == 0) return;
            var sortedList = visibleNodes.OrderByDescending(n => n.CentralityScore).ToList();
            string report = "--- MERKEZİLİK SKORLARI ---\n\n";
            int count = 0;
            foreach (var n in sortedList)
            {
                if (count >= 15) break; // İlk 15 tanesi yeter
                report += $"{n.Article.Id}\n Skor: {n.CentralityScore:F2}\n\n";
                count++;
            }

            // lblStats label'ına yazdır
            if (Controls.Find("lblStats", true).Length > 0)
                Controls.Find("lblStats", true)[0].Text = report;
            // --------------------------------

            // --- BRANDES ALGORİTMASI (YEREL/LOCAL) ---
            // Sadece visibleNodes üzerinde çalışacak.

            Dictionary<Node, double> scores = new Dictionary<Node, double>();
            foreach (var n in visibleNodes) scores[n] = 0.0;

            foreach (var s in visibleNodes)
            {
                Stack<Node> S = new Stack<Node>();
                Dictionary<Node, List<Node>> P = new Dictionary<Node, List<Node>>();
                Dictionary<Node, int> sigma = new Dictionary<Node, int>();
                Dictionary<Node, int> d = new Dictionary<Node, int>();

                foreach (var t in visibleNodes)
                {
                    P[t] = new List<Node>();
                    sigma[t] = 0;
                    d[t] = -1;
                }

                sigma[s] = 1;
                d[s] = 0;

                Queue<Node> Q = new Queue<Node>();
                Q.Enqueue(s);

                while (Q.Count > 0)
                {
                    Node v = Q.Dequeue();
                    S.Push(v);

                    // Yönsüz ve sadece yerel komşular
                    foreach (var w in GetLocalUndirectedNeighbors(v))
                    {
                        if (d[w] < 0)
                        {
                            Q.Enqueue(w);
                            d[w] = d[v] + 1;
                        }
                        if (d[w] == d[v] + 1)
                        {
                            sigma[w] += sigma[v];
                            P[w].Add(v);
                        }
                    }
                }

                Dictionary<Node, double> delta = new Dictionary<Node, double>();
                foreach (var t in visibleNodes) delta[t] = 0.0;

                while (S.Count > 0)
                {
                    Node w = S.Pop();
                    foreach (var v in P[w])
                    {
                        double c = ((double)sigma[v] / sigma[w]) * (1.0 + delta[w]);
                        delta[v] += c;
                    }
                    if (w != s) scores[w] += delta[w];
                }
            }

            // --- SONUÇLARI İŞLE ---
            double maxScore = -1;
            Node maxNode = null;

            // Herkesi Gri Yap, Puanları Kaydet
            foreach (var node in visibleNodes)
            {
                nodeColors[node] = Color.LightGray; // Sıfırla

                // Skoru bul
                double score = scores[node] / 2.0; // Yönsüz olduğu için 2'ye böl

                // Tooltip için skoru kaydet
                node.CentralityScore = score;

                if (score > maxScore)
                {
                    maxScore = score;
                    maxNode = node;
                }
            }

            // En yükseği Koyu Kırmızı yap
            if (maxNode != null)
            {
                nodeColors[maxNode] = Color.DarkRed;
            }

            // --- ÖNCE GÖRSELİ GÜNCELLE (MESAJ KUTUSUNDAN ÖNCE) ---
            isUndirectedView = true; // Yönsüz görünüme geç (Okları kaldır)
            pbSubGraph.Invalidate(); // Çizimi tetikle
            pbSubGraph.Refresh();    // Çizimi ANINDA yapmaya zorla (Mesaj kutusu bekletmesin diye)
                                     // -----------------------------------------------------

            // --- SONRA MESAJI GÖSTER ---
            if (maxNode != null)
            {
                MessageBox.Show($"Bu alt grafiğin en merkezi makalesi:\nID: {maxNode.Article.Id}\nSkor: {maxScore:F2}", "Betweenness Sonucu");
            }
        }

        private void btnKCore_Click(object sender, EventArgs e)
        {
            if (visibleNodes.Count == 0) return;

            if (!int.TryParse(txtKValue.Text, out int k))
            {
                MessageBox.Show("Lütfen geçerli bir K sayısı giriniz.");
                return;
            }

            // --- K-CORE ALGORİTMASI (YEREL) ---
            // 1. Geçici olarak dereceleri hesapla
            Dictionary<Node, int> degrees = new Dictionary<Node, int>();
            Dictionary<Node, bool> active = new Dictionary<Node, bool>();

            foreach (var n in visibleNodes)
            {
                active[n] = true;
                degrees[n] = GetLocalUndirectedNeighbors(n).Count;
            }

            // 2. İteratif Silme
            bool removed;
            do
            {
                removed = false;
                List<Node> toRemove = new List<Node>();

                foreach (var n in visibleNodes)
                {
                    if (active[n] && degrees[n] < k)
                    {
                        toRemove.Add(n);
                    }
                }

                foreach (var n in toRemove)
                {
                    active[n] = false;
                    removed = true;

                    // Komşuların derecesini düşür
                    foreach (var neighbor in GetLocalUndirectedNeighbors(n))
                    {
                        if (active[neighbor]) degrees[neighbor]--;
                    }
                }

            } while (removed);

            // 3. BOYAMA (İster: Farklı renge boyanarak gösterilmeli)
            int survivorCount = 0;
            foreach (var n in visibleNodes)
            {
                if (active[n])
                {
                    nodeColors[n] = Color.Purple; // K-Core kümesi MOR olsun
                    survivorCount++;
                }
                else
                {
                    nodeColors[n] = Color.LightGray; // Elenenler GRİ olsun
                }
            }

            pbSubGraph.Invalidate();
            MessageBox.Show($"K={k} için K-Core analizi tamamlandı.\n{survivorCount} adet makale kümede kaldı (Mor Renk).", "K-Core Sonucu");
        }

        private void btnResetColor_Click(object sender, EventArgs e)
        {
            // Modu kapat (Oklar geri gelsin)
            isUndirectedView = false;

            foreach (var n in visibleNodes)
            {
                nodeColors[n] = Color.LightBlue; // Veya istediğin varsayılan renk
            }
            pbSubGraph.Invalidate();
        }
    }
}
