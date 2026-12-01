using InvoiceManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Infraestructure.Persistence
{
    public class InvoiceDbContext : DbContext
    {
        public InvoiceDbContext(DbContextOptions<InvoiceDbContext> options) : base(options)
        {
        }

        public DbSet<Domain.Entities.Invoice> Invoices => Set<Domain.Entities.Invoice>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Domain.Entities.Invoice>(entity =>
            {
                entity.OwnsOne(i => i.Customer, customer =>
                {
                    customer.Property(c => c.Name);
                    customer.Property(c => c.TaxIdentificationNumber);
                });

                entity.HasMany(i => i.InvoiceLines)
                      .WithOne()
                      .HasForeignKey(il => il.InvoiceId);

                entity.Navigation(i => i.InvoiceLines)
      .HasField("_InvoiceLines")
      .UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
            });

            modelBuilder.Entity<InvoiceLine>(invoiceLine =>
            {
                invoiceLine.Property(il => il.Description);
                invoiceLine.Property(il => il.Quantity);
                invoiceLine.Property(il => il.UnitPrice);
                invoiceLine.Property(il => il.TaxRate);
            });
        }
    }
}
