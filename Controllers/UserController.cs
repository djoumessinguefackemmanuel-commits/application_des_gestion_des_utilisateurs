using System;
using UserManagement.App.Models;
using UserManagement.App.Repositories;
using UserManagement.App.Views;

namespace UserManagement.App.Controllers
{
    /// <summary>
    /// Contrôleur gérant la logique métier et la coordination entre la vue et le repository.
    /// </summary>
    public class UserController
    {
        private readonly IUserRepository _repository;
        private readonly UserView _view;

        /// <summary>
        /// Initialise une nouvelle instance du contrôleur avec ses dépendances.
        /// </summary>
        /// <param name="repository">Le repository d'utilisateurs.</param>
        /// <param name="view">La vue utilisateur.</param>
        public UserController(IUserRepository repository, UserView view)
        {
            _repository = repository;
            _view = view;
        }

        /// <summary>
        /// Démarre la boucle principale de l'application.
        /// </summary>
        public void Run()
        {
            bool exit = false;
            while (!exit)
            {
                string choice = _view.ShowMenu();
                switch (choice)
                {
                    case "1":
                        ListUsers();
                        break;
                    case "2":
                        AddUser();
                        break;
                    case "3":
                        UpdateUser();
                        break;
                    case "4":
                        DeleteUser();
                        break;
                    case "5":
                        exit = true;
                        break;
                    default:
                        _view.ShowError("Option invalide.");
                        break;
                }
            }
        }

        private void ListUsers()
        {
            try
            {
                var users = _repository.GetAll();
                _view.DisplayUsers(users);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Erreur lors de la récupération des utilisateurs : {ex.Message}");
            }
        }

        private void AddUser()
        {
            try
            {
                User newUser = _view.GetUserInput();
                _repository.Add(newUser);
                _view.ShowMessage("Utilisateur ajouté avec succès !");
            }
            catch (Exception ex)
            {
                _view.ShowError($"Erreur lors de l'ajout : {ex.Message}");
            }
        }

        private void UpdateUser()
        {
            try
            {
                int id = _view.GetUserId();
                User userToUpdate = _repository.GetById(id);

                if (userToUpdate != null)
                {
                    _view.DisplayUserDetails(userToUpdate);
                    User updatedData = _view.GetUserInput(userToUpdate);
                    _repository.Update(updatedData);
                    _view.ShowMessage("Utilisateur mis à jour avec succès !");
                }
                else
                {
                    _view.ShowError("Utilisateur non trouvé.");
                }
            }
            catch (Exception ex)
            {
                _view.ShowError($"Erreur lors de la mise à jour : {ex.Message}");
            }
        }

        private void DeleteUser()
        {
            try
            {
                int id = _view.GetUserId();
                User userToDelete = _repository.GetById(id);

                if (userToDelete != null)
                {
                    _repository.Delete(id);
                    _view.ShowMessage("Utilisateur supprimé avec succès !");
                }
                else
                {
                    _view.ShowError("Utilisateur non trouvé.");
                }
            }
            catch (Exception ex)
            {
                _view.ShowError($"Erreur lors de la suppression : {ex.Message}");
            }
        }
    }
}
