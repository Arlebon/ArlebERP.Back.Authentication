using System;
using System.Collections.Generic;
using System.Text;

namespace ArlebERP.Authentication.BLL.Exceptions
{
    public class AlreadyExistsException: ArlebERPAuthenticationException
    {
        public AlreadyExistsException(object content): base(409, content) { }
    }
}
