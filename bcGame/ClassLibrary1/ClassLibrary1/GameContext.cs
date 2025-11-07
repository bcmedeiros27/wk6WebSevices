using Bc.Models;
using Microsoft.EntityFrameworkCore;

namespace bc.Persistance
{
    public class GameContext : DbContext
    {
        public GameContext()
        {
            
        }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<Title> Titles { get; set;  }
        public DbSet<Platform> Platforms { get; set; }
        public DbSet<GameStock> GameStocks { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Rental> Rentals { get; set;  }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {   
            bool isInclass = true;
            string serverTarget = !isInclass ? "(localdb)\\VerbTables" : "(localdb)\\mssqllocaldb";
            optionsBuilder.UseSqlServer($"Server={serverTarget};Database=GameRentalDB;Trusted_Connection=True;");
            base.OnConfiguring(optionsBuilder);
            Console.WriteLine($"Test has returned {serverTarget}");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Config Primary keys
            modelBuilder.Entity<Rental>().HasKey(r => r.RentalID);
            modelBuilder.Entity<Customer>().HasKey(c => c.CustomerID);
            modelBuilder.Entity<Staff>().HasKey(s => s.StaffID);
            modelBuilder.Entity<Title>().HasKey(t => t.TitleID);
            modelBuilder.Entity<Platform>().HasKey(p => p.PlatformID);
            modelBuilder.Entity<GameStock>().HasKey(gs => gs.GameStockID);
            modelBuilder.Entity<PaymentMethod>().HasKey(pm => pm.PaymentMethodID);
            //Config Auto-Increment
            modelBuilder.Entity<Rental>().Property(r => r.RentalID).ValueGeneratedOnAdd();
            modelBuilder.Entity<Customer>().Property(c => c.CustomerID).ValueGeneratedOnAdd();
            modelBuilder.Entity<Staff>().Property(s => s.StaffID).ValueGeneratedOnAdd();
            modelBuilder.Entity<Title>().Property(t => t.TitleID).ValueGeneratedOnAdd();
            modelBuilder.Entity<Platform>().Property(p => p.PlatformID).ValueGeneratedOnAdd();
            modelBuilder.Entity<GameStock>().Property(gs => gs.GameStockID).ValueGeneratedOnAdd();
            modelBuilder.Entity<PaymentMethod>().Property(pm => pm.PaymentMethodID).ValueGeneratedOnAdd();
            //config RelationShips
            modelBuilder.Entity<Rental>()
                .HasOne(r => r.Customer)
                .WithMany(c => c.Rentals)
                .HasForeignKey(r => r.CustomerID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Rental>()
                .HasOne(r => r.Staff)
                .WithMany(s => s.Rentals)
                .HasForeignKey(r => r.StaffID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Rental>()
                .HasOne(r => r.GameStock)
                .WithMany(gs => gs.Rentals)
                .HasForeignKey(r => r.GameStockID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Rental>()
                .HasOne(r => r.PaymentMethod)
                .WithMany(pm => pm.Rentals)
                .HasForeignKey(r => r.PaymentMethodID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<GameStock>()
                .HasOne(gs => gs.Title)
                .WithMany(t => t.GameStocks)
                .HasForeignKey(gs => gs.TitleID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<GameStock>()
                .HasOne(gs => gs.Platform)
                .WithMany(p => p.GameStocks)
                .HasForeignKey(gs => gs.PlatformID)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<GameStock>()
                .HasIndex(gs => new { gs.TitleID, gs.PlatformID }).IsUnique();

            modelBuilder.Entity<Customer>()
                .Property(c => c.CustomerName)
                .IsRequired()
                .HasMaxLength(100);
            modelBuilder.Entity<Customer>()
                .Property(c => c.PhoneNumber)
                .HasMaxLength(15);
            modelBuilder.Entity<Customer>()
                .Property(c => c.Email)
                .HasMaxLength(100);

            modelBuilder.Entity<Staff>()
                .Property(s => s.StaffName)
                .IsRequired()
                .HasMaxLength(100);

            
            modelBuilder.Entity<Title>()
                .Property(t => t.TitleName)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Title>()
                .HasIndex(t => t.TitleName)
                .IsUnique();

            modelBuilder.Entity<Platform>()
                .Property(p => p.PlatformName)
                .IsRequired()
                .HasMaxLength(100);
            modelBuilder.Entity<Platform>()
                .HasIndex(p => p.PlatformName)
                .IsUnique();
            modelBuilder.Entity<PaymentMethod>()
                .Property(pm => pm.MethodName)
                .IsRequired()
                .HasMaxLength(50);
            modelBuilder.Entity<PaymentMethod>()
                .HasIndex(pm => pm.MethodName)
                .IsUnique();
        }

    }
}
