using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace ArticleGraphAnalysisApp
{
    public class JsonHelper
    {
        // Opens a file dialog and parses the selected JSON file
        public List<Article> LoadJsonFile()
        {
            List<Article> articles = new List<Article>();

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "JSON Files|*.json";
            ofd.Title = "Select Article Data File";

            if (ofd.ShowDialog() != DialogResult.OK)
                return null;

            try
            {
                string rawData = File.ReadAllText(ofd.FileName);

                // Remove the outer brackets [ ]
                int firstBracket = rawData.IndexOf('[');
                int lastBracket = rawData.LastIndexOf(']');

                if (firstBracket == -1 || lastBracket == -1)
                    throw new Exception("Invalid JSON format");

                string content = rawData.Substring(firstBracket + 1, lastBracket - firstBracket - 1);

                // Split into object blocks { ... }
                List<string> jsonBlocks = SplitIntoObjects(content);

                foreach (var block in jsonBlocks)
                {
                    Article article = ParseArticleBlock(block);
                    if (article != null)
                        articles.Add(article);
                }

                MessageBox.Show($"Successfully loaded {articles.Count} articles.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error parsing file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return articles;
        }

        // Helper: Splits the big string into individual { } blocks
        private List<string> SplitIntoObjects(string content)
        {
            List<string> blocks = new List<string>();
            int braceCount = 0;
            int startIndex = -1;

            for (int i = 0; i < content.Length; i++)
            {
                if (content[i] == '{')
                {
                    if (braceCount == 0) startIndex = i;
                    braceCount++;
                }
                else if (content[i] == '}')
                {
                    braceCount--;
                    if (braceCount == 0 && startIndex != -1)
                    {
                        string block = content.Substring(startIndex, i - startIndex + 1);
                        blocks.Add(block);
                        startIndex = -1;
                    }
                }
            }
            return blocks;
        }

        // Helper: Converts a single JSON block string into an Article object
        private Article ParseArticleBlock(string jsonBlock)
        {
            Article article = new Article();

            article.Id = ExtractStringValue(jsonBlock, "\"id\"");
            article.Title = ExtractStringValue(jsonBlock, "\"title\"");
            article.Venue = ExtractStringValue(jsonBlock, "\"venue\"");

            // Parse Year (Integer)
            string yearStr = ExtractStringValue(jsonBlock, "\"year\"", isQuoted: false);
            if (int.TryParse(yearStr, out int y)) article.Year = y;

            // Parse Lists
            article.Authors = ExtractList(jsonBlock, "\"authors\"");
            article.ReferencedWorks = ExtractList(jsonBlock, "\"referenced_works\"");

            return article;
        }

        // Helper: Extracts a single value like "key": "value"
        private string ExtractStringValue(string source, string key, bool isQuoted = true)
        {
            int keyIndex = source.IndexOf(key);
            if (keyIndex == -1) return "";

            int colonIndex = source.IndexOf(':', keyIndex);
            int valueStart = colonIndex + 1;

            if (isQuoted)
            {
                int firstQuote = source.IndexOf('"', valueStart);
                if (firstQuote == -1) return "";
                int secondQuote = source.IndexOf('"', firstQuote + 1);

                if (secondQuote == -1) return "";

                return source.Substring(firstQuote + 1, secondQuote - firstQuote - 1);
            }
            else // For numbers (no quotes)
            {
                string remaining = source.Substring(valueStart).Trim();
                int commaIndex = remaining.IndexOf(',');
                int braceIndex = remaining.IndexOf('}');

                int endIndex = -1;
                if (commaIndex == -1) endIndex = braceIndex;
                else if (braceIndex == -1) endIndex = commaIndex;
                else endIndex = Math.Min(commaIndex, braceIndex);

                if (endIndex == -1) return "";

                return remaining.Substring(0, endIndex).Trim();
            }
        }

        // Helper: Extracts a list like "key": ["a", "b"]
        private List<string> ExtractList(string source, string key)
        {
            List<string> list = new List<string>();
            int keyIndex = source.IndexOf(key);
            if (keyIndex == -1) return list;

            int openBracket = source.IndexOf('[', keyIndex);
            int closeBracket = source.IndexOf(']', openBracket);

            if (openBracket == -1 || closeBracket == -1) return list;

            string listContent = source.Substring(openBracket + 1, closeBracket - openBracket - 1);

            if (string.IsNullOrWhiteSpace(listContent)) return list;

            // Split by comma
            string[] parts = listContent.Split(',');

            foreach (var part in parts)
            {
                string cleanPart = part.Trim();
                // Remove quotes
                if (cleanPart.StartsWith("\"") && cleanPart.EndsWith("\""))
                {
                    cleanPart = cleanPart.Substring(1, cleanPart.Length - 2);
                    list.Add(cleanPart);
                }
            }
            return list;
        }
    }
}
