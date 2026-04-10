using System.Reflection;
using System.Security.Principal;

namespace Domain.Models
{
    public class Account
    {
        public int Id { get; private set; }
        public string? AccountCode { get; private set; }
        public decimal Balance { get; private set; }
        public string Password { get; private set; }
        public DateTime DateOfCreation { get; private set; }


        public long CustomerId { get; set; }
        public Customer? Customer { get; private set; }
        private Account() 
        {
            Password = string.Empty;
        }


        public Account(decimal balance, Customer customer, string password)
        {
            Id = Id;
            Balance = balance;
            Customer = customer;
            Password = password;
            DateOfCreation = DateTime.Now;
        }


        public Transaction Withdraw(decimal amount)
        {
            if (amount <= 0) return Transaction.Failure("Amount must be greater than zero.");
            if (amount > Balance) return Transaction.Failure("Insufficient balance.");


            Balance -= amount;
            return Transaction.Success(Balance, "Withdraw successful.");
        }

        public Transaction Deposit(decimal amount)
        {
            if (amount <= 0) return Transaction.Failure("Amount must be greater than zero.");


            Balance += amount;
            return Transaction.Success(Balance, "Deposit successful.");
        }


        public Transaction Transfer(Account receiverAccount, decimal amount)
        {
            if (receiverAccount == null) return Transaction.Failure("Receiver account not found.");
            if (amount <= 0) return Transaction.Failure("Amount must be greater than zero.");
            if (amount > Balance) return Transaction.Failure("Insufficient balance.");


            Balance -= amount;
            receiverAccount.Balance += amount;


            return Transaction.Success(Balance, "Transfer successful.");
        }

    }
}
