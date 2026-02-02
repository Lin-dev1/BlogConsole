using System;
using System.Collections.Generic;
using System.Text;

namespace BlogConsole.Models
{
    internal class Article
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

       public List<Comment> Comments { get; set; }
       
        
        public Article() { }
        public Article(string title, string content, DateTime createdAt, DateTime? updatedAt)
        {
            Title = title;
            Content = content;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            Comments = new List<Comment>();
        }

        public override string ToString()
        {
            return $"Détails de l'article {Id} : {Title} > {Content}. Article créé le {CreatedAt} et mis à jour le {UpdatedAt}.";
        }
    }
}

