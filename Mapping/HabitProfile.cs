using AutoMapper;
using HabitTracker.Api.DTOs;
using HabitTracker.Api.Models;

namespace HabitTracker.Api.Mapping;

public class HabitProfile : Profile
{
    public HabitProfile()
    {
        // Habit -> HabitDto (saída da API)
           CreateMap<Habit, HabitDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null));
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<HabitLog, HabitLogDto>();
        // CreateHabitDto -> Habit (entrada, criação)
        CreateMap<CreateHabitDto, Habit>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore());

        // UpdateHabitDto -> Habit (entrada, atualização)
        CreateMap<UpdateHabitDto, Habit>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
            
     
    }
}