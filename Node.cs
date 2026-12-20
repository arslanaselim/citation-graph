using System.Drawing; // Bu kütüphaneyi en üste ekle (PointF için)
using System.Collections.Generic;

namespace ArticleGraphAnalysisApp
{
    public class Node
    {
        // Mevcut özelliklerin (Article, X, Y, Radius vb.) duruyor.
        // Onların altına şunu ekle:

        public Article Article { get; set; }
        public List<Edge> OutgoingEdges { get; set; }
        public List<Edge> IncomingEdges { get; set; }

        // Görselleştirme özellikleri
        public float X { get; set; }
        public float Y { get; set; }
        public float Radius { get; set; } = 20;
        public System.Drawing.Color Color { get; set; } = System.Drawing.Color.LightBlue;

        // --- İŞTE EKSİK OLAN SATIR BU: ---
        public double CentralityScore { get; set; } = 0;
        // ---------------------------------

        public Node(Article article)
        {
            Article = article;
            OutgoingEdges = new List<Edge>();
            IncomingEdges = new List<Edge>();
        }
    }
}
