using G_Net_40_EF04.Enums;
using G_Net_40_EF04.Models;
using Microsoft.EntityFrameworkCore;
using System;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace G_Net_40_EF04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("========================");
                Console.WriteLine("National Bank Management");
                Console.WriteLine("==========================");
                Console.WriteLine("1) Add new customer");
                Console.WriteLine("2) Open a new account for a customer");
                Console.WriteLine("3) Update account status (Active / Closed)");
                Console.WriteLine("4) Remove an account from customer");
                Console.WriteLine("5) List All customers (with accounts)");
                Console.WriteLine("0) Exit");
                Console.WriteLine("-----------------------------------------");
                Console.Write("Enter Choice:");
                string choice = Console.ReadLine();
                 switch (choice)
                {
                    case "1":
                        Addnewcustomer();
                        break;
                    case "2":
                        Openanewaccount();
                        break;
                    case "3":
                        Updateaccountstatus();
                        break;
                    case "4":
                        RemoveAccountFromCustomer();
                        break;
                    case "5":
                        ListAllCustomers();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }
  static void Addnewcustomer()
        {
            Console.WriteLine(" Add new customer ");
            Console.WriteLine("Full Name  : ");
            string fullName = Console.ReadLine();

            Console.Write("National ID  : ");
            string nationalId = Console.ReadLine();

            Console.Write("Date of Birth: (yyyy-MM-dd) ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime dob))
            {
                Console.WriteLine("invalid date");
                return;
            }
             Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Phone : ");
            string phone = Console.ReadLine();

            Console.Write("Address : ");
            string address = Console.ReadLine();

            Console.WriteLine("Customer Type:");
            Console.WriteLine("1) Individual");
            Console.WriteLine("2) Business");
            Console.Write("Choice: ");
            if (!int.TryParse(Console.ReadLine(), out int typeInput) || typeInput < 1 || typeInput > 2)
            {
                Console.WriteLine("invalid customer type.");
                return;
            }
           CustomerType customerType = (CustomerType)(typeInput - 1);
                using (var context = new BankdpContext())
                {
                    var customer = new Customer
                    {
                        CustomerName = fullName,
                        Nationalid = nationalId,
                        DateofBrith = dob,
                        Email = email,
                        Phonenumber = phone,
                        Address = address,
                        customerType = customerType
                    };

                    context.Customers.Add(customer);
                    context.SaveChanges();

                    Console.WriteLine($"customer created successfully. CustomerId = {customer.CustomerId}");
                    Console.WriteLine("press any key to return to the menu");
                    Console.ReadKey();
                }
            }
        static void Openanewaccount()
        {
            Console.WriteLine(" Open new account ");
            Console.Write("Account Number : ");
            if (!int.TryParse(Console.ReadLine(), out int accountNumberDisplay))
            {
                Console.WriteLine("Invalid account number");
                return;
            }
          Console.WriteLine("Account Type:");
            Console.WriteLine("1) Savings");
            Console.WriteLine("2) Current");
            Console.WriteLine("3) Business");
            Console.WriteLine("4) FixedDeposit");
            Console.Write("Choice: ");
            if (!int.TryParse(Console.ReadLine(), out int typeInput) || typeInput < 1 || typeInput > 4)
            {
                Console.WriteLine("invalid account type");
                return;
            }

            Console.Write("Branch Code  ");
            if (!int.TryParse(Console.ReadLine(), out int branchCode))
            {
                Console.WriteLine("Invalid branch code.");
                return;
            }

            Console.Write("Customer Id ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("Invalid customer id");
                return;
            }

            Console.WriteLine("Ownereship Type");
            Console.WriteLine("1) Primary");
            Console.WriteLine("2) CoHolder");
            Console.Write("Choice:");
            if (!int.TryParse(Console.ReadLine(), out int ownershipInput) || ownershipInput < 1 || ownershipInput > 2)
            {
                Console.WriteLine("Invalid ownership type");
                return;
            }

                using (var context = new BankdpContext())
                {
                    var customer = context.Customers.Find(customerId);
                    if (customer == null)
                    {
                        Console.WriteLine("Customer not found");
                        Console.WriteLine("Press any key to return to the menu");
                        Console.ReadKey();
                        return;
                    }

                    var branch = context.Branches.Find(branchCode);
                    if (branch == null)
                    {
                        Console.WriteLine("braanch not found");
                        Console.WriteLine("Press any key to return to the menu");
                        Console.ReadKey();
                        return;
                    }

                    var customerAccount = new CustomerAccount
                    {
                        CustomerId = customerId,
                        AccountNumber = accountNumberDisplay,
                        OwnershipStartDate = DateTime.Now,
                        OwnershipType = (OwnershipType)(ownershipInput - 1),
                        AccountStatus = AccountStatus.Active
                    };
                     context.CustomerAccounts.Add(customerAccount);
                    context.SaveChanges();
                    Console.WriteLine($"Validating branch{branch.Name} and customer #3");
                    Console.WriteLine($"Account linkeed to customer 3 as Primary owner");
                    Console.WriteLine("Press any key to return to the menu");
                    Console.ReadKey();
                }
        }
        static void Updateaccountstatus()
        {

                Console.WriteLine("Update account status ");

                using (var context = new BankdpContext())
                {
                    Console.Write("account Number ");
                    if (!int.TryParse(Console.ReadLine(), out int accountNumber))
                    {
                        Console.WriteLine("Invalid");
                        return;
                    }

                    var account = context.Accounts.Find(accountNumber);
                   
                Console.Write("customer Id  : ");
                    if (!int.TryParse(Console.ReadLine(), out int customerId))
                    {
                        Console.WriteLine("Invalid customer id");
                        return;
                    }

                    var customerAccount = context.CustomerAccounts.FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);
                    if (customerAccount == null)
                    {
                        Console.WriteLine("customer Account not found");
                        return;
                    }

                    Console.WriteLine("new status:");
                    Console.WriteLine(" 1) Active");
                    Console.WriteLine(" 2) Closed");
                    Console.Write("Choice: ");
                    if (!int.TryParse(Console.ReadLine(), out int statusInput) || statusInput < 1 || statusInput > 2)
                    {
                        Console.WriteLine("Invalid choice");
                        return;
                    }

                    AccountStatus newStatus = statusInput == 1 ? AccountStatus.Active : AccountStatus.Closed;
                    customerAccount.AccountStatus = newStatus;
                    context.SaveChanges();
                    Console.WriteLine($"Status updated {newStatus}");
                   Console.WriteLine("Press any key to retuurn to the menu");
                    Console.ReadKey();
                }
            }
              static void RemoveAccountFromCustomer()
        {
            Console.WriteLine("- remove Account From Customer ");
            Console.Write("account Number  ");
            if (!int.TryParse(Console.ReadLine(), out int accountNumber))
            {
                Console.WriteLine("invalid account number");
                Console.WriteLine("Press any key to return to the menu");
                Console.ReadKey();
                return;
            }

            Console.Write("customer Id ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("invalid customer ID");
                Console.WriteLine("Press any key to return to the menu");
                Console.ReadKey();
                return;
            }

            using (var context = new BankdpContext())
                {
                    var customerAccount = context.CustomerAccounts
                        .FirstOrDefault(x => x.CustomerId == customerId && x.AccountNumber == accountNumber);

                    if (customerAccount == null)
                    {
                        Console.WriteLine("Customer Account link not found");
                        Console.WriteLine("press any key to return to the menu");
                        Console.ReadKey();
                        return;
                    }
                    context.CustomerAccounts.Remove(customerAccount);
                    context.SaveChanges();
                    Console.WriteLine("Ownership link deleted");
                    Console.WriteLine($"That was the last owner account '{accountNumber}' was also removed");
                    Console.WriteLine("Press any key to return to the menu");
                    Console.ReadKey();
                }
            }
        static void ListAllCustomers()
        {
            Console.WriteLine("All Customers ");
            using (var context = new BankdpContext())
            {
                var customers = context.Customers
                    .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                    .ThenInclude(a => a.Branch)
                    .ToList();

                foreach (var customer in customers)
                {
                    if (customer.CustomerAccounts.Count == 0)
                    {
                        Console.WriteLine($"#{customer.CustomerId} {customer.CustomerName} ({customer.customerType}) - (no accounts)");
                    }
                    else
                    {
                        foreach (var ca in customer.CustomerAccounts)
                        {
                            Console.WriteLine($"#{customer.CustomerId} {customer.CustomerName} ({customer.customerType}) | Balance: {ca.Account.Currentbalance:N3,2}     | {ca.OwnershipType} {ca.AccountStatus}   | @ {ca.Account.Branch?.Name ?? "Unknown"} Branch");
                        }
                    }
                }

                Console.WriteLine("Press any key to return to the menu...");
                Console.ReadKey();
            }
        }
       }
}
