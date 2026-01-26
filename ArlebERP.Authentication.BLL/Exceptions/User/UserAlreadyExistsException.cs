using System;
using System.Collections.Generic;
using System.Text;

namespace ArlebERP.Authentication.BLL.Exceptions.User
{
    internal class UserAlreadyExistsException: AlreadyExistsException
    {
        public UserAlreadyExistsException(string message) : base(message) { }

        public UserAlreadyExistsException() : base("Username or email not available") { }
    }
}
