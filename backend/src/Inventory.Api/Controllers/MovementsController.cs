using Inventory.Application.DTOs.Movement;
using Inventory.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers
{
    [ApiController]
    [Route("api/movements")]
    public class MovementsController : ControllerBase
    {
        private readonly IMovementService _service;

        public MovementsController(IMovementService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Create(CreateMovementDto dto)
        {
            _service.Create(dto);
            return Ok();
        }

        [HttpGet("product/{productId:guid}")]
        public IActionResult GetByProduct(Guid productId)
        {
            return Ok(_service.GetByProduct(productId));
        }
    }
}