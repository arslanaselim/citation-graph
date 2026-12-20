using System;
using System.Collections.Generic;
using System.Linq; // For simple Max/Sum operations
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ArticleGraphAnalysisApp
{
    public partial class Form1 : Form
    {
        // Global variables to hold data
        GraphModel graph;
        // Fare imlecinin o an üzerinde durduğu düğümü tutar.
        private Node hoveredNode = null;
        // Zoom işlemleri için değişkenler
        private float zoomScale = 1.0f; // Yeni zoom değişkenimiz

        // Görüntüleme modu: True ise oklar gizlenir (Yönsüz), False ise oklar görünür
        private bool isUndirectedView = false;

        public Form1()
        {
            InitializeComponent();
            graph = new GraphModel();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            // Mouse Tekerleği olayını PictureBox'a elle bağlıyoruz
            this.pbGraph.MouseWheel += PbGraph_MouseWheel;

            // Load JSON automatically on startup for testing, or via a button
            LoadDataAndBuildGraph();
        }
        private void PbGraph_MouseWheel(object sender, MouseEventArgs e)
        {
            // Sadece CTRL tuşuna basılıysa çalışsın
            if (Control.ModifierKeys == Keys.Control)
            {
                // Geçici bir değişkende hesapla, hemen atama yapma
                float proposedZoom = zoomScale;

                if (e.Delta > 0)
                    proposedZoom += 0.1f; // Yakınlaş
                else
                    proposedZoom -= 0.1f; // Uzaklaş


                // Asla 0.1'in altına inmesine izin verme!
                // Eğer 0 veya negatif olursa matris çöker, program donar.
                if (proposedZoom < 0.1f)
                {
                    proposedZoom = 0.1f;
                }
                // -------------------------------------------

                if (graph != null)
                {
                    // Baz boyutu hesapla (Düğüm sayısına göre sabit bir değer)

                    int contentSize = Math.Max(800, graph.Nodes.Count * 25);


                    // Yeni piksel boyutunu hesapla
                    long newPixelSize = (long)(contentSize * proposedZoom);


                    // 20.000 pikseli geçmesin (Donmayı önlemek için)
                    if (newPixelSize > 20000)
                    {
                        // Eğer büyütmeye çalışıyorsa izin verme, çık.
                        if (e.Delta > 0) return;
                    }
                    // -------------------------------------

                    // Her şey güvenliyse onayla
                    zoomScale = proposedZoom;

                    pbGraph.Width = (int)newPixelSize;
                    pbGraph.Height = (int)newPixelSize;
                }

                pbGraph.Invalidate();
            }
        }
        private void LoadDataAndBuildGraph()
        {
            JsonHelper helper = new JsonHelper();
            List<Article> rawArticles = helper.LoadJsonFile();

            if (rawArticles == null || rawArticles.Count == 0) return;

            graph.CreateGraph(rawArticles);
            CalculateAndShowStatistics();


            // Düğüm sayısına göre tuval boyutunu ayarla
            int nodeCount = graph.Nodes.Count;

            // Eğer az veri varsa normal boyut (örn: 800x600)
            // Eğer çok veri varsa (1000 gibi), devasa boyut (örn: 4000x4000)
            // Formül: Her düğüme kabaca yer açmak için kat sayı kullanıyoruz.
            int newSize = Math.Max(800, nodeCount * 20);

            zoomScale = 1.0f; // Zoom'u sıfırla

            // PictureBox boyutunu güncelle
            pbGraph.Width = newSize;
            pbGraph.Height = newSize;

            // ------------------------------------------------

            CalculateNodePositions(); // Yeni boyuta göre hesaplayacak
            pbGraph.Invalidate();
        }

        private void CalculateAndShowStatistics()
        {
            int totalNodes = graph.Nodes.Count;

            // Count only Black edges (Citations)
            int totalCitations = 0;
            foreach (var node in graph.Nodes)
            {
                // Count edges where Type is Citation
                totalCitations += node.OutgoingEdges.Count(e => e.Type == EdgeType.Citation);
            }

            // Find Most Cited Paper (Highest In-Degree of Citations)
            Node mostCitedNode = null;
            int maxCitationsReceived = -1;

            // Find Paper with Most References Given (Highest Out-Degree of Citations)
            Node mostRefNode = null;
            int maxRefsGiven = -1;

            foreach (var node in graph.Nodes)
            {
                // --- Logic for Most Cited (Incoming Black Edges) ---
                // We stored citation count in Article.CitationCount during graph build
                if (node.Article.CitationCount > maxCitationsReceived)
                {
                    maxCitationsReceived = node.Article.CitationCount;
                    mostCitedNode = node;
                }

                // --- Logic for Most References Given (Outgoing Black Edges) ---
                int outgoingCitations = 0;
                foreach (var edge in node.OutgoingEdges)
                {
                    if (edge.Type == EdgeType.Citation) outgoingCitations++;
                }

                if (outgoingCitations > maxRefsGiven)
                {
                    maxRefsGiven = outgoingCitations;
                    mostRefNode = node;
                }
            }


            if (lblTotalArticles != null)
                lblTotalArticles.Text = $"Total Articles: {totalNodes}";

            if (lblTotalCitations != null)
                lblTotalCitations.Text = $"Total Citations: {totalCitations}";

            if (mostCitedNode != null && lblMostCited != null)
                lblMostCited.Text = $"Most Cited: {mostCitedNode.Article.Id} ({maxCitationsReceived})";

            if (mostRefNode != null && lblMostRef != null)
                lblMostRef.Text = $"Most References Given: {mostRefNode.Article.Id} ({maxRefsGiven})";
        }

        private void CalculateNodePositions()
        {
            if (graph == null || graph.Nodes.Count == 0) return;

            // Artık merkez PictureBox'ın YENİ boyutuna göre hesaplanmalı
            float centerX = pbGraph.Width / 2;
            float centerY = pbGraph.Height / 2;

            // Kenarlardan biraz boşluk bırak
            float graphRadius = Math.Min(centerX, centerY) - 100;

            int nodeCount = graph.Nodes.Count;
            double angleStep = (2 * Math.PI) / nodeCount;

            // --- DİNAMİK DÜĞÜM BOYUTU ---
            // Eğer 1000 düğüm varsa radius 3-4 olsun, azsa 20 olsun.
            float dynamicRadius = 20;
            if (nodeCount > 100) dynamicRadius = 10;
            if (nodeCount > 500) dynamicRadius = 15;

            for (int i = 0; i < nodeCount; i++)
            {
                Node node = graph.Nodes[i];

                // Yeni boyut ataması
                node.Radius = dynamicRadius;

                double angle = i * angleStep;
                node.X = centerX + (float)(graphRadius * Math.Cos(angle));
                node.Y = centerY + (float)(graphRadius * Math.Sin(angle));
            }
        }

        private void pbGraph_Paint(object sender, PaintEventArgs e)
        {
            // Grafiğimiz henüz yüklenmediyse hiçbir şey yapma
            if (graph == null || graph.Nodes.Count == 0) return;

            // Grafik kalitesini artır (Çizgiler pürüzsüz olsun)
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            // --- EKLENECEK SATIR ---
            e.Graphics.ScaleTransform(zoomScale, zoomScale);
            // -----------------------
            // 1. ADIM: KENARLARI (EDGES) ÇİZ
            // Düğümlerin altında kalsın diye önce bunları çiziyoruz.
            // Form1.cs -> pbGraph_Paint metodu içi:

            foreach (var node in graph.Nodes)
            {
                foreach (var edge in node.OutgoingEdges)
                {
                    // Başlangıç noktası (Kaynak düğümün merkezi)
                    PointF p1 = new PointF(edge.Source.X, edge.Source.Y);

                    // Bitiş noktası (Hedef düğümün merkezi - BAŞLANGIÇTA)
                    PointF p2 = new PointF(edge.Target.X, edge.Target.Y);


                    // Çizgiyi, hedef düğümün yarıçapı kadar geride bitireceğiz.

                    float dx = edge.Target.X - edge.Source.X;
                    float dy = edge.Target.Y - edge.Source.Y;
                    float distance = (float)Math.Sqrt(dx * dx + dy * dy);

                    // Eğer mesafe yarıçaptan büyükse (ki öyledir), bitiş noktasını geri çek
                    if (distance > edge.Target.Radius)
                    {
                        // Oran orantı ile çizgiyi kısaltıyoruz
                        // Hedefin yarıçapı kadar geride dur.
                        float ratio = (distance - edge.Target.Radius) / distance;

                        float newX = edge.Source.X + (dx * ratio);
                        float newY = edge.Source.Y + (dy * ratio);

                        p2 = new PointF(newX, newY);
                    }
                    // ----------------------------------------

                    Pen pen;

                    if (edge.Type == EdgeType.Linear)
                    {
                        pen = new Pen(Color.Green, 1); // 1px incelik daha şık durur

                        // YEŞİL İÇİN OK UCU (Yönsüz modda değilsek)
                        if (!isUndirectedView)
                        {
                            pen.CustomEndCap = new System.Drawing.Drawing2D.AdjustableArrowCap(3, 3, true);
                        }
                    }
                    else
                    {
                        // Siyah (Atıf) Kenarlar
                        pen = new Pen(Color.Black, 1);

                        // SİYAH İÇİN OK UCU
                        if (!isUndirectedView)
                        {
                            pen.CustomEndCap = new System.Drawing.Drawing2D.AdjustableArrowCap(3, 3, true); // 8,8 çok büyüktü, 3,3 daha kibar
                        }
                    }

                    e.Graphics.DrawLine(pen, p1, p2);
                }
            }

            // 2. ADIM: DÜĞÜMLERİ (NODES) ÇİZ
            // Yazı fontu
            Font font = new Font("Arial", 8);
            StringFormat format = new StringFormat();
            format.Alignment = StringAlignment.Center;     // Yatay ortala
            format.LineAlignment = StringAlignment.Center; // Dikey ortala

            foreach (var node in graph.Nodes)
            {
                // Düğümün sol üst köşesi (Çizim daire olduğu için merkezden yarıçap kadar geriye gitmeli)
                float x = node.X - node.Radius;
                float y = node.Y - node.Radius;
                float diameter = node.Radius * 2;

                // Düğümün içi (Renkli kısım)
                Brush brush = new SolidBrush(node.Color);
                e.Graphics.FillEllipse(brush, x, y, diameter, diameter);

                // Düğümün çerçevesi
                e.Graphics.DrawEllipse(Pens.Black, x, y, diameter, diameter);

                // İçindeki ID Yazısı (Kısa olsun diye ID'nin son kısmını yazdıralım, çok uzun olmasın)
                // Örn: "https://.../W213" -> "W213" gibi basit bir gösterim yapalım veya direkt ID.
                // Şimdilik sadece ID'nin son 4 hanesini yazalım sığması için.
                string label = node.Article.Id;
                if (label.Length > 5) label = label.Substring(label.Length - 5);

                e.Graphics.DrawString(label, font, Brushes.Black, node.X, node.Y, format);
            }

            if (hoveredNode != null)
            {
                // Kutunun içinde ne yazacak?
                string info = $"ID: {hoveredNode.Article.Id}\n" +
                              $"Title: {hoveredNode.Article.Title}\n" +
                              $"Year: {hoveredNode.Article.Year}\n" +
                              $"Citations: {hoveredNode.Article.CitationCount}\n" +
                              $"Betweenness: {hoveredNode.CentralityScore:F2}";

                // Yazının boyutuna göre kutu boyutu hesapla
                SizeF size = e.Graphics.MeasureString(info, SystemFonts.DefaultFont);

                // Kutuyu farenin biraz sağına ve aşağısına koyalım
                RectangleF rect = new RectangleF(hoveredNode.X + hoveredNode.Radius + 5,
                                                 hoveredNode.Y - 10,
                                                 size.Width + 10,
                                                 size.Height + 10);

                // Arka planı sarımsı yap, çerçeve çiz
                e.Graphics.FillRectangle(Brushes.LightYellow, rect);
                e.Graphics.DrawRectangle(Pens.Black, Rectangle.Round(rect));

                // Yazıyı içine yaz
                e.Graphics.DrawString(info, SystemFonts.DefaultFont, Brushes.Black, rect.X + 5, rect.Y + 5);
            }
        }

        private void pbGraph_Click(object sender, EventArgs e)
        {

        }

        private void pnlContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pbGraph_MouseMove(object sender, MouseEventArgs e)
        {
            if (graph == null) return;

            bool found = false;

            // Tüm düğümleri kontrol et: Fare bu dairenin içinde mi?
            // Not: Çok fazla düğüm varsa burası yavaşlayabilir ama şimdilik sorun değil.
            foreach (var node in graph.Nodes)
            {
                // Önce farenin gerçek dünyadaki yerini bul (Zoom'a böl)
                float mouseX = e.X / zoomScale;
                float mouseY = e.Y / zoomScale;

                // Sonra hesapla
                float dx = mouseX - node.X;
                float dy = mouseY - node.Y;

                // Mesafe, yarıçaptan küçükse farenin ucu dairenin içindedir.
                if (dx * dx + dy * dy < node.Radius * node.Radius)
                {
                    hoveredNode = node;
                    found = true;
                    break; // Bulduk, diğerlerine bakmaya gerek yok
                }
            }

            // Eğer hiçbir düğümün üzerinde değilsek değişkeni boşalt
            if (!found)
            {
                hoveredNode = null;
            }

            // Ekranı yeniden çizdir ki Tooltip (Bilgi Kutusu) görünsün/kaybolsun
            pbGraph.Invalidate();
        }

        private void pbGraph_MouseClick(object sender, MouseEventArgs e)
        {
            // 1. Eğer boşluğa tıkladıysak hiçbir şey yapma
            if (hoveredNode == null) return;

            // --- ESKİ YÖNTEMİ İPTAL EDİYORUZ (İstersen silebilirsin de) ---
            /*
            var result = graph.CalculateHIndexMetrics(hoveredNode);
            HighlightHCoreNodes(hoveredNode, result.hCore);
            string message = ...
            MessageBox.Show(message, ...);
            */
            // -------------------------------------------------------------

            // --- YENİ YÖNTEM: ANALİZ PENCERESİNİ AÇ ---

            // Yeni formu oluşturuyoruz.
            // (graph: Tüm veriyi gönderiyoruz, hoveredNode: Tıklanan makaleyi gönderiyoruz)
            AnalizFormu analizPenceresi = new AnalizFormu(graph, hoveredNode);

            // Pencerenin başlığına ID yazalım ki karışmasın
            analizPenceresi.Text = "Detaylı Analiz: " + hoveredNode.Article.Id;

            // Pencereyi göster
            analizPenceresi.Show();
        }
        // Seçilen makaleyi ve H-Core kümesini renklendiren metot
        private void HighlightHCoreNodes(Node targetNode, List<Node> hCoreNodes)
        {
            // 1. Önce tüm düğümlerin rengini varsayılana (Sönük Mavi/Gri) döndür
            foreach (var node in graph.Nodes)
            {
                node.Color = Color.LightGray; // Pasif olanlar gri
            }

            // 2. Tıklanan (Hedef) makaleyi KIRMIZI yap
            targetNode.Color = Color.Red;

            // 3. H-Core listesindeki makaleleri TURUNCU yap
            foreach (var coreNode in hCoreNodes)
            {
                coreNode.Color = Color.Orange;
            }

            // 4. Grafiği yeniden çiz (Paint olayını tetikler)
            pbGraph.Invalidate();
        }

        private void btnBetweenness_Click(object sender, EventArgs e)
        {
            // Graf yoksa işlem yapma
            if (graph == null || graph.Nodes.Count == 0) return;

            // Kullanıcıya bilgi ver (İşlem 1000 düğümde 1-2 sn sürebilir)
            this.Cursor = Cursors.WaitCursor;

            try
            {
                // 1. Hesaplamayı Başlat (Global Graf İçin)
                var scores = graph.CalculateBetweennessCentrality();

                double maxScore = -1;
                Node maxNode = null;

                // 2. Sonuçları İşle ve Renkleri Ayarla
                foreach (var node in graph.Nodes)
                {
                    // Rengi sıfırla (Gri yap)
                    node.Color = Color.LightGray;

                    // Skoru al ve kaydet
                    if (scores.ContainsKey(node.Article.Id))
                    {
                        double val = scores[node.Article.Id]; // GraphModel zaten 2'ye bölüp veriyor mu? Kontrol et.
                                                              // Eğer GraphModel'de 2'ye böldüysen direkt al, bölmediysen: val / 2.0 yap.
                                                              // Bizim yazdığımız GraphModel bölüyordu, o yüzden direkt alıyoruz.

                        node.CentralityScore = val;

                        // Maksimumu bul
                        if (val > maxScore)
                        {
                            maxScore = val;
                            maxNode = node;
                        }
                    }
                }

                // 3. En Merkezi Düğümü Kırmızı Yap
                if (maxNode != null)
                {
                    maxNode.Color = Color.Red;

                    // --- EKRANI ORAYA ODAKLA (Zoom ve Scroll Ayarı) ---
                    // Düğümün ekrandaki konumu
                    float targetX = maxNode.X * zoomScale;
                    float targetY = maxNode.Y * zoomScale;

                    // Merkeze getirmek için scroll hesabı
                    int screenCenterX = pnlContainer.Width / 2;
                    int screenCenterY = pnlContainer.Height / 2;

                    int scrollX = (int)Math.Max(0, targetX - screenCenterX);
                    int scrollY = (int)Math.Max(0, targetY - screenCenterY);

                    pnlContainer.AutoScrollPosition = new Point(scrollX, scrollY);
                }

                // 4. GÖRSELİ GÜNCELLE (Mesajdan Önce!)
                isUndirectedView = true; // Okları kaldır
                pbGraph.Invalidate();
                pbGraph.Refresh(); // Anında çizimi zorla

                // 5. Sonucu Göster
                string idInfo = maxNode != null ? maxNode.Article.Id : "-";
                MessageBox.Show($"Tüm ağın en merkezi makalesi:\nID: {idInfo}\nSkor: {maxScore:F2}",
                                "Global Betweenness Sonucu",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btnKCore_Click(object sender, EventArgs e)
        {
            if (graph == null) return;

            // 1. Kutudaki sayıyı al (Hata kontrolü yap)
            if (!int.TryParse(txtKValue.Text, out int k))
            {
                MessageBox.Show("Lütfen K değeri için geçerli bir sayı giriniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Algoritmayı Çalıştır: Bize "Sağlam Kalanların" listesini verir
            List<Node> survivorNodes = graph.CalculateKCore(k);

            if (survivorNodes.Count == 0)
            {
                MessageBox.Show($"K={k} seviyesinde hiçbir makale K-Core şartını sağlayamadı.", "Sonuç Boş");
                // Hepsini gri yapabiliriz
                foreach (var n in graph.Nodes) n.Color = Color.LightGray;
                pbGraph.Invalidate();
                return;
            }

            // 3. GÖRSELLEŞTİRME: Kalanları Mor, Elenenleri Gri yap
            foreach (var node in graph.Nodes)
            {
                if (survivorNodes.Contains(node))
                {
                    node.Color = Color.Purple; // K-Core içindekiler (Dikkat çekici renk)
                }
                else
                {
                    node.Color = Color.LightGray; // Elenenler (Sönük renk)
                }
            }

            // 4. Grafiği Yenile
            pbGraph.Invalidate();

            MessageBox.Show($"Analiz Tamamlandı.\nK={k} şartını sağlayan {survivorNodes.Count} adet makale bulundu ve Mor renkle gösterildi.", "K-Core Analizi");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (graph == null) return;

            isUndirectedView = false; // Oklar geri gelsin
            // Tüm renkleri varsayılana döndür
            foreach (var node in graph.Nodes)
            {
                node.Color = Color.LightBlue; // Senin varsayılan rengin neyse o
            }

            // Çizimi yenile
            pbGraph.Invalidate();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalCitations_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (graph == null) return;
            string id = txtSearch.Text.Trim();

            // ID'yi bul (Büyük/Küçük harf duyarsız)
            Node found = graph.Nodes.FirstOrDefault(n => n.Article.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

            if (found != null)
            {
                // Bulduysan YENİ PENCEREYİ aç
                AnalizFormu frm = new AnalizFormu(graph, found);
                frm.Text = "Detaylı Analiz: " + found.Article.Id;
                frm.Show();
            }
            else
            {
                MessageBox.Show("Makale bulunamadı!");
            }
        }
    }
}
