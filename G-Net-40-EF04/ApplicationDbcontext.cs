using G_Net_40_EF04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_EF04
{
    internal class ApplicationDbcontext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(@"Server=localhost;Database=BankSystem;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        #region DBset 
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Customer> customers { get; set; }
        public DbSet<Manager> managers { get; set; }
        public DbSet<Transaction> transactions { get; set; }
        public DbSet<Account> accounts { get; set; }
        public DbSet<Cust_Acc> cust_Accs { get; set; }

        #endregion
        #region Fluent Api 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Part1
            #region Relation Branch and Manager 
            modelBuilder.Entity<Manager>().HasOne(m => m.Branch).WithOne(b => b.manager)
                .HasForeignKey<Manager>(m => m.BranchId);
            #endregion
            #region Relation between transaction and account 
            modelBuilder.Entity<Transaction>().HasOne(t => t.Account).WithMany(a => a.transaction)
                .HasForeignKey(a => a.AccountNum).IsRequired();
            #endregion
            #region Relation between Branch and account
            modelBuilder.Entity<Account>().HasOne(a => a.branch).WithMany(b => b.accounts)
                .HasForeignKey(a => a.BranchId).IsRequired();
            #endregion
            #region Relation betwen custmore and account 
            modelBuilder.Entity<Cust_Acc>().HasKey(n => new { n.accID, n.custId });
            modelBuilder.Entity<Cust_Acc>(c =>
            {
                c.HasOne(n => n.Customer).WithMany(m => m.cust_Accs).HasForeignKey(m => m.custId);
                c.HasOne(n => n.account).WithMany(m => m.cust_Accs).HasForeignKey(m => m.accID);
            });
            #endregion 
            #endregion
            #region Part2
            #region Data seeding 
            modelBuilder.Entity<Manager>().HasData(new Manager()
            {
                Id = 1,
                FullName = "mohamed ahmed",
                Email = "mohamed@gmail.com",
                PhoneNumber = "01054512347",
                HireDate = new DateTime(2024, 1, 1),
                BranchId = 1234
            });
            modelBuilder.Entity<Branch>().HasData(new Branch()
            {
                Code = 1234,
                Name = "Main Branch",
                Address = "nasr ciry",
                PhoneNumber = "01054672138"
            });

            #endregion 
            #endregion
        }
        #endregion

        
    }
}
