using AutoMapper;
using HotelManagement.Api.Core.Database;
using HotelManagement.Api.Core.Entitites;
using HotelManagement.Api.Domain.Dtos.Hotel;
using HotelManagement.Api.Domain.Interfaces;

namespace HotelManagement.Api.Domain.Services;

public class HotelService : IHotelService
{
    private readonly HotelDbContext _db;
    private readonly IMapper _map;

    public HotelService(HotelDbContext db, IMapper map)
    {
        _db = db;
        _map = map;
    }

    public void AddNewHotel(HotelRequest request)
    {
        var dbHotel = _map.Map<Hotel>(request);
        _db.Hotels.Add(dbHotel);
        _db.SaveChanges();
    }

    public void DeleteById(int id)
    {
        var hotel = _db.Hotels.FirstOrDefault(x => x.Id == id);
        if (hotel == null)
        {
            throw new Exception("Hotel not found");
        }

        _db.Hotels.Remove(hotel);
        _db.SaveChanges();
    }

    public List<HotelResponse> GetAllHotels()
    {
        var hotels = _db.Hotels.ToList();
        return _map.Map<List<HotelResponse>>(hotels);
    }

    public void UpdateHotel(int id, HotelRequest request)
    {
        var dbHotel = _db.Hotels.FirstOrDefault(x => x.Id == id);
        if(dbHotel == null)
        {
            throw new Exception("Hotel not found");
        }
        
        _map.Map(request, dbHotel);
        _db.SaveChanges();
    }
}
