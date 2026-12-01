using AutoMapper;
using InvoiceManagement.Application.Commands;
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
            CreateMap<InvoiceManagement.Domain.Entities.Invoice, DTOs.InvoiceResponse>()
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.Name))
                .ForMember(dest => dest.CustomerTaxIdentificationNumber, opt => opt.MapFrom(src => src.Customer.TaxIdentificationNumber))
                .ForMember(dest => dest.InvoiceLines, opt => opt.MapFrom(src => src.InvoiceLines));
        
            CreateMap<CreateInvoiceCommand, InvoiceManagement.Domain.Entities.Invoice>()
                .ForMember(dest => dest.Customer, opt => opt.MapFrom(src => new InvoiceManagement.Domain.ValueObjects.InvoiceCustomer("Jeyson Garcia","COP")))
                .ForMember(dest => dest.InvoiceLines, opt => opt.MapFrom(src => src.InvoiceLines));
        
            CreateMap<CreateInvoiceLineCommand, InvoiceManagement.Domain.Entities.InvoiceLine>();

            CreateMap<AddInvoiceLineCommand, InvoiceManagement.Domain.Entities.InvoiceLine>();

            CreateMap<UpdateInvoiceCommand, InvoiceManagement.Domain.Entities.Invoice>()
                .ForMember(dest => dest.Customer, opt => opt.MapFrom(src => new InvoiceManagement.Domain.ValueObjects.InvoiceCustomer("Jeyson Garcia","COP")))
                .ForMember(dest => dest.InvoiceLines, opt => opt.MapFrom(src => src.InvoiceLines));
            
            CreateMap<UpdateInvoiceLineCommand, InvoiceManagement.Domain.Entities.InvoiceLine>();
        }
    }
}
