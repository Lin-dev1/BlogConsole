using BlogConsole.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Channels;

namespace BlogConsole.Services
{
    internal class ArticleServices
    {
        
        public static List<Article> articles = new List<Article>();
        public static int id = 0;

        public List<Article> ListArticles()
        {
                return articles;
            
        }
        public Article CreateArticle(string title, string content)
        {
            try
            {
                Article article = new Article(title, content, DateTime.Now, DateTime.Now);
                articles.Add(article);
                id++;
                article.Id = id;
                return article;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la création de l'article : " + ex.Message);
                return null;
            }
            
        }

        public Article SeeArticle(int numArticle)
        {
            try
            {
                Article article = new Article();
                foreach (var a in articles)
                {
                    if (a.Id == numArticle)
                    {
                        article = a;
                    }
                }
                return article;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
            
        }

        public bool UpdateArticle(int numArticle, string title, string content)
        {
            try
            {
                bool found = false;
                foreach (var a in articles)
                {
                    if (a.Id == numArticle)
                    {
                        a.Title = title;
                        a.Content = content;
                        a.UpdatedAt = DateTime.Now;
                        found = true;
                    }
                }
                return found;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
           
        }

        public bool DeleteArticle(int numArticle)
        {
            try
            {
                bool delete = false;
                foreach (var a in articles)
                {
                    if (a.Id == numArticle)
                    {
                        articles.Remove(a);
                        delete = true;
                        break;
                    }
                }
                return delete;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
