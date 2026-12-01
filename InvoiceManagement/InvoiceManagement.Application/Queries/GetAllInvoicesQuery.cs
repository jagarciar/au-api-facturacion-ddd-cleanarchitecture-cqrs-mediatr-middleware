using InvoiceManagement.Application.DTOs;
using MediatR;

namespace InvoiceManagement.Application.Queries
{
    public record GetAllInvoicesQuery
    ():IRequest<List<InvoiceResponse>>;
}
