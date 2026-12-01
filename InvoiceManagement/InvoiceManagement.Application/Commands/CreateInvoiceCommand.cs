using InvoiceManagement.Application.DTOs;
using MediatR;

namespace InvoiceManagement.Application.Commands
{
    public record CreateInvoiceCommand
    (
        Guid CustomerId,
        DateOnly IssueDate,
        DateOnly DueDate,
        List<CreateInvoiceLineCommand> InvoiceLines
    ) : IRequest<InvoiceResponse>;
}
