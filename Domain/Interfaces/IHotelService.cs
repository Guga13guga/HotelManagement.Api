using HotelManagement.Api.Domain.Dtos.Hotel;

namespace HotelManagement.Api.Domain.Interfaces;

public interface IHotelService
{
    void AddNewHotel(HotelRequest request);

    List<HotelResponse> GetAllHotels();

    void UpdateHotel(int id,HotelRequest request);

    void DeleteById(int id);
}
