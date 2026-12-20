using System.Xml.Linq;

namespace ArticleGraphAnalysisApp
{
    // Represents a connection line between two nodes
    public class Edge
    {
        public Node Source { get; set; } // Starting Node
        public Node Target { get; set; } // Ending Node

        // Type of edge: "Citation" (Black) or "Linear" (Green)
        public EdgeType Type { get; set; }

        public Edge(Node source, Node target, EdgeType type)
        {
            Source = source;
            Target = target;
            Type = type;
        }
    }

    // Enum to strictly define edge types (prevents spelling errors like "black", "Black")
    public enum EdgeType
    {
        Citation, // Black: Reference relationship
        Linear    // Green: Sorted ID relationship
    }
}
