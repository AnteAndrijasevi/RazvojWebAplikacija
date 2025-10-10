using AutoMapper;
using GameTracker.DataAccess.Models;
using GameTracker.Common.DTOs;

namespace GameTracker.Business.Mapping
{

    public class BusinessMappingProfile : Profile
    {
        public BusinessMappingProfile()
        {
            // ENTITY -> DTO 
            
        CreateMap<Game, GameDto>()
    .ForMember(dest => dest.GameTypeName, opt => opt.MapFrom(src => src.GameType.Name))
    .ForMember(dest => dest.Genres, opt => opt.MapFrom(src => src.Genres))
    .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src => src.UserGameReviews.Count(r => r.IsApproved == true)));

            CreateMap<GameType, GameTypeDto>()
                .ForMember(dest => dest.GameCount, opt => opt.MapFrom(src => src.Games.Count))
                .ForMember(dest => dest.Games, opt => opt.MapFrom(src => src.Games));

            CreateMap<Genre, GenreDto>()
                .ForMember(dest => dest.GameCount, opt => opt.MapFrom(src => src.Games.Count)) 
                .ForMember(dest => dest.Games, opt => opt.MapFrom(src => src.Games)); 

            CreateMap<User, UserDto>();

            CreateMap<UserGameReview, UserReviewDto>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.Username))
                .ForMember(dest => dest.GameName, opt => opt.MapFrom(src => src.Game.Name));

            CreateMap<Game, SimpleGameDto>();

            // DTO -> ENTITY MAPPINGS
            
            CreateMap<GameCreateDto, Game>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.GameType, opt => opt.Ignore())
                .ForMember(dest => dest.Genres, opt => opt.Ignore()) 
                .ForMember(dest => dest.UserGameReviews, opt => opt.Ignore());

            CreateMap<GameUpdateDto, Game>()
                .ForMember(dest => dest.GameType, opt => opt.Ignore())
                .ForMember(dest => dest.Genres, opt => opt.Ignore()) 
                .ForMember(dest => dest.UserGameReviews, opt => opt.Ignore());

            CreateMap<GameTypeCreateDto, GameType>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Games, opt => opt.Ignore());

            CreateMap<GameTypeUpdateDto, GameType>()
                .ForMember(dest => dest.Games, opt => opt.Ignore());

            CreateMap<GenreCreateDto, Genre>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Games, opt => opt.Ignore()); 

            CreateMap<GenreUpdateDto, Genre>()
                .ForMember(dest => dest.Games, opt => opt.Ignore()); 

            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.UserGameReviews, opt => opt.Ignore());

            CreateMap<AddReviewDto, UserGameReview>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Game, opt => opt.Ignore())
                .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<UpdateReviewDto, UserGameReview>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Game, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());
        }
    }
}