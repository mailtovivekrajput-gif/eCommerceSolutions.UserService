using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;

namespace eCommerce.Core.Mappers;
public class ApplicationUsersMappingProfile: Profile
{
    public ApplicationUsersMappingProfile()
    {
        CreateMap<ApplicationUser, AuthenticationResponse>()
           .ForMember(dest => dest.userID, src => src.MapFrom(src => src.UserID))
           .ForMember(dest => dest.userName, src => src.MapFrom(src => src.UserName))
           .ForMember(dest => dest.firstName, src => src.MapFrom(src => src.FirstName))
           .ForMember(dest => dest.lastName, src => src.MapFrom(src => src.LastName))
           .ForMember(dest => dest.email, src => src.MapFrom(src => src.Email))
           .ForMember(dest => dest.gender, src => src.MapFrom(src => src.Gender))
           .ForMember(dest => dest.isSuccess, src => src.Ignore())
           .ForMember(dest => dest.token, src => src.Ignore());
    }
}
