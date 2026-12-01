using InvoiceManagement.Application.DTOs;
using MediatR;

namespace InvoiceManagement.Application.Queries
{
    public record GetInvoicesByStatusQuery
    (
        string Status
    ) : IRequest<List<InvoiceResponse>>;    
}
