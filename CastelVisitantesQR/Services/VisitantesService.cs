using CastelVisitantesQR.Data;
using CastelVisitantesQR.DTOs;
using CastelVisitantesQR.Models;
using Microsoft.EntityFrameworkCore;

namespace CastelVisitantesQR.Services
{
    public class VisitantesService : IVisitasService
    {
        private readonly ApplicationDbContext _context;
        public VisitantesService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Visitantes>> GetAllAsync()
        {
            var visit = await _context.Visitantes.Select(v => new Visitantes
            {
                Id = v.Id,
                Name = v.Name,
                LastName = v.LastName,
                Place = v.Place,
                Email = v.Email,
                Code = v.Code
            }).ToListAsync();
            return visit;
            
        }
        public async Task<string> AddAsync(VisitantesCreateDTO visitantes)
        {
            var code = Guid.NewGuid().ToString();

            var visit = new Models.Visitantes
            {
                Name = visitantes.Name,
                LastName = visitantes.LastName,
                Place = visitantes.Place,
                Email = visitantes.Email,
                Code = code
            };
            _context.Visitantes.Add(visit);
            await _context.SaveChangesAsync();

            return code;
        }
    }
}
