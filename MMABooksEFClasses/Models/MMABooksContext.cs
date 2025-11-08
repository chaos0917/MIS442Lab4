using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using Pomelo.EntityFrameworkCore.MySql;

#nullable disable

namespace MMABooksEFClasses.Models
{
    public partial class MMABooksContext : DbContext
    {
        public MMABooksContext()
        {
        }

        public MMABooksContext(DbContextOptions<MMABooksContext> options)
            : base(options)
        {
        }

        public virtual DbSet<customer> customers { get; set; }
        public virtual DbSet<invoice> invoices { get; set; }
        public virtual DbSet<invoicelineitem> invoicelineitems { get; set; }
        public virtual DbSet<product> products { get; set; }
        public virtual DbSet<state> states { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = ConfigDB.GetMySqlConnectionString();
                var serverVersion = ServerVersion.AutoDetect(connectionString);
                optionsBuilder.UseMySql(connectionString, serverVersion);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasCharSet("utf8mb4")
                .UseCollation("utf8mb4_0900_ai_ci");

            modelBuilder.Entity<customer>(entity =>
            {
                entity.Property(e => e.State).IsFixedLength(true);

                entity.Property(e => e.ZipCode).IsFixedLength(true);

                entity.HasOne(d => d.StateNavigation)
                    .WithMany(p => p.customers)
                    .HasForeignKey(d => d.State)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Customers_States");
            });

            modelBuilder.Entity<invoice>(entity =>
            {
                entity.Property(e => e.InvoiceTotal).HasPrecision(10, 4);

                entity.Property(e => e.ProductTotal).HasPrecision(10, 4);

                entity.Property(e => e.SalesTax).HasPrecision(10, 4);

                entity.Property(e => e.Shipping).HasPrecision(10, 4);

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.invoices)
                    .HasForeignKey(d => d.CustomerID)
                    .HasConstraintName("FK_Invoices_Customers");
            });

            modelBuilder.Entity<invoicelineitem>(entity =>
            {
                entity.HasKey(e => new { e.InvoiceID, e.ProductCode })
                    .HasName("PRIMARY")
                    .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

                entity.Property(e => e.ProductCode).IsFixedLength(true);

                entity.Property(e => e.ItemTotal).HasPrecision(10, 4);

                entity.Property(e => e.UnitPrice).HasPrecision(10, 4);

                entity.HasOne(d => d.Invoice)
                    .WithMany(p => p.invoicelineitems)
                    .HasForeignKey(d => d.InvoiceID)
                    .HasConstraintName("FK_InvoiceLineItems_Invoices");

                entity.HasOne(d => d.ProductCodeNavigation)
                    .WithMany(p => p.invoicelineitems)
                    .HasForeignKey(d => d.ProductCode)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_InvoiceLineItems_Products");
            });

            modelBuilder.Entity<product>(entity =>
            {
                entity.HasKey(e => e.ProductCode)
                    .HasName("PRIMARY");

                entity.Property(e => e.ProductCode).IsFixedLength(true);

                entity.Property(e => e.UnitPrice).HasPrecision(10, 4);
            });

            modelBuilder.Entity<state>(entity =>
            {
                entity.HasKey(e => e.StateCode)
                    .HasName("PRIMARY");

                entity.Property(e => e.StateCode).IsFixedLength(true);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
