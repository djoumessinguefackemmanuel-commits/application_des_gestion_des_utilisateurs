using System;
using UserManagement.App.Controllers;
using UserManagement.App.Repositories;
using UserManagement.App.Views;

namespace UserManagement.App
{
    /// <summary>
    /// Classe d'entrée principale du programme.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Point d'entrée de l'application console.
        /// </summary>
        /// <param name="args">Arguments de la ligne de commande.</param>
        static void Main(string[] args)
        {
            // Initialisation des dépendances (Injection de dépendance manuelle)
            IUserRepository repository = new InMemoryUserRepository();
            UserView view = new UserView();
            UserController controller = new UserController(repository, view);

            // Démarrage de l'application
            try
            {
                controller.Run();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Une erreur fatale est survenue : {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("Appuyez sur une touche pour quitter...");
                Console.ReadKey();
            }
        }
    }
}
