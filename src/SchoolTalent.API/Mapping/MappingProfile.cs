using AutoMapper;
using SchoolTalent.API.DTOs;
using SchoolTalent.Domain.Entities;

namespace SchoolTalent.API.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Student, StudentResponse>();
        CreateMap<StudentCreateRequest, Student>();
        CreateMap<StudentUpdateRequest, Student>();

        CreateMap<Talent, TalentResponse>();
        CreateMap<TalentCreateRequest, Talent>();
        CreateMap<TalentUpdateRequest, Talent>();

        CreateMap<Achievement, AchievementResponse>();
        CreateMap<AchievementCreateRequest, Achievement>();
        CreateMap<AchievementUpdateRequest, Achievement>();

        CreateMap<PortfolioItem, PortfolioResponse>();
        CreateMap<PortfolioCreateRequest, PortfolioItem>();
        CreateMap<PortfolioUpdateRequest, PortfolioItem>();
    }
}

