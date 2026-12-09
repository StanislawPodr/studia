using Shop.Models.ViewModels;

namespace Shop.Data
{
    class MockArticleContextList : IArticleContext
    {
        List<ArticleModel> articles = [new ArticleModel("Napój owocowy Tymbark jabłko-mięta 2l", 399, null, ArticleModel.Category.Sweet),
                                       new ArticleModel("cebula polska luz kilogram", 299, null, ArticleModel.Category.Vegetables),
                                       new ArticleModel("Mleko zagęszczone słodzone Gostyńskie 150g", 300, new DateTime(2027, 12, 18), ArticleModel.Category.Sweet)];
        public void AddArticle(ArticleModel article)
        {
            articles.Add(article);
        }

        public ArticleModel? GetArticle(string name)
        {
            return articles.Find((article) => article.Name == name);
        }

        public List<ArticleModel> GetArticles()
        {
            return articles;
        }

        public void RemoveArticle(string name)
        {
            var toRemove = GetArticle(name);
            if (toRemove != null)
            {
                articles.Remove(toRemove);
            }
        }

        public void UpdateArticle(ArticleModel article)
        {
            articles = [.. articles.Select(a => (a.Name == article.Name) ? article : a)];
        }
    }
}