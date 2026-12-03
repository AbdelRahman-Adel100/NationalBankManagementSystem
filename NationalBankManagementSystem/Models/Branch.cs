using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace NationalBankManagementSystem.Models
{
    internal class Branch
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }


        [InverseProperty(nameof(Manager.Branch))]
        public Manager? Manager { get; set; }
        public ICollection<Account> Accounts { get; set; } = new HashSet<Account>();
    
}
}
