using AutoMapper;
using InvoiceManagement.Application.Commands;
using InvoiceManagement.Application.DTOs;
using InvoiceManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Application.Mappings
{
    public class InvoiceProfile : Profile
    {
        public InvoiceProfile()
        {
            CreateMap<InvoiceManagement.Domain.Entities.InvoiceLine, DTOs.InvoiceLineResponse>();
            CreateMap<Invoice, InvoiceResponse>()
                     .ForMember(
                         dest => dest.CustomerName,
                         opt => opt.MapFrom(src => src.Customer.Name))

                     .ForMember(
                         dest => dest.CustomerTaxIdentificationNumber,
                         opt => opt.MapFrom(src => src.Customer.TaxIdentificationNumber))

                     .ForMember(
                         dest => dest.TotalAmount,
                         opt => opt.MapFrom(src => src.CalculateSubTotal()))

                     .ForMember(
                         dest => dest.TotalTax,
                         opt => opt.MapFrom(src => src.CalculateTaxAmount()))

                     .ForMember(
                         dest => dest.TotalAmountWithTax,
                         opt => opt.MapFrom(src => src.CalculateTotalAmount()))

                     .ForMember(
                         dest => dest.InvoiceLines,
                         opt => opt.MapFrom(src => src.InvoiceLines));

            CreateMap<CreateInvoiceLineCommand, InvoiceManagement.Domain.Entities.InvoiceLine>();

            CreateMap<AddInvoiceLineCommand, InvoiceManagement.Domain.Entities.InvoiceLine>();

            CreateMap<UpdateInvoiceLineCommand, InvoiceManagement.Domain.Entities.InvoiceLine>();
        }
    }
}
