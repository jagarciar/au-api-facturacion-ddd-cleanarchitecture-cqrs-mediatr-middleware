using InvoiceManagement.Application.DTOs;
using InvoiceManagement.Domain.Enums;
using MediatR;

namespace InvoiceManagement.Application.Queries
{
    public record GetInvoicesByStatusQuery
    (
        InvoiceStatus Status
    ) : IRequest<List<InvoiceResponse>>;    
}
