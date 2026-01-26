using System;
using System.Collections.Generic;
using System.Text;

namespace ArlebERP.Authentication.BLL.Exceptions
{
    public class BadRequestException: ArlebERPAuthenticationException
    {
        public BadRequestException(object content): base(400, content) { }
    }
}
