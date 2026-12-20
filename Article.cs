using System;
using System.Collections.Generic;

namespace ArticleGraphAnalysisApp
{
    // Represents a single article node in the graph
    public class Article
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public List<string> Authors { get; set; }
        public string Venue { get; set; }
        public List<string> ReferencedWorks { get; set; } // IDs of papers this paper cites

        // Extra properties for Graph Analysis (not in JSON)
        public int CitationCount { get; set; } = 0; // How many papers cite this one? (In-Degree)

        public Article()
        {
            Authors = new List<string>();
            ReferencedWorks = new List<string>();
        }
    }
}
