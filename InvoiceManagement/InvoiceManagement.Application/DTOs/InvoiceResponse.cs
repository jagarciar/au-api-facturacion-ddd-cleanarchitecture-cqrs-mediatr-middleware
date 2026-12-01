using InvoiceManagement.Domain.Enums;

namespace InvoiceManagement.Application.DTOs
{
    public class InvoiceResponse
    {
        public Guid Id { get; set; }
        public string CustomerName { get; set; }
        public string CustomerTaxIdentificationNumber { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalAmountWithTax { get; set; }
        public InvoiceStatus Status { get; set; }
        public List<InvoiceLineResponse> InvoiceLines { get; set; } = new List<InvoiceLineResponse>();
    }
}
