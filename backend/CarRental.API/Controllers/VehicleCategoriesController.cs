using CarRental.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.API.Controllers;

[ApiController]
[Route("api/vehicle-categories")]
public sealed class VehicleCategoriesController : ControllerBase
{
    [HttpGet]
    public VehicleCategory[] List() => Enum.GetValues<VehicleCategory>();
}
