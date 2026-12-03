using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NationalBankManagementSystem.Models
{
    internal class Transaction
    {
        public string TransactionNumber { get; set; }
        [Required]
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        [Required]
        public string TransactionType { get; set; }
        public string? Note { get; set; }

        public string AccountNumber { get; set; }
        public Account Account { get; set; }
    }
}
