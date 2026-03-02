using AutoMapper;
using Ged.Application.DTOs;
using Ged.Domain.Entities;

namespace Ged.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Document, DocumentDto>()
            .ForMember(d => d.DocumentTypeName, opt => opt.MapFrom(s => s.DocumentType.Name))
            .ForMember(d => d.FolderName, opt => opt.MapFrom(s => s.Folder.Name))
            .ForMember(d => d.UploadedBy, opt => opt.MapFrom(s => s.UploadedBy.Username));

        CreateMap<User, UserDto>()
            .ForMember(d => d.RoleName, opt => opt.MapFrom(s => s.Role.Name));
    }
}
