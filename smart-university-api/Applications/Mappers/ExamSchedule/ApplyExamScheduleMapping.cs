using Applications.DTOs.ExamSchedule;
using AutoMapper;
using Domain.Entities;

namespace Applications.Mappers;

public partial class MappingProfile : Profile
{
    partial void ApplyExamScheduleMapping()
    {
        CreateMap<ExamSchedule, ExamScheduleResponse>()
            .ForMember(dest => dest.CourseName,
                opt => opt.MapFrom(src => src.Course != null ? src.Course.Title : string.Empty))
            .ForMember(dest => dest.SemesterTermCode,
                opt => opt.MapFrom(src => src.Semester != null ? src.Semester.TermCode : string.Empty));

        CreateMap<ExamScheduleRequest, ExamSchedule>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}