using System.Collections.Generic;
using UserManagement.App.Models;

namespace UserManagement.App.Repositories
{
    /// <summary>
    /// Interface définissant les opérations CRUD pour la gestion des utilisateurs.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Ajoute un nouvel utilisateur.
        /// </summary>
        /// <param name="user">L'utilisateur à ajouter.</param>
        void Add(User user);

        /// <summary>
        /// Récupère tous les utilisateurs.
        /// </summary>
        /// <returns>Une liste de tous les utilisateurs.</returns>
        IEnumerable<User> GetAll();

        /// <summary>
        /// Récupère un utilisateur par son identifiant.
        /// </summary>
        /// <param name="id">L'identifiant de l'utilisateur.</param>
        /// <returns>L'utilisateur trouvé ou null.</returns>
        User GetById(int id);

        /// <summary>
        /// Met à jour les informations d'un utilisateur existant.
        /// </summary>
        /// <param name="user">L'utilisateur avec les nouvelles informations.</param>
        void Update(User user);

        /// <summary>
        /// Supprime un utilisateur par son identifiant.
        /// </summary>
        /// <param name="id">L'identifiant de l'utilisateur à supprimer.</param>
        void Delete(int id);
    }
}
