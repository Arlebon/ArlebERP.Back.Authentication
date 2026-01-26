using System;
using System.Collections.Generic;
using System.Text;

namespace ArlebERP.Authentication.BLL.Exceptions.User
{
    public class UserBadRequestException: BadRequestException
    {
        public UserBadRequestException(string message): base(message) { }

        public UserBadRequestException() : base("Login failed") { }
    }
}
