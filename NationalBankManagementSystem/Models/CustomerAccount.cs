using NationalBankManagementSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NationalBankManagementSystem.Models
{
    internal class CustomerAccount
    {
        public int CustomerId { get; set; }
        [Required]
        public string AccountNumber { get; set; } 
        public OwnershipType OwnershipType { get; set; }
        public DateTime OwnershipStartDate { get; set; }
        public AccountStatus AccountStatus { get; set; }

        public Customer Customer { get; set; }
        public Account Account { get; set; }
    }
}
