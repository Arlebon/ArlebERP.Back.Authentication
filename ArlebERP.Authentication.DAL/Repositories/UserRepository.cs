using ArlebERP.Authentication.DAL.Database;
using ArlebERP.Authentication.DL.Entities;
using EntityToolBox;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArlebERP.Authentication.DAL.Repositories
{
    public class UserRepository: BaseRepository<User>
    {
        public UserRepository(ArlebERPAuthenticationContext context) : base(context) { }

        public bool ExistByEmail(string email)
        {
            return _set.Any(u => u.Email == email);
        }

        public bool ExistByUsername(string username)
        {
            return _set.Any(u => u.Username == username);
        }

        public User? GetByUsernameOrEmail(string login)
        {
            return _set.FirstOrDefault(u => u.Username == login || u.Email == login);
        }
    }
}
