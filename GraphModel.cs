using System;
using System.Collections.Generic;
using System.Linq; // Used for sorting (OrderBy)

namespace ArticleGraphAnalysisApp
{
    public class GraphModel
    {

        // Bir makalenin H-Index, H-Core ve Median değerlerini hesaplar
        public (int hIndex, List<Node> hCore, double hMedian) CalculateHIndexMetrics(Node targetNode)
        {
            // 1. ADIM: Bize atıf yapan makaleleri bul (Sadece Siyah Oklar - Citation)
            List<Node> citingPapers = new List<Node>();
            foreach (var edge in targetNode.IncomingEdges)
            {
                if (edge.Type == EdgeType.Citation)
                {
                    citingPapers.Add(edge.Source); // Bizi kaynak gösteren makale
                }
            }

            // Hiç atıf yoksa 0 dön
            if (citingPapers.Count == 0) return (0, new List<Node>(), 0);

            // 2. ADIM: Bu makaleleri kendi atıf sayılarına göre BÜYÜKTEN KÜÇÜĞE sırala
            citingPapers.Sort((a, b) => b.Article.CitationCount.CompareTo(a.Article.CitationCount));

            // 3. ADIM: H-Index Hesapla
            // Tanım: En az h atıf alan h tane makale
            int hIndex = 0;
            List<Node> hCore = new List<Node>();

            for (int i = 0; i < citingPapers.Count; i++)
            {
                int rank = i + 1; // Sıralamadaki yeri (1., 2., 3. ...)
                int citations = citingPapers[i].Article.CitationCount;

                if (citations >= rank)
                {
                    hIndex = rank;
                    hCore.Add(citingPapers[i]); // H-Core kümesine ekle
                }
                else
                {
                    break; // Şart bozulduğu an dur
                }
            }

            // 4. ADIM: H-Median Hesapla
            // H-Core kümesindeki makalelerin atıf sayılarının ortancası
            double hMedian = 0;
            if (hCore.Count > 0)
            {
                List<int> scores = hCore.Select(n => n.Article.CitationCount).ToList();
                int count = scores.Count;

                if (count % 2 == 1)
                {
                    // Tek sayı ise tam ortadaki
                    hMedian = scores[count / 2];
                }
                else
                {
                    // Çift sayı ise ortadaki ikisinin ortalaması
                    hMedian = (scores[(count / 2) - 1] + scores[count / 2]) / 2.0;
                }
            }

            return (hIndex, hCore, hMedian);
        }


        // All nodes in the graph
        public List<Node> Nodes { get; private set; }

        // Helper to quickly find a node by its ID string
        private Dictionary<string, Node> nodeLookup;

        public GraphModel()
        {
            Nodes = new List<Node>();
            nodeLookup = new Dictionary<string, Node>();
        }

        // Main function: Converts raw article list into a connected graph
        public void CreateGraph(List<Article> articles)
        {
            Nodes.Clear();
            nodeLookup.Clear();

            // PHASE 1: Create Nodes
            foreach (var article in articles)
            {
                Node newNode = new Node(article);
                Nodes.Add(newNode);

                // Add to dictionary for fast access.
                // Check if key exists to prevent duplicates.
                if (!nodeLookup.ContainsKey(article.Id))
                {
                    nodeLookup.Add(article.Id, newNode);
                }
            }

            // PHASE 2: Create Black Edges (Citations)
            foreach (var node in Nodes)
            {
                // "node" is the source paper (Referencing paper)
                foreach (string refId in node.Article.ReferencedWorks)
                {
                    // Check if the referenced paper exists in our loaded dataset
                    if (nodeLookup.ContainsKey(refId))
                    {
                        Node targetNode = nodeLookup[refId];

                        // Create a directed edge: node -> targetNode
                        Edge citationEdge = new Edge(node, targetNode, EdgeType.Citation);

                        // Add to both source and target lists
                        node.OutgoingEdges.Add(citationEdge);
                        targetNode.IncomingEdges.Add(citationEdge);

                        // Increment citation count for the target paper
                        targetNode.Article.CitationCount++;
                    }
                }
            }

            // PHASE 3: Create Green Edges (Linear ID Sort)
            // Sort nodes alphabetically by ID
            // Using a simple bubble sort logic or C# built-in sort for cleaner code
            // Since we can't use complex libraries, List.Sort with a lambda is standard C#.
            Nodes.Sort((n1, n2) => string.Compare(n1.Article.Id, n2.Article.Id));

            for (int i = 0; i < Nodes.Count - 1; i++)
            {
                Node current = Nodes[i];
                Node next = Nodes[i + 1];

                Edge linearEdge = new Edge(current, next, EdgeType.Linear);

                current.OutgoingEdges.Add(linearEdge);
                next.IncomingEdges.Add(linearEdge);
            }
        }

        // Bir düğümün hem giden hem gelen tüm komşularını verir (Yönsüz gibi davranır)
        private List<Node> GetUndirectedNeighbors(Node n)
        {
            List<Node> neighbors = new List<Node>();

            // 1. Giden Kenarların Hedefleri
            foreach (var edge in n.OutgoingEdges)
            {
                if (!neighbors.Contains(edge.Target)) neighbors.Add(edge.Target);
            }

            // 2. Gelen Kenarların Kaynakları (Ters yön)
            foreach (var edge in n.IncomingEdges)
            {
                if (!neighbors.Contains(edge.Source)) neighbors.Add(edge.Source);
            }

            return neighbors;
        }

        public Dictionary<string, double> CalculateBetweennessCentrality()
        {
            // Sonuçları tutacak sözlük: [MakaleID] -> [Skor]
            Dictionary<string, double> scores = new Dictionary<string, double>();

            // Başlangıçta herkesin puanı 0
            foreach (var node in Nodes) scores[node.Article.Id] = 0.0;

            // HER BİR DÜĞÜM İÇİN TEK TEK HESAPLA (s: kaynak düğüm)
            foreach (var s in Nodes)
            {
                // --- EVRE 1: İLERİ DOĞRU (BFS - EN KISA YOLLARI BULMA) ---

                Stack<Node> S = new Stack<Node>(); // Ziyaret sırasını tutar (Geri dönmek için)

                // P[w]: w düğümüne en kısa yoldan gelirken hangi düğümlerden geçtik? (Öncüller)
                Dictionary<string, List<Node>> P = new Dictionary<string, List<Node>>();

                // sigma[t]: s'den t'ye giden en kısa yol sayısı
                Dictionary<string, int> sigma = new Dictionary<string, int>();

                // d[t]: s ile t arasındaki mesafe
                Dictionary<string, int> d = new Dictionary<string, int>();

                // Başlangıç değerlerini sıfırla
                foreach (var t in Nodes)
                {
                    P[t.Article.Id] = new List<Node>();
                    sigma[t.Article.Id] = 0;
                    d[t.Article.Id] = -1; // -1: Henüz ulaşılmadı demek
                }

                sigma[s.Article.Id] = 1;
                d[s.Article.Id] = 0;

                Queue<Node> Q = new Queue<Node>(); // BFS Kuyruğu
                Q.Enqueue(s);

                while (Q.Count > 0)
                {
                    Node v = Q.Dequeue();
                    S.Push(v); // Yığına at, dönüşte kullanacağız

                    // v'nin tüm komşularını gez (YÖNSÜZ OLARAK)
                    foreach (var w in GetUndirectedNeighbors(v))
                    {
                        // w ilk kez keşfediliyorsa
                        if (d[w.Article.Id] < 0)
                        {
                            Q.Enqueue(w);
                            d[w.Article.Id] = d[v.Article.Id] + 1;
                        }

                        // En kısa yol kontrolü:
                        // Eğer v üzerinden w'ye gelmek, şimdiye kadar bulunan en kısa yol ise
                        if (d[w.Article.Id] == d[v.Article.Id] + 1)
                        {
                            sigma[w.Article.Id] += sigma[v.Article.Id]; // Yol sayısını artır
                            P[w.Article.Id].Add(v); // v, w'nin bir öncülüdür
                        }
                    }
                }

                // --- EVRE 2: GERİYE DOĞRU (BAĞIMLILIK HESABI) ---

                // delta[v]: s'den çıkan yolların v üzerinden geçen oranı
                Dictionary<string, double> delta = new Dictionary<string, double>();
                foreach (var t in Nodes) delta[t.Article.Id] = 0.0;

                // Yığından (En uzaktakinden) geriye doğru gel
                while (S.Count > 0)
                {
                    Node w = S.Pop();

                    foreach (var v in P[w.Article.Id])
                    {
                        // Formül: (sigma_v / sigma_w) * (1 + delta_w)
                        // Yani: w'nin yükünün bir kısmını v'ye aktar
                        double c = ((double)sigma[v.Article.Id] / sigma[w.Article.Id]) * (1.0 + delta[w.Article.Id]);
                        delta[v.Article.Id] += c;
                    }

                    if (w != s)
                    {
                        scores[w.Article.Id] += delta[w.Article.Id];
                    }
                }
            }

            // Yönsüz graf olduğu için her yolu iki kere saydık (A->B ve B->A)
            // O yüzden tüm skorları ikiye bölüyoruz.
            var finalScores = new Dictionary<string, double>();
            foreach (var key in scores.Keys)
            {
                finalScores[key] = scores[key] / 2.0;
            }

            return finalScores;
        }

        // K değerine göre filtreleme yapar. Geriye "Hayatta Kalanların" listesini döner.
        public List<Node> CalculateKCore(int k)
        {
            // 1. Orijinal grafiği bozmamak için geçici bir yapı kuralım
            // Hangi düğüm aktif, hangisi silindi?
            Dictionary<Node, bool> activeNodes = new Dictionary<Node, bool>();

            // Her düğümün "anlık" derecesini (komşu sayısını) tutalım
            Dictionary<Node, int> currentDegrees = new Dictionary<Node, int>();

            foreach (var node in Nodes)
            {
                activeNodes[node] = true;
                // Yönsüz derece: Giren + Çıkan toplamı (ama kendisi hariç)
                currentDegrees[node] = GetUndirectedNeighbors(node).Count;
            }

            // 2. Domino Etkisi Başlasın! (Iteratif Silme)
            bool removedAny;
            do
            {
                removedAny = false;
                List<Node> nodesToRemove = new List<Node>();

                // Şu anki duruma göre, derecesi k'dan küçük olanları belirle
                foreach (var node in Nodes)
                {
                    if (activeNodes[node] && currentDegrees[node] < k)
                    {
                        nodesToRemove.Add(node);
                    }
                }

                // Belirlenenleri "sil" (pasife çek)
                foreach (var nodeToRemove in nodesToRemove)
                {
                    activeNodes[nodeToRemove] = false;
                    removedAny = true;

                    // Bu düğüm silindiği için, komşularının derecesini 1 azalt
                    foreach (var neighbor in GetUndirectedNeighbors(nodeToRemove))
                    {
                        if (activeNodes[neighbor])
                        {
                            currentDegrees[neighbor]--;
                        }
                    }
                }

            } while (removedAny); // Hiçbir şey silinmeyene kadar döngü devam eder

            // 3. Hayatta kalanları listele
            List<Node> kCoreList = new List<Node>();
            foreach (var node in Nodes)
            {
                if (activeNodes[node])
                {
                    kCoreList.Add(node);
                }
            }

            return kCoreList;
        }
    }
}
