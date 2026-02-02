using System;
using System.Collections.Generic;
using System.Text;

namespace BlogConsole.UI
{
    internal class ConsoleHelper
    {

        public void ASCITitle()
        {
            Console.WriteLine("██████╗ ██╗      ██████╗  ██████╗      ██████╗ ██████╗ ███╗   ██╗███████╗ ██████╗ ██╗     ███████╗");
            Console.WriteLine("██╔══██╗██║     ██╔═══██╗██╔════╝     ██╔════╝██╔═══██╗████╗  ██║██╔════╝██╔═══██╗██║     ██╔════╝");
            Console.WriteLine("██████╔╝██║     ██║   ██║██║  ███╗    ██║     ██║   ██║██╔██╗ ██║███████╗██║   ██║██║     █████╗  ");
            Console.WriteLine("██╔══██╗██║     ██║   ██║██║   ██║    ██║     ██║   ██║██║╚██╗██║╚════██║██║   ██║██║     ██╔══╝  ");
            Console.WriteLine("██████╔╝███████╗╚██████╔╝╚██████╔╝    ╚██████╗╚██████╔╝██║ ╚████║███████║╚██████╔╝███████╗███████╗");
            Console.WriteLine("╚═════╝ ╚══════╝ ╚═════╝  ╚═════╝      ╚═════╝ ╚═════╝ ╚═╝  ╚═══╝╚══════╝ ╚═════╝ ╚══════╝╚══════╝");
            Console.WriteLine("");
            Console.WriteLine("");
        }

        public void Title()
        {
            ConsoleHelper.WriteTitle("blog console");
        }


        public void Menu()
        {
            ConsoleHelper.WriteLineColor("1. Lister les articles", ConsoleColor.Cyan);
            ConsoleHelper.WriteLineColor("2. Créer un article", ConsoleColor.Cyan);
            ConsoleHelper.WriteLineColor("3. Voir un article", ConsoleColor.Cyan);
            ConsoleHelper.WriteLineColor("4. Modifier un article", ConsoleColor.Cyan);
            ConsoleHelper.WriteLineColor("5. Supprimer un article", ConsoleColor.Cyan);
            ConsoleHelper.WriteLineColor("6. Ajouter un commentaire à un article", ConsoleColor.Cyan);
            ConsoleHelper.WriteLineColor("7. Lister les commentaires d'un article", ConsoleColor.Cyan);
            ConsoleHelper.WriteLineColor("8. Supprimer un commentaire", ConsoleColor.Cyan);
            ConsoleHelper.WriteLineColor("9. Réafficher le menu", ConsoleColor.Cyan);
            ConsoleHelper.WriteLineColor("0. Quitter", ConsoleColor.Cyan);
        }





        public static void WriteLineColor(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static void WriteTitle(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=====================================");
            Console.WriteLine($"         {title.ToUpper()}");
            Console.WriteLine("=====================================");
            Console.ResetColor();
        }

        public int ReadIntArticle()
        {
            int numArticle;

            Console.WriteLine("Veuillez saisir le numéro de l'article : ");
            string? saisie = Console.ReadLine();

            while (!int.TryParse(saisie, out numArticle))
            {
                ConsoleHelper.WriteLineColor("❌ Veuillez entrer un nombre valide.", ConsoleColor.Red);
                saisie = Console.ReadLine();
            }

            return numArticle;
        }

        public int ReadIntComment()
        {
            int numComment;

            Console.WriteLine("Veuillez saisir le numéro du commentaire : ");
            string? saisie = Console.ReadLine();

            while (!int.TryParse(saisie, out numComment))
            {
                ConsoleHelper.WriteLineColor("❌ Veuillez entrer un nombre valide.", ConsoleColor.Red);
                saisie = Console.ReadLine();
            }

            return numComment;
        }

    }
}
