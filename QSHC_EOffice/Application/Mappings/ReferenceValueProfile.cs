using AutoMapper;
using QSHC_EOffice.Application.DTOs;
using QSHC_EOffice.Domain.Entities;

namespace QSHC_EOffice.Application.Mappings;

/// <summary>
/// AutoMapper Profile สำหรับ ReferenceValue
/// </summary>
public class ReferenceValueProfile : Profile
{
    public ReferenceValueProfile()
    {
        // Entity -> DTO
        CreateMap<ReferenceValue, ReferenceValueDto>()
            .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.Parent != null ? src.Parent.NameTH : null));

        // Entity -> Select DTO
        CreateMap<ReferenceValue, ReferenceValueSelectDto>();

        // Create DTO -> Entity
        CreateMap<CreateReferenceValueDto, ReferenceValue>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.Parent, opt => opt.Ignore())
            .ForMember(dest => dest.Children, opt => opt.Ignore());

        // Update DTO -> Entity
        CreateMap<UpdateReferenceValueDto, ReferenceValue>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Parent, opt => opt.Ignore())
            .ForMember(dest => dest.Children, opt => opt.Ignore());
    }
}
