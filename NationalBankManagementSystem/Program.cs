using Azure;
using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Contexts;
using NationalBankManagementSystem.Operations;

namespace NationalBankManagementSystem
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using BankSystemDBContext dbContext = new();

            do
            {
                Console.WriteLine(" ");
                Console.WriteLine("========================================");
                Console.WriteLine("       National Bank - Management");
                Console.WriteLine("========================================");
                Console.WriteLine("1) Add a new Customer");
                Console.WriteLine("2) Open a new Account for a Customer");
                Console.WriteLine("3) Update Account Status (Active / Closed)");
                Console.WriteLine("4) Remove an Account from a Customer");
                Console.WriteLine("5) List all Customers (with accounts)");
                Console.WriteLine("0) Exit");
                Console.WriteLine("----------------------------------------");
                
                Console.WriteLine("\n Choose an option");

                int option = int.Parse(Console.ReadLine());
                
                if (option == 0)
                {
                    Console.WriteLine("Goodbye");
                    break;
                }

                try
                {
                    switch (option)
                    {
                        case 1:
                            AddingCustomer operations = new AddingCustomer();
                            await operations.AddCustomer();
                            break;
                        case 2:
                            OpeningAccount accountOperations = new OpeningAccount();
                            await accountOperations.OpenAccount();
                            break;
                        case 3:
                            UpdatingAccountStatus updateStatus = new UpdatingAccountStatus();
                            await updateStatus.UpdateAccountStatus();
                            break;
                        case 4:
                            RemovingAccFromCustomer removeAccount = new RemovingAccFromCustomer();
                            await removeAccount.RemoveAccountFromCustomer();
                            break;
                        case 5:
                            ListingCustomer listCustomers = new ListingCustomer();
                            await listCustomers.ListAllCustomers();
                            break;
                        default:
                            Console.WriteLine("Invalid option selected, Please try again");
                            break;
                    }
                }
                catch (DbUpdateException ex)
                {
                    Console.WriteLine($"\nDatabase error: {ex.GetBaseException().Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nOperation failed: {ex.Message}");
                }


            } while (true);
        }
    }
}
