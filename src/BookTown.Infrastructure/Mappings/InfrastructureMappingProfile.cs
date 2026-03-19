using AutoMapper;
using BookTown.Application.DTOs.User;
using BookTown.Infrastructure.Identity;

namespace BookTown.Infrastructure.Mappings;

/// <summary>
/// AppUser → DTO mappings. AppUser Infrastructure katmanında yaşadığı için
/// bu mapping profili de burada tanımlanır.
/// </summary>
public class InfrastructureMappingProfile : Profile
{
    public InfrastructureMappingProfile()
    {
        CreateMap<AppUser, UserListDto>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName))
            .ForMember(d => d.Roles, o => o.Ignore()); // Roller UserManager üzerinden alınır

        CreateMap<AppUser, UserDetailDto>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName))
            .ForMember(d => d.TotalOrders, o => o.MapFrom(s => s.Orders.Count(o => !o.IsDeleted)))
            .ForMember(d => d.Roles, o => o.Ignore());

        CreateMap<UpdateProfileDto, AppUser>()
            .ForMember(d => d.FirstName, o => o.MapFrom(s => s.FirstName))
            .ForMember(d => d.LastName, o => o.MapFrom(s => s.LastName))
            .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.PhoneNumber))
            .ForMember(d => d.ProfileImageUrl, o => o.MapFrom(s => s.ProfileImageUrl))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth))
            .ForMember(d => d.Address, o => o.MapFrom(s => s.Address))
            .ForMember(d => d.City, o => o.MapFrom(s => s.City))
            .ForMember(d => d.Country, o => o.MapFrom(s => s.Country))
            .ForMember(d => d.PostalCode, o => o.MapFrom(s => s.PostalCode));
    }
}
