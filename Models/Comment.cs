using System;
using System.Collections.Generic;
using System.Text;

namespace BlogConsole.Models
{
    internal class Comment
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public string Author { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }


        public Comment() 
        {
        }
        public Comment(int articleId, string author, string content, DateTime createdAt)
        {
            ArticleId = articleId;
            Author = author;
            Content = content;
            CreatedAt = createdAt;
        }

        public override string ToString()
        {
            return $"Commentaire n°{Id} de l'article {ArticleId} écrit par {Author} le {CreatedAt} : {Content}";
        }
    }
}
