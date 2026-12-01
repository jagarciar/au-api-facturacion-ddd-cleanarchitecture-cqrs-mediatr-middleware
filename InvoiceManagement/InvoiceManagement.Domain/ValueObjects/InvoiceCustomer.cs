using InvoiceManagement.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Domain.ValueObjects
{
    public record InvoiceCustomer
    {
        public string Name { get; }

        public string TaxIdentificationNumber { get; }

        public InvoiceCustomer(string name, string taxIdentificationNumber)
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                throw new ExceptionDomain("Customer name cannot be null or empty.");
            }
            if(string.IsNullOrWhiteSpace(taxIdentificationNumber))
            {
                throw new ExceptionDomain("Customer tax identification number cannot be null or empty.");
            }
            Name = name.Trim();
            TaxIdentificationNumber = taxIdentificationNumber.Trim();
        }
    }
}
