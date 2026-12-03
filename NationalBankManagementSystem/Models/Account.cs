using NationalBankManagementSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NationalBankManagementSystem.Models
{
    internal class Account
    {
        public string AccountNumber { get; set; }
        public decimal CurrentBalance { get; set; }
        public AccountType AccountType { get; set; }
        [Required]
        public DateTime OpeningDate { get; set; }

        [Required]
        public string BranchCode { get; set; }
        public Branch Branch { get; set; } 
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new HashSet<CustomerAccount>();
        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();
    }
}
