using System;

namespace NewsAggregator
{
    public class NewsItem
    {
        public string? Title { get; set; }
        public string? Link { get; set; }
        public DateTime PublishDate { get; set; }
        public string? Category { get; set; }

        // Proprietà helper per il binding con il controllo WebView2
        public Uri? LinkUri => string.IsNullOrEmpty(Link) ? null : new Uri(Link);
    }
}