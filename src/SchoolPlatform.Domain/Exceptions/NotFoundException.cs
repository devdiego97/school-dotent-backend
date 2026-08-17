using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Domain.Exceptions
{
    public class NotFoundException : BusinessException
    {
        public NotFoundException(string message) : base(message)
        {
        }
    }
}
