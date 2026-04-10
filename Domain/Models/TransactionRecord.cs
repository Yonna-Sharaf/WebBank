using System;

namespace Domain.Models
{
    public class TransactionRecord
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public string? AccountCode { get; set; }
        public string Type { get; set; } = null!; // Deposit, Withdraw, Transfer
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string? Description { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // For transfers, optional counterparty
        public string? CounterpartyAccountCode { get; set; }
    }
}
