using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionTask
{
    public class InvalidDepositException : Exception
    {
        public InvalidDepositException(string message) : base(message) { }
    }

    public class InvalidWithdrawException : Exception
    {
        public InvalidWithdrawException(string message) : base(message) { }
    }

    public class InsufficientFundsException : Exception
    {
        public InsufficientFundsException(string message) : base(message) { }
    }

    public class InvalidOwnerException : Exception
    {
        public InvalidOwnerException(string message) : base(message) { }
    }
}
