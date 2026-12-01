using MediatR;

namespace InvoiceManagement.Application.Commands
{
    public record IssueInvoiceCommand
    (
        Guid Id
    ) : IRequest<bool>;
}
