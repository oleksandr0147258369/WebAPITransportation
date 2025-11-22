using Core.Models.Location;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPITransportation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CountriesController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public IActionResult GetCountries()
    {
        var countries = dbContext.Countries.ToList();
        return Ok(countries);
    }
}