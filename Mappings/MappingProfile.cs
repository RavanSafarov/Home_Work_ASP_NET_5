using AutoMapper;
using Home_Work_3_ASPNET.DTO;
using Home_Work_3_ASPNET.DTO.Auth_DTOs;
using Home_Work_3_ASPNET.Models;
using Microsoft.AspNetCore.Identity.Data;

namespace Home_Work_3_ASPNET.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        
        CreateMap<Customer, CustomerReadDto>();
        CreateMap<CustomerCreateUpdateDto, Customer>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTimeOffset.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Invoices, opt => opt.Ignore());

        
        CreateMap<Invoice, InvoiceReadDto>()
            .ForMember(dest => dest.Customer, opt => opt.MapFrom(src => src.Customer))
            .ForMember(dest => dest.Rows, opt => opt.MapFrom(src => src.InvoiceRows));
        CreateMap<InvoiceCreateUpdateDto, Invoice>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTimeOffset.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.InvoiceRows, opt => opt.Ignore());

        
        CreateMap<InvoiceRowCreateUpdateDto, InvoiceRow>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Sum, opt => opt.Ignore());
        CreateMap<InvoiceRow, InvoiceRowReadDto>();

       
        CreateMap<RegisterRequest, User>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()) 
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTimeOffset.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Customers, opt => opt.Ignore());

        
        CreateMap<User, AuthReadDto>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.AccessToken, opt => opt.Ignore())
            .ForMember(dest => dest.ExpiredAt, opt => opt.Ignore())
            .ForMember(dest => dest.Roles, opt => opt.Ignore()); 
    }
}

