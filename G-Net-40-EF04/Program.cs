using G_Net_40_EF04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.VisualBasic;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Net.Http.Headers;
using System.Net.WebSockets;

namespace G_Net_40_EF04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            #region Part3
            using ApplicationDbcontext dbcontext = new();
            while (true) 
            {
                Console.Clear();
                Console.WriteLine("==============================");
                Console.WriteLine("  National Bank - Management ");
                Console.WriteLine("==============================");
                Console.WriteLine("1) Add a new Customer");
                Console.WriteLine("2) Open a new Account for a Customer");
                Console.WriteLine("3) Update Account Status (Active / Closed)");
                Console.WriteLine("4) Remove an Account from a Customer  ");
                Console.WriteLine("5) List all Customers (with accounts) ");
                Console.WriteLine("0) Exit");
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Enter Choice:");
                Boolean check =  int.TryParse(Console.ReadLine(),out int number);
                    if (check)
                    {
                        if (number == 1)
                        {
                            Console.Clear(); 
                            Console.WriteLine("---Add New customer---");
                            Console.Write("Full Name: ");
                            string fullname = Console.ReadLine();
                            Console.Write("National id: ");
                            int NationalId = int.Parse(Console.ReadLine());
                            Console.Write("Data of Birth: (yyyy-mm-dd) ");
                            DateTime Dob= DateTime.Parse(Console.ReadLine());
                            Console.Write("Email: ");
                             string Email = Console.ReadLine();
                        Console.Write("Phone: ");
                        string phone = Console.ReadLine();
                        Console.Write("Address:");
                        string address = Console.ReadLine();
                        Console.WriteLine("Customer Type:");
                        Console.WriteLine("1) Individual");
                        Console.WriteLine("2) Business");
                        int choise = int.Parse(Console.ReadLine());
                        string custType;
                             if (choise == 1)
                             {
                                 custType = "Individual";
                             }
                             else if (choise == 2)
                             {
                                  custType = "Business";
                             }
                        else
                        {
                            custType = "don't exist";
                        }
                       Customer customer = new Customer() { FullName = fullname, NationalId = NationalId, DateOfBirth = Dob, Email = Email, PhoneNumber = phone, Address = address, CustomerType = custType };
                            dbcontext.customers.Add(customer);
                            dbcontext.SaveChanges();
                            Console.WriteLine($"Customer Created Successfully. CustomerId = {customer.Id}");
                          Console.Write("Press any key to return to the menu...");
                            Console.ReadLine();
                        }
                        else if (number == 2)
                        {
                        Console.Clear();
                        Console.WriteLine("---Open New Account---");
                        Console.Write("Account Number: ");
                        int accountNumber = int.Parse(Console.ReadLine());
                        Console.WriteLine("Account Type: ");
                        Console.WriteLine("1) Savings");
                        Console.WriteLine("2) Current");
                        Console.WriteLine("3) Busniess");
                        int choise = int.Parse(Console.ReadLine());
                        string accountType;
                        if (choise == 1)
                        {
                            accountType = "Savings";
                        }
                        else if (choise == 2)
                        {
                            accountType = "Current";
                        }
                        else if (choise == 3)
                        {
                            accountType = "Busniess";
                        }
                        else
                        {
                            accountType = "don't exist";
                        }
                            Console.Write("Branch Code : ");
                        int  branchCode = int.Parse(Console.ReadLine());
                        Console.Write("Customer Id : ");
                        int CustomerID = int.Parse(Console.ReadLine());
                        Console.WriteLine("OwnerShip Role: ");
                        Console.WriteLine("1) Primary");
                        Console.WriteLine("2) CoHolder");
                        int choise2 = int.Parse(Console.ReadLine());
                        string OwnershipRole;
                        if (choise2 == 1)
                        {
                            OwnershipRole = "Primary";
                        }
                        else if (choise == 2)
                        {
                            OwnershipRole = "CoHolder";
                        }
                        else
                        {
                            OwnershipRole = "don't exist";
                        }
                            var customarExist = dbcontext.customers.Any(c => c.Id == CustomerID);
                             var branchExist = dbcontext.Branches.Any(c => c.Code == branchCode);
                        if (!customarExist)
                        {
                            Console.WriteLine("customer not exist");
                            Console.Write("Press any key to return to the menu...");
                            Console.ReadLine();
                            continue;
                        }
                        if (!branchExist)
                        {
                            Console.WriteLine("branch not exist");
                            Console.Write("Press any key to return to the menu...");
                            Console.ReadLine();
                            continue;
                        }
                        Console.WriteLine($"validating branch '{branchCode}' and customer #{CustomerID}  ");
                        var account = new Account()
                        {
                            AccountType = accountType,
                            BranchId = branchCode,
                            OwnerShipRole = OwnershipRole
                        };
                        dbcontext.accounts.Add(account);
                        dbcontext.SaveChanges();
                        var relation = new Cust_Acc()
                        {
                            custId = CustomerID,
                            accID = account.AccountNumber
                        };
                        dbcontext.cust_Accs.Add(relation);
                        dbcontext.SaveChanges();
                        Console.WriteLine($"Account {account.AccountNumber} created and linked to customer {CustomerID} as primary key");
                        Console.Write("Press any key to return to the menu...");
                        Console.ReadLine();
                    }
                        else if (number == 3) 
                        {
                        Console.Clear();
                        Console.WriteLine("---Update Account Status---");
                        Console.Write("Account Number: ");
                        var accNumber = int.Parse(Console.ReadLine());
                        Console.Write("Customer Id: ");
                        var cusId = int.Parse(Console.ReadLine());
                        Console.WriteLine("New Status: ");
                        Console.WriteLine("Account Type: ");
                        Console.WriteLine("1) Active");
                        Console.WriteLine("2) Closed");
                        Console.WriteLine("choise:");
                        int choise = int.Parse(Console.ReadLine());
                        string accountType;
                        if (choise == 1)
                        {
                            accountType = "Active";
                        }
                        else if (choise == 2)
                        {
                            accountType = "closed";
                        }
                        else
                        {
                            accountType = "don't exist";
                        }
                        var customarExist2= dbcontext.customers.Any(c => c.Id == cusId);
                        var accountExist2 = dbcontext.accounts.Any(c => c.AccountNumber ==accNumber );
                        if (!customarExist2)
                        {
                            Console.WriteLine("customer not exist");
                            Console.Write("Press any key to return to the menu...");
                            Console.ReadLine();
                            continue;
                        }
                        if (!accountExist2)
                        {
                            Console.WriteLine("account not exist");
                            Console.Write("Press any key to return to the menu...");
                            Console.ReadLine();
                            continue;
                        }
                       var account_customer = dbcontext.cust_Accs.First(p=>p.custId==cusId && p.accID==accNumber);
                        account_customer.AccountStatus = accountType;
                        dbcontext.Update(account_customer);
                        dbcontext.SaveChanges();
                        Console.WriteLine($"state updated to {account_customer.AccountStatus}");
                        Console.Write("Press any key to return to the menu...");
                            Console.ReadLine();
                        }
                        else if (number == 4)
                        {
                        Console.Clear();
                        Console.WriteLine("---Remove Account From Customer---");
                        Console.Write("Account Number: ");
                        var acc_Number = int.Parse(Console.ReadLine());

                        Console.Write("Customer Id: ");
                        var cus_Id = int.Parse(Console.ReadLine());
                        var customarExist3 = dbcontext.customers.Any(c => c.Id == cus_Id);
                        var accountExist3 = dbcontext.accounts.Any(c => c.AccountNumber == acc_Number);
                        if (!customarExist3)
                        {
                            Console.WriteLine("customer not exist");
                            Console.Write("Press any key to return to the menu...");
                            Console.ReadLine();
                            continue;
                        }
                        if (!accountExist3)
                        {
                            Console.WriteLine("account not exist");
                            Console.Write("Press any key to return to the menu...");
                            Console.ReadLine();
                            continue;
                        }
                        var accountCustomer = dbcontext.cust_Accs.First(p => p.custId == cus_Id && p.accID == acc_Number);
                        dbcontext.Remove(accountCustomer);
                        dbcontext.SaveChanges();
                        Console.WriteLine("Ownership link Deleted");
                        Console.WriteLine($"     that was the last owner - acount '{accountCustomer.accID}' was also removed ");
                        Console.Write("Press any key to return to the menu...");
                            Console.ReadLine();
                        }
                        else if (number == 5)
                        {
                        Console.Clear();
                        Console.WriteLine("---All Customers---");
                        var cust= dbcontext.customers.Include(p=>p.cust_Accs)
                            .ThenInclude(g=>g.account).ThenInclude(b=>b.branch).ToList();
                        int count = 0;
                        foreach (var cus in cust)
                        {
                            count++;

                            Console.WriteLine($"#{count} {cus.FullName} ({cus.CustomerType})");

                            if (cus.cust_Accs == null || cus.cust_Accs.Count == 0)
                            {
                                Console.WriteLine("   No accounts");
                                continue;
                            }

                            foreach (var acc in cus.cust_Accs)
                            {
                                Console.WriteLine(
                                    $"   {acc.account.branch.Code} | {acc.account.AccountType} | " +
                                    $"balance = {acc.account.currentBalance} | {acc.account.OwnerShipRole} | {acc.AccountStatus} " +
                                    $"@ {acc.account.branch.Address}  {acc.account.branch.Name}"
                                );
                            }
                        }

                        Console.Write("Press any key to return to the menu...");
                            Console.ReadLine();
                        }
                        else if (number == 0)
                        {
                        break;
                        }

                    }
                    else
                    {
                        Console.WriteLine("invalid input, please enter a valid number");
                        Console.Write("Press any key to return to the menu...");
                        Console.ReadLine();
                    }
                }
            #endregion
        }
    }
}
