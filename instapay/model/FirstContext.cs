using InstaPay.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace instapay.model
{
    public class FirstContext : IdentityDbContext<AppUser>
    {
        public FirstContext(DbContextOptions<FirstContext> options) : base(options)
        {
            
        }
        public DbSet<Customer> Customers { get; set; }

        public DbSet<BankAccount> BankAccounts { get; set; }

        public DbSet<Transaction> Transactions { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // BankAccount
            modelBuilder.Entity<BankAccount>()
                .HasIndex(b => b.WalletNumber)
                .IsUnique();

            modelBuilder.Entity<BankAccount>()
                .HasIndex(b => b.AppUserId)
                .IsUnique();

            modelBuilder.Entity<BankAccount>()
                .Property(b => b.Balance)
                .HasColumnType("decimal(18,2)"); // مهم جدًا مع الفلوس

            modelBuilder.Entity<BankAccount>()
                .HasOne(b => b.AppUser)
                .WithOne(a => a.BankAccount)
                .HasForeignKey<BankAccount>(b => b.AppUserId);

           
            // Customer
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.NationalId)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.AppUserId)
                .IsUnique();   

            modelBuilder.Entity<Customer>()
                .HasOne(c => c.AppUser)
                .WithOne(a => a.Customer)
                .HasForeignKey<Customer>(c => c.AppUserId);   // 👈 وده كمان، عشان الـ 1-to-1 تتسجل صح

            modelBuilder.Entity<Customer>()
                .Ignore(c => c.Age);

            // Transaction
            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Fee)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Transaction>()
                .HasIndex(t => t.Reference)
                .IsUnique();

            modelBuilder.Entity<Transaction>()
     .HasOne(t => t.FromWallet)
     .WithMany(b => b.SentTransactions)     // 👈 اتحطت هنا
                 .HasForeignKey(t => t.FromWalletId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.ToWallet)
                .WithMany(b => b.ReceivedTransactions)  // 👈 اتحطت هنا
                .HasForeignKey(t => t.ToWalletId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
