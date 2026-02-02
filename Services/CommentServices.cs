using BlogConsole.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace BlogConsole.Services
{
    internal class CommentServices
    {
        ArticleServices service = new ArticleServices();
        public static List<Comment> comments = new List<Comment>();
        public static int id = 0;

        public List<Comment> ListComments()
        {
            try
            {
                return comments;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la récupréation de la liste : " + ex.Message);
                return null;
            }
        }
        public Comment CreateComment(int numArticle, string author, string content)
        {
            try
            {
                DateTime createdAt = DateTime.Now;
                Comment comment = new Comment(numArticle, author, content, createdAt);
                comments.Add(comment);
                id++;
                comment.Id = id;
                service.SeeArticle(numArticle).Comments.Add(comment);
                return comment;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la création du commentaire : " + ex.Message);
                return null;
            }
        }

        public List<Comment> SeeArticleCommentsList(int numArticle)
        {
            try
            {
                List<Comment> comments = new List<Comment>();
                Article article = new Article();
                foreach (var a in service.ListArticles())
                {
                    if (a.Id == numArticle)
                    {
                        article = a;
                        break;
                    }
                }
                foreach (var c in article.Comments)
                {
                    comments.Add(c);
                }
                return comments;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la récupération de la liste de commentaires de l'article :" + ex.Message);
                return null;
            }
        }

        public string SeeComment(int numComment)
        {
            try
            {
                string commentString = "";
                foreach (var c in comments)
                {
                    if (c.Id == numComment)
                    {
                        commentString = c.ToString();
                    }
                }
                return commentString;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la récupération du commentaire : " + ex.Message);
                return null;
            }
        }

        public bool UpdateComment(int numComment, string author, string content)
        {
            try
            {
                bool found = false;
                foreach (var c in comments)
                {
                    if (c.Id == numComment)
                    {
                        c.Author = author;
                        c.Content = content;
                        found = true;
                    }
                }
                return found;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la mise à jour du commentaire : " + ex.Message); 
                return false;
            }
        }

        public bool DeleteComment(int numArticle, int numComment)
        {
            try
            {
                //bool found = false;
                //comments.RemoveAt(numComment);
                //foreach (var a in service.ListArticles())
                //{
                //    if (a.Id == numArticle)
                //    {
                //        foreach (var c in service.SeeArticle(numArticle).Comments)
                //        {
                //            {
                //                if (c.Id == numComment)
                //                {
                //                    found = true;
                //                    service.SeeArticle(numArticle).Comments.Remove(c);
                //                    break;
                //                }
                //            }
                //        }
                //    }

                //}
                //return found;


                var article = service.SeeArticle(numArticle);
                if (article == null)
                    return false;

                // Trouver le commentaire
                var comment = article.Comments.FirstOrDefault(c => c.Id == numComment);
                if (comment == null)
                    return false;

                // Supprimer
                article.Comments.Remove(comment);
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la suppression du commentire : " + ex.Message);
                return false;
            }
        }
    }
}
