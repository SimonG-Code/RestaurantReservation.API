using AutoMapper;
using RestaurantReservation.API.DTOs.Request;
using RestaurantReservation.API.DTOs.Response;
using RestaurantReservation.Domain.Entities;

namespace RestaurantReservation.API.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<RestaurantRequestDTO, Restaurant>();

        CreateMap<Restaurant, RestaurantResponseDTO>();
    }
}