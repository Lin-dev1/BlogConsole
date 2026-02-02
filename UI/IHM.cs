using BlogConsole.Models;
using BlogConsole.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace BlogConsole.UI
{
    // Classe permettant de gérer l'interaction entre l'utilisateur et le programme
    internal class IHM
    {
        // Instanciation des variable permettant de récupérer les méthodes CRUD et les outils
        ArticleServices _serviceArticle = new ArticleServices();
        CommentServices _serviceComment = new CommentServices();
        ConsoleHelper _consoleHelper = new ConsoleHelper();



        

        // Méthode de démarrage de l'application avec l'affichage du tire, du menu et gestion des choix du menu
        public void Start()
        {
            _consoleHelper.ASCITitle();
            _consoleHelper.Title();
            _consoleHelper.Menu();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Votre choix : ");
                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        Console.WriteLine();
                        Console.WriteLine("=====  LISTE DES ARTICLES   =====");
                        IHMListArticles();
                        break;
                    case "2":
                        Console.WriteLine();
                        Console.WriteLine("=====  CRÉER UN ARTICLE   =====");
                        IHMCreateArticle();
                        break;
                    case "3":
                        Console.WriteLine();
                        Console.WriteLine("=====  VOIR UN ARTICLE   =====");
                        IHMSeeArticle();
                        break;
                     case "4":
                        Console.WriteLine();
                        Console.WriteLine("=====  MODIFIER UN ARTICLE   =====");
                        IHMUpdateArticle();
                        break;
                    case "5":
                        Console.WriteLine();
                        Console.WriteLine("=====  SUPPRIMER UN ARTICLE   =====");
                        IHMDeleteArticle();
                        break;
                    case "6":
                        Console.WriteLine();
                        Console.WriteLine("=====  AJOUTER UN COMMENTAIRE   =====");
                        IHMCreateComment();
                        break;
                    case "7":
                        Console.WriteLine();
                        Console.WriteLine("=====  LISTE DES COMMENTAIRES D'UN ARTICLE   =====");
                        IHMSeeArticleCommentsList();
                        break;
                    case "8":
                        Console.WriteLine();
                        Console.WriteLine("=====  SUPPRIMER UN COMMENTAIRE   =====");
                        IHMDeleteComment();
                        break;
                    case "9":
                        Console.WriteLine();
                        _consoleHelper.Menu();
                        break;
                    case "0":
                        Console.WriteLine();
                        Console.WriteLine("=====  AU REVOIR  =====");
                        return;
                    default:
                        Console.WriteLine();
                        Console.WriteLine("Choix invalide");
                        break;
                }
            }
        }


        //Méthodes (CRUD) IHM pour les articles :

        // Méthode permettant l'affichage de la liste des articles
        public void IHMListArticles()
        {
            try
            {
                Console.WriteLine("Il y a actuellement " + _serviceArticle.ListArticles().Count() + " article(s) dans le blog : ");
                foreach (var article in _serviceArticle.ListArticles())
                {
                    Console.WriteLine(article);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString()); 
            }
        }

        // Méthode permettant la création d'un article
        public void IHMCreateArticle()
        {
            try
            {
                Console.WriteLine("Veuillez saisir le titre :");
                string title = Console.ReadLine();
                Console.WriteLine("Veuillez saisir le contenu :");
                string content = Console.ReadLine();
                _serviceArticle.CreateArticle(title, content);
                Console.WriteLine("Article " + title + " enregistré dans le blog !");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString()); 
            }
        }

        // Méthode permettant de consulter les détails d'un article
        public void IHMSeeArticle()
        {
            try
            {
                int numArticle = _consoleHelper.ReadIntArticle();

                if (_serviceArticle.SeeArticle(numArticle) != null && numArticle <= _serviceArticle.ListArticles().Count() && numArticle > 0)
                {
                    Console.WriteLine(_serviceArticle.SeeArticle(numArticle).ToString());
                }
                else
                {
                    Console.WriteLine("Aucun article trouvé avec le numéro " + numArticle + ".");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
                
        }

        // Méthode permettant la mise à jour d'un article
        public void IHMUpdateArticle()
        {
            try
            {
                int numArticle = _consoleHelper.ReadIntArticle();

                if (_serviceArticle.SeeArticle(numArticle) == null)
                {
                    Console.WriteLine("Aucun article trouvé avec le numéro " + numArticle + ".");
                }
                else
                {
                    Console.WriteLine("Nouveau titre :");
                    string title = Console.ReadLine();
                    Console.WriteLine("Nouveau contenu : ");
                    string content = Console.ReadLine();
                    if (_serviceArticle.UpdateArticle(numArticle, title, content))
                    {
                        Console.WriteLine("Article mis à jour !");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString()); 
            }
        }

        // Méthode permettatnt la suppression d'un article
        public void IHMDeleteArticle()
        {
            try
            {
                int numArticle = _consoleHelper.ReadIntArticle();

                if (_serviceArticle.DeleteArticle(numArticle))
                {
                    Console.WriteLine("Article " + numArticle + " supprimé");
                }
                else
                {
                    Console.WriteLine("Aucun article trouvé avec le numéro " + numArticle + ".");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString()); 
            }
        }


        
        //Méthodes (CRUD) IHM pour les comentaires :

        // Méthode permettant la création d'un commentaire pour un article
        private void IHMCreateComment()
        {
            try
            {
                int numArticle = _consoleHelper.ReadIntArticle();


                Console.WriteLine("Veuillez saisir votre nom d'auteur :");
                string author = Console.ReadLine();
                Console.WriteLine("Veuillez saisir votre commentaire :");
                string content = Console.ReadLine();
                _serviceComment.CreateComment(numArticle, author, content);
                Console.WriteLine("Commentaire enregistré dans le blog !");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString()); 
            }
        }

        // Méthode permettant l'affichage de la liste des commentaires d'un article
        public void IHMSeeArticleCommentsList()
        {
            try
            {
                int numArticle = _consoleHelper.ReadIntArticle();


                List<Comment> comments = _serviceComment.SeeArticleCommentsList(numArticle);
                if (comments.Count() > 0)
                {
                    foreach (Comment comment in comments)
                    {
                        Console.WriteLine(comment.ToString());
                    }
                }
                else
                {
                    Console.WriteLine("Il n'y a a pas de commentaire pour cet article");
                }
                    


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString()); 
            }
        }

        // Méthode permettant l'affichage de la liste complète des commentaires
        public void IHMListComments()
        {
            try
            {
                Console.WriteLine("Il y a actuellement " + _serviceComment.ListComments().Count() + " commentaire(s) dans le blog : ");
                foreach (var comment in _serviceComment.ListComments())
                {
                    Console.WriteLine(comment.ToString());
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString()); 
            }
        }

        // Méthode permettant de voir les détails d'un article
        // Méthode non utilisée
        public void IHMSeeComment()
        {
           try
            {
                int numComment = _consoleHelper.ReadIntComment();


                if (_serviceComment.SeeComment(numComment) != null && _serviceComment.SeeComment(numComment) != "")
                {
                    Console.WriteLine(_serviceComment.SeeComment(numComment));
                }
                else
                {
                    Console.WriteLine("Aucun commentaire trouvé avec le numéro " + numComment + ".");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString()); 
            }
        }

        // Méthode permettant de mettre à jour un commentaire
        // Méthode non utilisée
        public void IHMUpdateComment()
        {
            try
            {
                int numComment = _consoleHelper.ReadIntComment();

                if (_serviceComment.SeeComment(numComment) == null || _serviceComment.SeeComment(numComment) == null)
                {
                    Console.WriteLine("Aucun article trouvé avec le numéro " + numComment + ".");
                }
                else
                {
                    Console.WriteLine("Nouvel auteur :");
                    string author = Console.ReadLine();
                    Console.WriteLine("Nouveau contenu : ");
                    string content = Console.ReadLine();
                    if (_serviceComment.UpdateComment(numComment, author, content))
                    {
                        Console.WriteLine("Article mis à jour !");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString()); 
            }
        }

        // Méthode permettant de supprimer un commentaire lié à un article
        public void IHMDeleteComment()
        {
            try
            {
                int numArticle = _consoleHelper.ReadIntArticle();

                int numComment = _consoleHelper.ReadIntComment();

                if (_serviceComment.DeleteComment(numArticle, numComment))
                {
                    Console.WriteLine("Commentaire " + numComment + " de l'article " + numArticle + " supprimé");
                }
                else
                {
                    Console.WriteLine("Numéro de commentaire et/ou d'article introuvable.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString()); 
            }
        }

    }
}
