using InvoiceManagement.Domain.Enums;
using InvoiceManagement.Domain.Exceptions;
using InvoiceManagement.Domain.ValueObjects;

namespace InvoiceManagement.Domain.Entities
{
    public class Invoice : Base
    {
        public InvoiceCustomer Customer { get; private set; }
        public Guid CustomerId { get; private set; }
        public DateOnly IssueDate { get; private set; } 
        public DateOnly DueDate { get; private set; }
        public InvoiceStatus Status { get; private set; }
        private List<InvoiceLine> _InvoiceLines { get; } = new List<InvoiceLine>();
        public IReadOnlyCollection<InvoiceLine> InvoiceLines => _InvoiceLines.AsReadOnly();

        private Invoice() { } // Private constructor for EF Core

        public Invoice(InvoiceCustomer customer, Guid customerId, DateOnly issueDate, DateOnly dueDate, List<InvoiceLine> invoiceLines)
        {
            Validate(customer, customerId, issueDate, dueDate, InvoiceStatus.Draft, invoiceLines);
            Customer = customer;
            IssueDate = issueDate;
            DueDate = dueDate;
            CustomerId = customerId;
            _InvoiceLines.AddRange(invoiceLines);
            Status = InvoiceStatus.Draft;
        }

        public void AddInvoiceLine(InvoiceLine invoiceLine)
        {
            if(invoiceLine is null)
            {
                throw new ExceptionDomain("Invoice line cannot be null.");
            }
            if (this.Status == InvoiceStatus.Paid || this.Status == InvoiceStatus.Cancelled || this.Status == InvoiceStatus.Issued)
            {
                throw new ExceptionDomain("Cannot add invoice lines to an invoice that is already paid, cancelled, or issued.");
            }
            _InvoiceLines.Add(invoiceLine);
        }

        public void Cancel()
        {
            if (this.Status == InvoiceStatus.Paid || this.Status == InvoiceStatus.Cancelled)
            {
                throw new ExceptionDomain("Cannot cancel an invoice that is already paid or cancelled.");
            }
            this.Status = InvoiceStatus.Cancelled;
        }

        public decimal CalculateSubTotal()
        {
            decimal subTotal = 0;
            foreach (var line in _InvoiceLines)
            {
                subTotal += line.Quantity * line.UnitPrice;
            }
            return Math.Round(subTotal, 2, MidpointRounding.AwayFromZero); ;
        }

        public decimal CalculateTaxAmount()
        {
            decimal taxAmount = 0;
            foreach (var line in _InvoiceLines)
            {
                taxAmount += (line.Quantity * line.UnitPrice) * (line.TaxRate / 100);
            }
            return Math.Round(taxAmount, 2, MidpointRounding.AwayFromZero); ;
        }

        public decimal CalculateTotalAmount()
        {
            decimal total = this.CalculateSubTotal() + this.CalculateTaxAmount();
            return Math.Round(total, 2, MidpointRounding.AwayFromZero);
        }

        public void Issue()
        {
            if (this.Status != InvoiceStatus.Draft)
            {
                throw new ExceptionDomain("Only draft invoices can be issued.");
            }
            if(_InvoiceLines.Count == 0)
            {
                throw new ExceptionDomain("Cannot issue an invoice without any invoice lines.");
            }
            this.Status = InvoiceStatus.Issued;
        }

        public void Pay()
        {
            if (this.Status != InvoiceStatus.Issued)
            {
                throw new ExceptionDomain("Only issued invoices can be paid.");
            }
            this.Status = InvoiceStatus.Paid;
        }

        public void RemoveInvoiceLine(InvoiceLine invoiceLine)
        {
            if(invoiceLine is null)
            {
                throw new ExceptionDomain("Invoice line cannot be null.");
            }
            if (this.Status == InvoiceStatus.Paid || this.Status == InvoiceStatus.Cancelled || this.Status == InvoiceStatus.Issued)
            {
                throw new ExceptionDomain("Cannot remove invoice lines from an invoice that is already paid, cancelled, or issued.");
            }
            _InvoiceLines.Remove(invoiceLine);
        }

        public void Update(InvoiceCustomer customer, Guid customerId, DateOnly issueDate, DateOnly dueDate, List<InvoiceLine> invoiceLines)
        {
            if(this.Status == InvoiceStatus.Paid || this.Status == InvoiceStatus.Cancelled || this.Status == InvoiceStatus.Issued)
            {
                throw new ExceptionDomain("Cannot update an invoice that is already paid, cancelled, or issued.");
            } 
            Validate(customer, customerId, issueDate, dueDate, this.Status, invoiceLines);
            _InvoiceLines.Clear();
            _InvoiceLines.AddRange(invoiceLines);
            CustomerId = customerId;
            Customer = customer;
            IssueDate = issueDate;
            DueDate = dueDate;
        }

        public void UpdateInvoiceLine(
                Guid invoiceLineId,
                string description,
                decimal quantity,
                decimal unitPrice,
                decimal taxRate)
        {
            if(this.Status == InvoiceStatus.Paid || this.Status == InvoiceStatus.Cancelled || this.Status == InvoiceStatus.Issued)
            {
                throw new ExceptionDomain("Cannot update invoice lines of an invoice that is already paid, cancelled, or issued.");
            }
            var invoiceLine = _InvoiceLines.FirstOrDefault(il => il.Id == invoiceLineId);
            if(invoiceLine is null)
            {
                throw new ExceptionDomain("Invoice line not found.");
            }
            invoiceLine.Update(description, quantity, unitPrice, taxRate);
        }

        private void Validate(InvoiceCustomer customer, Guid customerId, DateOnly issueDate, DateOnly dueDate, InvoiceStatus status, List<InvoiceLine> invoiceLines)
        {
            if(customer is null)
            {
                throw new ExceptionDomain("Customer cannot be null.");
            }
            if(customerId == Guid.Empty)
            {
                throw new ExceptionDomain("Customer ID cannot be empty.");
            }
            if (dueDate < issueDate)
            {
                throw new ExceptionDomain("Due date cannot be earlier than issue date.");
            }
            if(!Enum.IsDefined(typeof(InvoiceStatus), status))
            {
                throw new ExceptionDomain("Invalid invoice status.");
            }
            if (invoiceLines is null)
            {
                throw new ExceptionDomain("Invoice lines cannot be null.");
            }
            if (status != InvoiceStatus.Draft)
            {
                if (invoiceLines.Count == 0)
                {
                    throw new ExceptionDomain("Invoice must have at least one line.");
                }
            }
            
        }
    }
}
