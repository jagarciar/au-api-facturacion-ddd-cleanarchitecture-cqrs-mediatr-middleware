using InvoiceManagement.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Domain.Entities
{
    public class Customer : Base
    {
        public string Name { get; private set; }
        public string TaxIdentificationNumber { get; private set; }
        
        private Customer() { } // Private constructor for EF Core

        public Customer(string name, string taxIdentificationNumber)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ExceptionDomain("Customer name cannot be null or empty.");
            }
            if (string.IsNullOrWhiteSpace(taxIdentificationNumber))
            {
                throw new ExceptionDomain("Tax identification number cannot be null or empty.");
            }
            Name = name.Trim();
            TaxIdentificationNumber = taxIdentificationNumber.Trim();
        }
    }
}
