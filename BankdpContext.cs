using G_Net_40_EF04.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_EF04
{
    internal class BankdpContext : DbContext

    {
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(@"Server=LAPTOP-KKMVCP45\SQLEXPRESS;Database=BankDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder model)
        {
            model.Entity<Branch>().HasOne(c => c.Manager).WithOne(m => m.branch).HasForeignKey<Branch>(v => v.ManagerID);
            model.Entity<Account>().HasMany(c => c.Transactions).WithOne(m => m.Account).HasForeignKey(v => v.AccountNumber);

            model.Entity<CustomerAccount>()
                .HasKey(ca => new { ca.CustomerId, ca.AccountNumber });

            model.Entity<CustomerAccount>()
                .HasOne(ca => ca.Customer)
                .WithMany(c => c.CustomerAccounts)
                .HasForeignKey(ca => ca.CustomerId);

            model.Entity<CustomerAccount>()
                .HasOne(ca => ca.Account)
                .WithMany(a => a.CustomerAccounts)
                .HasForeignKey(ca => ca.AccountNumber);

            // Configure decimal precision to avoid truncation warnings
            model.Entity<Account>().Property(a => a.Currentbalance).HasPrecision(18, 2);
            model.Entity<Transaction>().Property(t => t.TransactionAmount).HasPrecision(18, 2);

          
            model.Entity<Branch>().HasData(new Branch { Code = 1, Name = "Downtown", Address = "15 Ain shams St", Phonenumber = "012443546789", ManagerID = 1 });
            model.Entity<Manager>().HasData(new Manager { Id = 1, FullName = "superman", email = "polasasea@gmail.com", phonenumber = "012846208432", Hiredate = new DateTime(2026,1,12) });

            model.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "John Wick", Address = "10 shubra Ave", Phonenumber = "01284421341", Nationalid ="32010248329412", Email = "john@example.com", DateofBrith = new DateTime(1987,5,23), customerType = Enums.CustomerType.Individual },
                new Customer { CustomerId = 2, CustomerName = "Spiderman", Address = "200 madina nasr Rd", Phonenumber = "0222222222", Nationalid = "49274300214182", Email = "met@afmailexample", DateofBrith = new DateTime(2001,1,28), customerType = Enums.CustomerType.Business }
            );

            model.Entity<Account>().HasData(
                new Account { AccountNumber = 1001, Currentbalance = 1000m, accounttype = Enums.AccountType.Savings, Openingdate = new DateTime(2021,2,1), Branchcode = 1 }
            );

            model.Entity<Transaction>().HasData(
                new Transaction { TransactionNumber = 1, TransactionDate = DateTime.UtcNow.AddDays(-10), TransactionAmount = 500m, transactionType = Enums.TransactionType.Deposit, Note = "Initial deposit", AccountNumber = 1001 }
            );

            model.Entity<CustomerAccount>().HasData(
                new { CustomerId = 1, AccountNumber = 1001, OwnershipStartDate = new DateTime(2021,8,1), OwnershipType = Enums.OwnershipType.PrimaryHolder, AccountStatus = Enums.AccountStatus.Active },
                new { CustomerId = 2, AccountNumber = 1001, OwnershipStartDate = new DateTime(2021,10,1), OwnershipType = Enums.OwnershipType.CoHolder, AccountStatus = Enums.AccountStatus.Active }
            );
        }

    }
}
