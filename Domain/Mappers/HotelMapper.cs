using AutoMapper;
using HotelManagement.Api.Core.Entitites;
using HotelManagement.Api.Domain.Dtos.Hotel;

namespace HotelManagement.Api.Domain.Mappers;

public class HotelMapper:Profile
{
    public HotelMapper()
    {
        CreateMap<HotelRequest, Hotel>();
        CreateMap<Hotel, HotelResponse>();
    }
}
