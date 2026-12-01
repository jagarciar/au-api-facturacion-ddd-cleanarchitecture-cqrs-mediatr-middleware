using MediatR;

namespace InvoiceManagement.Application.Commands
{
    public record RemoveInvoiceLineCommand
    (
        Guid Id
    ) : IRequest<bool>;
}
