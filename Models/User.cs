using System;

namespace UserManagement.App.Models
{
    /// <summary>
    /// Représente un utilisateur dans le système.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Obtient ou définit l'identifiant unique de l'utilisateur.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de l'utilisateur.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit l'adresse e-mail de l'utilisateur.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Obtient ou définit l'âge de l'utilisateur.
        /// </summary>
        public int Age { get; set; }

        /// <summary>
        /// Retourne une chaîne de caractères représentant l'objet actuel.
        /// </summary>
        /// <returns>Une chaîne qui représente l'utilisateur.</returns>
        public override string ToString()
        {
            return $"[ID: {Id}] {Name} ({Age} ans) - Email: {Email}";
        }
    }
}
