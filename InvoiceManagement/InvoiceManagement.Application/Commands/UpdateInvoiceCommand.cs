using InvoiceManagement.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Application.Commands
{
    public record UpdateInvoiceCommand
    (
        Guid Id,
        string CustomerName,
        string CustomerTaxIdentificationNumber,
        DateOnly IssueDate,
        DateOnly DueDate,
        List<UpdateInvoiceLineCommand> InvoiceLines
    ) : IRequest<InvoiceResponse>;
}
