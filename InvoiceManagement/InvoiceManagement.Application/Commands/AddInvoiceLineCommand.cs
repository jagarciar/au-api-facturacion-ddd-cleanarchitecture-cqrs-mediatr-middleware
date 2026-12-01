using InvoiceManagement.Application.DTOs;
using MediatR;

namespace InvoiceManagement.Application.Commands
{
    public record AddInvoiceLineCommand
    (
        Guid InvoiceId,
        string Description,
        int Quantity,
        decimal UnitPrice,
        decimal TaxRate
    ) : IRequest<InvoiceLineResponse>;
}
