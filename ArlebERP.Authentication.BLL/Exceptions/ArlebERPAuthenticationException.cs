using System;
using System.Collections.Generic;
using System.Text;

namespace ArlebERP.Authentication.BLL.Exceptions
{
    public class ArlebERPAuthenticationException: Exception
    {
        public int StatusCode { get; set; }

        public object Content { get; set; }

        public ArlebERPAuthenticationException(int statusCode, object content)
        {
            StatusCode = statusCode;
            Content = content;
        }
    }
}
