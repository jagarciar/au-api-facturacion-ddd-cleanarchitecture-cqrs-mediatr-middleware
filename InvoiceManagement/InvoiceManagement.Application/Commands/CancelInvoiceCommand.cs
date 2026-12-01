using MediatR;

namespace InvoiceManagement.Application.Commands
{
    public record CancelInvoiceCommand
    (
        Guid Id
    ) : IRequest<bool>;
}
