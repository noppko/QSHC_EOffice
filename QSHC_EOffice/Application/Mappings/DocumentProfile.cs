using AutoMapper;
using QSHC_EOffice.Application.DTOs.Document;
using QSHC_EOffice.Domain.Entities.Document;

namespace QSHC_EOffice.Application.Mappings;

public class DocumentProfile : Profile
{
    public DocumentProfile()
    {
        // Document mappings
        CreateMap<Document, DocumentDto>()
            .ForMember(dest => dest.DocumentTypeName, opt => opt.MapFrom(src => src.DocumentType != null ? src.DocumentType.NameTH : ""))
            .ForMember(dest => dest.PriorityName, opt => opt.MapFrom(src => src.Priority != null ? src.Priority.NameTH : ""))
            .ForMember(dest => dest.ConfidentialityName, opt => opt.MapFrom(src => src.Confidentiality != null ? src.Confidentiality.NameTH : ""))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""))
            .ForMember(dest => dest.AttachmentCount, opt => opt.MapFrom(src => src.Attachments != null ? src.Attachments.Count : 0));
        
        CreateMap<Document, DocumentListDto>()
            .ForMember(dest => dest.DocumentTypeName, opt => opt.MapFrom(src => src.DocumentType != null ? src.DocumentType.NameTH : ""))
            .ForMember(dest => dest.PriorityName, opt => opt.MapFrom(src => src.Priority != null ? src.Priority.NameTH : ""))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""))
            .ForMember(dest => dest.AttachmentCount, opt => opt.MapFrom(src => src.Attachments != null ? src.Attachments.Count : 0));
        
        CreateMap<CreateDocumentDto, Document>();
        CreateMap<UpdateDocumentDto, Document>();

        // DocumentRouting mappings
        CreateMap<DocumentRouting, DocumentRoutingDto>()
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""));
        
        CreateMap<CreateDocumentRoutingDto, DocumentRouting>();

        // DocumentAttachment mappings
        CreateMap<DocumentAttachment, DocumentAttachmentDto>();
        CreateMap<CreateDocumentAttachmentDto, DocumentAttachment>();
    }
}
