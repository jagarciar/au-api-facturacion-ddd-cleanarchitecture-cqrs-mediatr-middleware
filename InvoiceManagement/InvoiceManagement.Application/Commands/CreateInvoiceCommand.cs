using InvoiceManagement.Application.DTOs;
using MediatR;

namespace InvoiceManagement.Application.Commands
{
    public record CreateInvoiceCommand
    (
        string CustomerName,
        string CustomerTaxIdentificationNumber,
        DateOnly IssueDate,
        DateOnly DueDate,
        List<CreateInvoiceLineCommand> InvoiceLines
    ) : IRequest<InvoiceResponse>;
}
