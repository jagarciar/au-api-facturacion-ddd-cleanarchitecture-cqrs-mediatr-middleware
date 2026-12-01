using MediatR;

namespace InvoiceManagement.Application.Commands
{
    public record DeleteInvoiceCommand
    (
        Guid Id
    ): IRequest<bool>;
}
