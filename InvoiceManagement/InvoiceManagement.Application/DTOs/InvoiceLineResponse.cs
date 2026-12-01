using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Application.DTOs
{
    public class InvoiceLineResponse
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TaxRate { get; set; }
    }
}
