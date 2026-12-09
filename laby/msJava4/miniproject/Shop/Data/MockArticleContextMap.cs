using Shop.Models.ViewModels;

namespace Shop.Data
{
    class MockArticleContextMap : IArticleContext
    {
        readonly Dictionary<string, ArticleModel> articles = new List<ArticleModel>([new ArticleModel("Napój owocowy Tymbark jabłko-mięta 2l", 399, null, ArticleModel.Category.Sweet),
                                       new ArticleModel("cebula polska luz kilogram", 299, null, ArticleModel.Category.Vegetables),
                                       new ArticleModel("Mleko zagęszczone słodzone Gostyńskie 150g", 300, new DateTime(2027, 12, 18), ArticleModel.Category.Sweet)]).ToDictionary(a => a.Name);
        public void AddArticle(ArticleModel article)
        {
            articles.Add(article.Name, article);
        }

        public ArticleModel? GetArticle(string name)
        {
            if (articles.TryGetValue(name, out ArticleModel? value))
            {
                return value;
            }
            else
            {
                return null;
            }
        }

        public List<ArticleModel> GetArticles()
        {
            return [.. articles.Values];
        }

        public void RemoveArticle(string name)
        {
            articles.Remove(name);
        }

        public void UpdateArticle(ArticleModel article)
        {
            if (articles.ContainsKey(article.Name))
            {
                articles[article.Name] = article;
            }
        }
    }
}