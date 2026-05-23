using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.ServiceModel.Syndication;
using System.Threading.Tasks;
using System.Xml;

namespace NewsAggregator
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<NewsItem> _newsList = new();

        [ObservableProperty]
        private ObservableCollection<string> _categories = new() { "Tutte", "Microsoft & Windows", "Sicurezza" };

        [ObservableProperty]
        private string _selectedCategory = "Tutte";

        [ObservableProperty]
        private NewsItem? _selectedNews;

        [ObservableProperty]
        private bool _isLoading;

        private List<NewsItem> _allNewsCache = new();

        // Dizionario aggiornato con le fonti richieste:
        // windowslatest.com, windowscentral.com, neowin.net, borncity.com
        private readonly Dictionary<string, List<string>> _rssSources = new()
        {
            { "Microsoft & Windows", new List<string> {
                "https://blogs.windows.com/feed/",
                "https://www.windowslatest.com/feed/",
                "https://www.windowscentral.com/rss",
                "https://www.neowin.net/news/rss/",
                "https://borncity.com/win/feed/"
            }},
            { "Sicurezza", new List<string> {
                "https://www.bleepingcomputer.com/feed/",
                "https://thehackernews.com/feeds/posts/default?alt=rss"
            }}
        };

        partial void OnSelectedCategoryChanged(string value)
        {
            FilterNews(value);
        }

        [RelayCommand]
        public async Task LoadNewsAsync()
        {
            IsLoading = true;
            _allNewsCache.Clear();

            var tasks = new List<Task<List<NewsItem>>>();

            foreach (var category in _rssSources)
            {
                foreach (var url in category.Value)
                {
                    tasks.Add(FetchRssAsync(url, category.Key));
                }
            }

            var results = await Task.WhenAll(tasks);

            foreach (var resultList in results)
            {
                _allNewsCache.AddRange(resultList);
            }

            _allNewsCache = _allNewsCache.OrderByDescending(n => n.PublishDate).ToList();

            FilterNews(SelectedCategory);
            IsLoading = false;
        }

        private void FilterNews(string category)
        {
            NewsList.Clear();
            var filtered = category == "Tutte"
                ? _allNewsCache
                : _allNewsCache.Where(n => n.Category == category);

            foreach (var item in filtered)
            {
                NewsList.Add(item);
            }
        }

        private async Task<List<NewsItem>> FetchRssAsync(string url, string categoryName)
        {
            var result = new List<NewsItem>();
            try
            {
                await Task.Run(() =>
                {
                    using var reader = XmlReader.Create(url);
                    var feed = SyndicationFeed.Load(reader);

                    foreach (var item in feed.Items)
                    {
                        result.Add(new NewsItem
                        {
                            Title = item.Title?.Text,
                            Link = item.Links.FirstOrDefault()?.Uri.ToString(),
                            PublishDate = item.PublishDate.DateTime,
                            Category = categoryName
                        });
                    }
                });
            }
            catch
            {
                // Gestione errori silente
            }
            return result;
        }
    }
}