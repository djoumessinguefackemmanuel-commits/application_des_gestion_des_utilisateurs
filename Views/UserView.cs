using System;
using System.Collections.Generic;
using UserManagement.App.Models;

namespace UserManagement.App.Views
{
    /// <summary>
    /// Gère les interactions console pour l'affichage et la saisie des données.
    /// </summary>
    public class UserView
    {
        /// <summary>
        /// Affiche le menu principal et retourne le choix de l'utilisateur.
        /// </summary>
        public string ShowMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   GESTION DES UTILISATEURS (MVC)    ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine("1. Lister les utilisateurs");
            Console.WriteLine("2. Ajouter un utilisateur");
            Console.WriteLine("3. Modifier un utilisateur");
            Console.WriteLine("4. Supprimer un utilisateur");
            Console.WriteLine("5. Quitter");
            Console.Write("\nChoisissez une option : ");
            return Console.ReadLine();
        }

        /// <summary>
        /// Affiche une liste d'utilisateurs.
        /// </summary>
        public void DisplayUsers(IEnumerable<User> users)
        {
            Console.WriteLine("\n--- LISTE DES UTILISATEURS ---");
            foreach (var user in users)
            {
                Console.WriteLine(user.ToString());
            }
            if (!System.Linq.Enumerable.Any(users))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Aucun utilisateur trouvé.");
                Console.ResetColor();
            }
            Console.WriteLine("\nAppuyez sur une touche pour continuer...");
            Console.ReadKey();
        }

        /// <summary>
        /// Affiche les détails d'un utilisateur.
        /// </summary>
        public void DisplayUserDetails(User user)
        {
            if (user == null)
            {
                ShowError("Utilisateur introuvable.");
                return;
            }
            Console.WriteLine("\n--- DÉTAILS DE L'UTILISATEUR ---");
            Console.WriteLine(user.ToString());
        }

        /// <summary>
        /// Demande les informations pour créer ou modifier un utilisateur.
        /// </summary>
        public User GetUserInput(User existingUser = null)
        {
            var user = existingUser ?? new User();
            
            Console.WriteLine(existingUser == null ? "\n--- NOUVEL UTILISATEUR ---" : "\n--- MODIFIER UTILISATEUR ---");

            user.Name = ReadString("Nom : ", user.Name);
            user.Email = ReadString("Email : ", user.Email);
            user.Age = ReadInt("Âge : ", user.Age);

            return user;
        }

        /// <summary>
        /// Lit l'ID d'un utilisateur à manipuler.
        /// </summary>
        public int GetUserId()
        {
            return ReadInt("Entrez l'ID de l'utilisateur : ");
        }

        /// <summary>
        /// Affiche un message de succès.
        /// </summary>
        public void ShowMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nSUCCÈS : {message}");
            Console.ResetColor();
            System.Threading.Thread.Sleep(1500);
        }

        /// <summary>
        /// Affiche un message d'erreur.
        /// </summary>
        public void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nERREUR : {message}");
            Console.ResetColor();
            Console.WriteLine("Appuyez sur une touche pour continuer...");
            Console.ReadKey();
        }

        #region Helpers de Saisie

        private string ReadString(string prompt, string defaultValue = "")
        {
            while (true)
            {
                Console.Write(prompt + (string.IsNullOrEmpty(defaultValue) ? "" : $" [{defaultValue}]"));
                var input = Console.ReadLine();
                
                if (string.IsNullOrWhiteSpace(input))
                {
                    if (!string.IsNullOrEmpty(defaultValue)) return defaultValue;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("La valeur ne peut pas être vide.");
                    Console.ResetColor();
                    continue;
                }
                return input;
            }
        }

        private int ReadInt(string prompt, int defaultValue = 0)
        {
            while (true)
            {
                Console.Write(prompt + (defaultValue == 0 ? "" : $" [{defaultValue}]"));
                var input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input) && defaultValue != 0) return defaultValue;

                if (int.TryParse(input, out int result) && result > 0)
                {
                    return result;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Veuillez entrer un nombre entier positif valide.");
                Console.ResetColor();
            }
        }

        #endregion
    }
}
