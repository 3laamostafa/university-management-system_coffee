using Applications.DTOs.Plaint;
using AutoMapper;
using Domain.Entities;

namespace Applications.Mappers;

public partial class MappingProfile : Profile
{
    partial void ApplyPlaintMapping()
    {
        CreateMap<Plaint, PlaintResponse>()
            .ForMember(dest => dest.StudentName,
                opt => opt.MapFrom(src => src.Student != null && src.Student.Person != null
                    ? $"{src.Student.Person.FirstName} {src.Student.Person.LastName}"
                    : string.Empty));

        CreateMap<PlaintRequest, Plaint>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForMember(dest => dest.AdminResponse, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
    }
}