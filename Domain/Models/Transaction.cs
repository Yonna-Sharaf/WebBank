using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Transaction
    {
        public bool IsSuccessful { get; private set; }
        public decimal NewBalance { get; private set; }
        public string Message { get; private set; }


        private Transaction(bool isSuccess, decimal balance, string message)
        {
            IsSuccessful = isSuccess;
            NewBalance = balance;
            Message = message;
        }


        public static Transaction Success(decimal balance, string message) =>
        new Transaction(true, balance, message);


        public static Transaction Failure(string message) =>
        new Transaction(false, 0, message);
    }
}
