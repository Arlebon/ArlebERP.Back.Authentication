using ArlebERP.Authentication.DL.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArlebERP.Authentication.DL.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;

        public Role Role { get; set; }
    }
}
