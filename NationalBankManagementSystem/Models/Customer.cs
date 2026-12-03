using NationalBankManagementSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NationalBankManagementSystem.Models
{
    internal class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(14, MinimumLength = 14)]
        public string NationalId { get; set; } 
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; } 
        public string PhoneNumber { get; set; }
        public CustomerType CustomerType { get; set; }

        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new HashSet<CustomerAccount>();

    }
}
