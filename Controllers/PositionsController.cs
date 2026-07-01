using Microsoft.AspNetCore.Mvc;
using PositionApi.Models;
using PositionsApi.Services;
using PositionApi.Infrastructure;




namespace PositionsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PositionsController : ControllerBase
    {
        private readonly PositionService _service;

        public PositionsController(PositionService service)
        {
            _service = service;
        }
            

        [HttpGet] //get all positions
        public IActionResult GetAll()
        {
            var data = _service.GetAll();
            return Ok(data);
        }
           
            
        [HttpPost]  //add new position
        public IActionResult Add(Position pos)
        {
            if (string.IsNullOrWhiteSpace(pos.Name))
                return BadRequest("Name is required");

            if (pos.Lat < -90 || pos.Lat > 90)
                return BadRequest("Latitude must be between -90 and 90");

            if (pos.Lon < -180 || pos.Lon > 180)
                return BadRequest("Longitude must be between -180 and 180");

            _service.Add(pos);
            return Ok("Added successfully");
            
            //get distance
        }
        [HttpGet("{name}/distance")] 
        public IActionResult GetDistance(string name)
        {
            var result = _service.GetDistances(name);
            return Ok(result);
        }
    }
}