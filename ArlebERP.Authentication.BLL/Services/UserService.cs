using ArlebERP.Authentication.DAL.Repositories;
using ArlebERP.Authentication.DL.Entities;
using Isopoh.Cryptography.Argon2;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArlebERP.Authentication.BLL.Services
{
    public class UserService
    {
        private readonly UserRepository _userRepository;

        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void Register(User user)
        {
            if (_userRepository.ExistByUsername(user.Username) || _userRepository.ExistByEmail(user.Email))
            {
                throw new Exception("User with this username or email already exists");
            }

            user.Password = Argon2.Hash(user.Password);

            _userRepository.Add(user);
        }

        public User Login(string login, string password)
        {
            User? user = _userRepository.GetByUsernameOrEmail(login);

            if (user == null)
            {
                throw new NotImplementedException();
            }

            if(!Argon2.Verify(user.Password, password))
            {
                throw new NotImplementedException();
            }

            return user;
        }
    }
}
