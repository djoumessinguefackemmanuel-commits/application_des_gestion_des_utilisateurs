using System;
using System.Collections.Generic;
using System.Linq;
using UserManagement.App.Models;

namespace UserManagement.App.Repositories
{
    /// <summary>
    /// Implémentation en mémoire du repository d'utilisateurs.
    /// </summary>
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users;
        private int _nextId;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="InMemoryUserRepository"/>.
        /// Ajoute quelques données de démonstration.
        /// </summary>
        public InMemoryUserRepository()
        {
            _users = new List<User>();
            _nextId = 1;

            // Données de démonstration
            Add(new User { Name = "Alice Martin", Email = "alice@example.com", Age = 28 });
            Add(new User { Name = "Bob Durand", Email = "bob@example.com", Age = 34 });
            Add(new User { Name = "Charlie Petit", Email = "charlie@example.com", Age = 25 });
        }

        /// <summary>
        /// Ajoute un utilisateur et lui assigne un ID automatique.
        /// </summary>
        public void Add(User user)
        {
            user.Id = _nextId++;
            _users.Add(user);
        }

        /// <summary>
        /// Récupère tous les utilisateurs de la liste.
        /// </summary>
        public IEnumerable<User> GetAll()
        {
            return _users.AsReadOnly();
        }

        /// <summary>
        /// Recherche un utilisateur par ID.
        /// </summary>
        public User GetById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        /// <summary>
        /// Met à jour un utilisateur dans la liste.
        /// </summary>
        public void Update(User user)
        {
            var index = _users.FindIndex(u => u.Id == user.Id);
            if (index != -1)
            {
                _users[index] = user;
            }
        }

        /// <summary>
        /// Supprime un utilisateur de la liste.
        /// </summary>
        public void Delete(int id)
        {
            var user = GetById(id);
            if (user != null)
            {
                _users.Remove(user);
            }
        }
    }
}
