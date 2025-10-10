using AutoMapper;
using GameTracker.Common.DTOs;
using GameTrackerWeb.Models;

namespace GameTrackerWeb.Mapping
{

    public class MvcMappingProfile : Profile
    {
        public MvcMappingProfile()
        {
            // DTO -> VIEWMODEL  
            
            CreateMap<GameDto, GameViewModel>()
                .ForMember(dest => dest.GameTypeName, opt => opt.MapFrom(src => src.GameTypeName))
                .ForMember(dest => dest.GenreNames, opt => opt.MapFrom(src => src.Genres.Select(g => g.Name).ToList()))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src => src.ReviewCount));

            CreateMap<GameDto, GameDeleteViewModel>()
                .ForMember(dest => dest.GameTypeName, opt => opt.MapFrom(src => src.GameTypeName))
                .ForMember(dest => dest.GenreNames, opt => opt.MapFrom(src => src.Genres.Select(g => g.Name).ToList()))
                .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src => src.ReviewCount));

            CreateMap<GameDto, GameEditViewModel>()
                .ForMember(dest => dest.SelectedGenreIds, opt => opt.MapFrom(src => src.Genres.Select(g => g.Id).ToList()));

            CreateMap<GameDto, GameDetailsViewModel>()
                .ForMember(dest => dest.GameTypeName, opt => opt.MapFrom(src => src.GameTypeName))
                .ForMember(dest => dest.GenreNames, opt => opt.MapFrom(src => src.Genres.Select(g => g.Name).ToList()))
                .ForMember(dest => dest.Reviews, opt => opt.Ignore())
                .ForMember(dest => dest.CanReview, opt => opt.Ignore())
                .ForMember(dest => dest.HasUserReview, opt => opt.Ignore())
                .ForMember(dest => dest.UserRating, opt => opt.Ignore())
                .ForMember(dest => dest.UserReviewText, opt => opt.Ignore())
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src => src.ReviewCount));

            CreateMap<GameTypeDto, GameTypeViewModel>()
                .ForMember(dest => dest.Games, opt => opt.MapFrom(src => src.Games));
            
            CreateMap<GenreDto, GenreViewModel>();
            CreateMap<GenreDto, GenreDisplayViewModel>();
            CreateMap<GenreDto, GenreDeleteViewModel>()
                .ForMember(dest => dest.CanDelete, opt => opt.MapFrom(src => src.GameCount == 0));
                    CreateMap<GenreDto, GenreEditViewModel>();


            CreateMap<SimpleGameDto, SimpleGameViewModel>();

            CreateMap<UserReviewDto, ReviewListViewModel>();
            CreateMap<UserReviewDto, AdminReviewViewModel>();
            CreateMap<UserReviewDto, ReviewDisplayViewModel>();

            CreateMap<UserReviewDto, SimpleReviewViewModel>()
                .ForMember(dest => dest.ReviewText, opt => opt.MapFrom(src => src.Review));

            // VIEWMODEL -> DTO MAPPINGS
            
            CreateMap<GameCreateViewModel, GameCreateDto>()
                .ForMember(dest => dest.GenreIds, opt => opt.MapFrom(src => src.SelectedGenreIds));

            CreateMap<GameEditViewModel, GameUpdateDto>()
                .ForMember(dest => dest.GenreIds, opt => opt.MapFrom(src => src.SelectedGenreIds));

            CreateMap<GameTypeCreateViewModel, GameTypeCreateDto>();
            CreateMap<GameTypeEditViewModel, GameTypeUpdateDto>();

            CreateMap<GenreCreateViewModel, GenreCreateDto>();
            CreateMap<GenreEditViewModel, GenreUpdateDto>();

            CreateMap<AddReviewViewModel, AddReviewDto>();
            CreateMap<EditReviewViewModel, UpdateReviewDto>();

            
            CreateMap<GameDto, SimpleGameViewModel>();

            CreateMap<GameDto, SimpleGameDisplayViewModel>()
                .ForMember(dest => dest.GameTypeName, opt => opt.MapFrom(src => src.GameTypeName))
                .ForMember(dest => dest.GenreNames, opt => opt.MapFrom(src => 
                    src.Genres != null && src.Genres.Any() 
                        ? string.Join(", ", src.Genres.Select(g => g.Name))
                        : "Nema žanrova"))
                .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src => src.ReviewCount))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => 0)); 

            // Mapiranje za Home Index
            CreateMap<GameDto, GameDisplayViewModel>()
                .ForMember(dest => dest.GameTypeName, opt => opt.MapFrom(src => src.GameTypeName))
                .ForMember(dest => dest.GenreNames, opt => opt.MapFrom(src => src.Genres.Select(g => g.Name).ToList()))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src => src.ReviewCount));
        }
    }
}