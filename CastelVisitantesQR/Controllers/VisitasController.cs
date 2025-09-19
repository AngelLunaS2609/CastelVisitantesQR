using CastelVisitantesQR.DTOs;
using CastelVisitantesQR.Models;
using CastelVisitantesQR.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CastelVisitantesQR.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class VisitasController : ControllerBase
    {
        private readonly IVisitasService _visitasService;
        public VisitasController(IVisitasService visitasService)
        {
            _visitasService = visitasService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var visit = await _visitasService.GetAllAsync();
            return Ok(visit);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VisitantesCreateDTO visitantes)
        {
            try
            {
                var code = await _visitasService.AddAsync(visitantes);
                return Ok(new { message = "Visita creada exitosamente", code = code });
            }
            catch (Exception e)
            {
                return BadRequest(new { message = $"Hubo un error al crear la visita: {e.Message}" });
            }
        }
    }
}
