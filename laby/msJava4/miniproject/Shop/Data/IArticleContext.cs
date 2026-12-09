using Shop.Models.ViewModels;

namespace Shop.Data
{
    public interface IArticleContext
    {
        void AddArticle(ArticleModel article);
        List<ArticleModel> GetArticles();
        ArticleModel? GetArticle(string name);
        void UpdateArticle(ArticleModel article);
        void RemoveArticle(string name);
    }
}