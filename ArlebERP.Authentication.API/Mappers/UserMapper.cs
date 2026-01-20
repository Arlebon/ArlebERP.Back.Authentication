using ArlebERP.Authentication.API.Models.User;
using ArlebERP.Authentication.DL.Entities;
using ArlebERP.Authentication.DL.Enums;

namespace ArlebERP.Authentication.API.Mappers
{
    public static class UserMapper
    {
        public static User ToUser(this UserRegisterFormDTO user)
        {
            return new User()
            {
                Username = user.Username,
                Email = user.Email,
                Password = user.Password,
                Role = Role.User,
            };
        }
    }
}
