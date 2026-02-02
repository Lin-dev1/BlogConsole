BlogConsole - Application Console de gestion de blog simple :

BloConsole est une application en C# permettant de gérer un blog simple :
- Article
- Commentaires
- Navigation par menu texte


Structure du projet :
BlogConsole/
    Program.cs
    Models/
        Article.cs
        Comment.cs
    Services/
        ArticleService.cs
        CommentService.cs
    UI/
    IHM.cs
    ConsoleHelper.cs


Objectif de l'application :
- Lister les articles
- Créer un article
- Voir un article
- Modifier un article
- Supprimer un article
- Ajouter un commentaire à un article
- Lister les commentaires d'un article
- Supprimer un commentaire

L'interface propose des menus colorés et lisibles grâce au ConsoleHelper.

Le fichier Program.cs est le point d'entrée de l'application.
Il instancie la classe IHM (Interface Homme Machine) et lance la méthodeStart() du menu.

Dossier Models :
=> Article.Cs
- Id
- Title
- Content
- CreatedAt
- UpdatedAt
- List<Comment> Comments

=> Comment.cs
- Id
- Author
- Content
- CreatedAt

Dossier Services :
=> ArticleService.cs
- ListArticles()
- CreateArticles()
- SeeArticles()
- UpdateArticles()
- DeleteArticles()

=> CommentService.cs
- CreateComment()
- SeeComment()
- SeeArticleCommentsList()
- DeleteComment()

Dossier UI :
=> IHM.cs
- Contient toutes les méthodes d'interaction avec l'user
=> ConsoleHelper.cs
- Contient toutes les fonctions facilitant l'affichage



Auteur :
Projet développé par Linda, dans le cadre d'un exercice de formation en développement C#.

