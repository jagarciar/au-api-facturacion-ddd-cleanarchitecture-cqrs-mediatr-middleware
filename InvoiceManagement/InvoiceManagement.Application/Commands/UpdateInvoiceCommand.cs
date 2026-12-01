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
        Guid CustomerId,
        DateOnly IssueDate,
        DateOnly DueDate,
        List<UpdateInvoiceLineCommand> InvoiceLines
    ) : IRequest<InvoiceResponse>;
}
