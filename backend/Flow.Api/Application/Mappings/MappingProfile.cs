using AutoMapper;
using Flow.Api.Application.DTOs;
using Flow.Api.Domain.Entities;
using Flow.Api.Domain.Enums;

namespace Flow.Api.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product mappings
        CreateMap<ProductMaster, ProductDto>()
            .ForMember(dest => dest.VariantOptions, opt => opt.MapFrom(src => src.VariantOptions))
            .ForMember(dest => dest.ProductVariants, opt => opt.MapFrom(src => src.ProductVariants));
        
        CreateMap<VariantOption, VariantOptionDto>()
            .ForMember(dest => dest.Values, opt => opt.MapFrom(src => src.VariantOptionValues));
        
        CreateMap<VariantOptionValue, VariantOptionValueDto>();
        
        CreateMap<ProductVariant, ProductVariantDto>();

        // Bundle mappings
        CreateMap<Bundle, BundleDto>()
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.BundleItems));
        
        CreateMap<BundleItem, BundleItemDto>();
    }
}

