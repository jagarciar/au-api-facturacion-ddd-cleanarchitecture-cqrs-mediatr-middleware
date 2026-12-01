using InvoiceManagement.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Application.Queries
{
    public record GetInvoicesByCustomerQuery
    (
        Guid CustomerId
    ) : IRequest<List<InvoiceResponse>>;    
}
