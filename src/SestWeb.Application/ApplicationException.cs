using System;

namespace SestWeb.Application
{
    public class ApplicationException : Exception
    {
        public ApplicationException(string businessMessage) : base(businessMessage)
        {
        }
    }
}
