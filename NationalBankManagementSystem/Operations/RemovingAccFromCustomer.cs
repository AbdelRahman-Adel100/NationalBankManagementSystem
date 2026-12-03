using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Contexts;
using NationalBankManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NationalBankManagementSystem.Operations
{
    internal class RemovingAccFromCustomer
    {

        public async Task RemoveAccountFromCustomer()
        {
            using BankSystemDBContext dbContext = new();

            Console.WriteLine("\n Remove Account From Customer");

            Console.Write("Account Number: ");
            string accountNumber = Console.ReadLine() ?? "";

            while (string.IsNullOrWhiteSpace(accountNumber))
            {
                Console.WriteLine("Account Number cannot be empty");
                Console.Write("Account Number: ");
                accountNumber = Console.ReadLine() ?? "";
            }

            Console.Write("Customer Id: ");

            int customerId;

            while (!int.TryParse(Console.ReadLine(), out customerId) || customerId <= 0)
            {
                Console.WriteLine("Invalid Customer Id");
                Console.Write("Customer Id: ");
            }


            CustomerAccount? customerAccount =
                dbContext.CustomerAccounts
                .FirstOrDefault(ca =>ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

            if (customerAccount == null)
            {
                Console.WriteLine("Account ownership not found");
                return;
            }

            dbContext.CustomerAccounts.Remove(customerAccount);

            try
            {
                await dbContext.SaveChangesAsync();
                Console.WriteLine("\nOwnership link deleted");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Cannot update account status {ex.GetBaseException().Message}");
            }

            bool hasOtherOwners = await dbContext.CustomerAccounts
                .AnyAsync(ca =>ca.AccountNumber == accountNumber);

            if (!hasOtherOwners)
            {
                Account? account = await dbContext.Accounts.FindAsync(accountNumber);

                if (account != null)
                {
                    dbContext.Accounts.Remove(account);

                    try
                    {
                        await dbContext.SaveChangesAsync();

                        Console.WriteLine($"Account with Account Number: '{accountNumber}' was also removed");
                    }
                    catch (DbUpdateException ex)
                    {
                        Console.WriteLine($"Cannot update account status {ex.GetBaseException().Message}");
                    }
                }
            }
            else
            {
                Console.WriteLine(
                    "Account still has other owners, It was not deleted"
                );
            }
        }

    }
}
