using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Application.DTOs
{
    public class CustomerResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string TaxIdentificationNumber { get; set; }

    }
}
