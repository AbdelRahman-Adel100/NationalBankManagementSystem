using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace NationalBankManagementSystem.Models
{
    internal class Manager
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime HireDate { get; set; }

        public string BranchCode { get; set; }

        [InverseProperty(nameof(Branch.Manager))]
        public Branch? Branch { get; set; }
    }
}
