using MediatR;

namespace InvoiceManagement.Application.Commands
{
    public record PayInvoiceCommand
    (
        Guid Id
    ) : IRequest<bool>;
}
