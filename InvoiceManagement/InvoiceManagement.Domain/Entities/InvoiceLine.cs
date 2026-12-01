using InvoiceManagement.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Domain.Entities
{
    public class InvoiceLine : Base
    {
        public Guid InvoiceId { get; private set; }
        public string Description { get; private set; }
        public decimal Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal TaxRate { get; private set; }

        private InvoiceLine() { } // Private constructor for EF Core

        public InvoiceLine(string description, decimal quantity, decimal unitPrice, decimal taxRate)
        {
            Validate(description, quantity, unitPrice, taxRate);
            Description = description.Trim();
            Quantity = quantity;
            UnitPrice = unitPrice;
            TaxRate = taxRate;
        }

        internal void Update(
            string description,
            decimal quantity,
            decimal unitPrice,
            decimal taxRate)
        {
            Validate(description, quantity, unitPrice, taxRate);
            Description = description.Trim();
            Quantity = quantity;
            UnitPrice = unitPrice;
            TaxRate = taxRate;
        }

        private void Validate(string description, decimal quantity, decimal unitPrice, decimal taxRate)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ExceptionDomain("Description cannot be null or empty.");
            }
            if (quantity <= 0)
            {
                throw new ExceptionDomain("Quantity must be greater than zero.");
            }
            if (unitPrice < 0)
            {
                throw new ExceptionDomain("Unit price cannot be negative.");
            }
            if (taxRate < 0 || taxRate > 100)
            {
                throw new ExceptionDomain("Tax rate must be between 0 and 100.");
            }
        }
    }
}
