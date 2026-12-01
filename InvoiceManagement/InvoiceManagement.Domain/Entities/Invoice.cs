using InvoiceManagement.Domain.Exceptions;
using InvoiceManagement.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Domain.Entities
{
    public class Invoice : Base
    {
        public InvoiceCustomer Customer { get; private set; }
        public DateOnly IssueDate { get; private set; } 
        public DateOnly DueDate { get; private set; }
        public InvoiceStatus Status { get; private set; }
        private List<InvoiceLine> _InvoiceLines { get; } = new List<InvoiceLine>();
        public IReadOnlyCollection<InvoiceLine> InvoiceLines => _InvoiceLines.AsReadOnly();

        private Invoice() { } // Private constructor for EF Core

        public Invoice(InvoiceCustomer customer, DateOnly issueDate, DateOnly dueDate, List<InvoiceLine> invoiceLines)
        {
            _InvoiceLines.AddRange(invoiceLines);
            Validate(customer, issueDate, dueDate, InvoiceStatus.Draft);
            Customer = customer;
            IssueDate = issueDate;
            DueDate = dueDate;
            Status = InvoiceStatus.Draft;
        }

        public void AddInvoiceLine(InvoiceLine invoiceLine)
        {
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
            return subTotal;
        }

        public decimal CalculateTaxAmount()
        {
            decimal taxAmount = 0;
            foreach (var line in _InvoiceLines)
            {
                taxAmount += (line.Quantity * line.UnitPrice) * (line.TaxRate / 100);
            }
            return taxAmount;
        }

        public decimal CalculateTotalAmount()
        {
            return this.CalculateSubTotal() + this.CalculateTaxAmount();
        }

        public void Issued()
        {
            if (this.Status != InvoiceStatus.Draft)
            {
                throw new ExceptionDomain("Only draft invoices can be issued.");
            }
            this.Status = InvoiceStatus.Issued;
        }

        public void RemoveInvoiceLine(InvoiceLine invoiceLine)
        {
            if (this.Status == InvoiceStatus.Paid || this.Status == InvoiceStatus.Cancelled || this.Status == InvoiceStatus.Issued)
            {
                throw new ExceptionDomain("Cannot remove invoice lines from an invoice that is already paid, cancelled, or issued.");
            }
            _InvoiceLines.Remove(invoiceLine);
        }

        public void Update(InvoiceCustomer customer, DateOnly issueDate, DateOnly dueDate, List<InvoiceLine> invoiceLines)
        {
            if(this.Status == InvoiceStatus.Paid || this.Status == InvoiceStatus.Cancelled || this.Status == InvoiceStatus.Issued)
            {
                throw new ExceptionDomain("Cannot update an invoice that is already paid, cancelled, or issued.");
            }
            _InvoiceLines.Clear();
            _InvoiceLines.AddRange(invoiceLines);
            Validate(customer, issueDate, dueDate, this.Status);
            Customer = customer;
            IssueDate = issueDate;
            DueDate = dueDate;
        }

        private void Validate(InvoiceCustomer customer, DateOnly issueDate, DateOnly dueDate, InvoiceStatus status)
        {
            if(customer is null)
            {
                throw new ExceptionDomain("Customer cannot be null.");
            }
            if (dueDate < issueDate)
            {
                throw new ExceptionDomain("Due date cannot be earlier than issue date.");
            }
            if(!Enum.IsDefined(typeof(InvoiceStatus), status))
            {
                throw new ExceptionDomain("Invalid invoice status.");
            }
            if (_InvoiceLines.Count == 0)
            {
                throw new ExceptionDomain("Invoice must have at least one line.");
            }
        }
    }
}
