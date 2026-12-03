using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Contexts;
using NationalBankManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NationalBankManagementSystem.Operations
{
    internal class ListingCustomer
    {

        public async Task ListAllCustomers()
        {
            using BankSystemDBContext dbContext = new();


            Console.WriteLine("\nAll Customers");


            var customers = await dbContext.Customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .ToListAsync();

            if (customers.Count == 0)
            {
                Console.WriteLine("No Customers Found");
                return;
            }

            int counter = 1;

            foreach (Customer c in customers)
            {
                Console.WriteLine($"\n#{counter} {c.FullName} ({c.CustomerType})");

                counter++;

                if (c.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("(no accounts)");
                    continue;
                }

                foreach (CustomerAccount ca in c.CustomerAccounts)
                {
                    Account account = ca.Account;

                    Console.WriteLine(
                        $"Account: {account.AccountNumber} | " +
                        $"Type: {account.AccountType} | " +
                        $"Balance: {account.CurrentBalance} | " +
                        $"Ownership: {ca.OwnershipType} | " +
                        $"Status: {ca.AccountStatus} | " +
                        $"Branch: {account.Branch.Name}"
                    );
                }
            }
        }

    }
}
