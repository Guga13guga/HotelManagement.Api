using HotelManagement.Api.Domain.Dtos.Hotel;
using HotelManagement.Api.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.Api.UI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HotelController : ControllerBase
{
    private readonly IHotelService _hotelService;

    public HotelController(IHotelService hotelService)
    {
        _hotelService = hotelService;
    }

    [HttpPost]
    public IActionResult AddNewHotel([FromBody] HotelRequest request)
    {
        _hotelService.AddNewHotel(request);
        return Ok(); 
    }

    [HttpPut("{id}")]
    public IActionResult UpdateHotel(int id, [FromBody] HotelRequest request)
    {
        _hotelService.UpdateHotel(id, request);
        return Ok();
    }

    [HttpGet]
    public IActionResult GetAllHotels()
    {
        var hotels = _hotelService.GetAllHotels();
        return Ok(hotels);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteHotel(int id)
    {
        _hotelService.DeleteById(id);
        return Ok();
    }

}
