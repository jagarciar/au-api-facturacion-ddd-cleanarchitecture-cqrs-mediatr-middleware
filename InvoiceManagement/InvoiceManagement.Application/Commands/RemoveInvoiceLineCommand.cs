using MediatR;

namespace InvoiceManagement.Application.Commands
{
    public record RemoveInvoiceLineCommand
    (
        Guid InvoiceId,
        Guid Id
    ) : IRequest<bool>;
}
