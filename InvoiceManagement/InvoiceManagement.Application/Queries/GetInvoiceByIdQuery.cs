using InvoiceManagement.Application.DTOs;
using MediatR;


namespace InvoiceManagement.Application.Queries
{
    public record GetInvoiceByIdQuery
    (
        Guid Id
    ) : IRequest<InvoiceResponse>;
}
