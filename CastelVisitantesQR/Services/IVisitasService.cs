using CastelVisitantesQR.DTOs;
using CastelVisitantesQR.Models;

namespace CastelVisitantesQR.Services
{
    public interface IVisitasService
    {
        Task<List<Visitantes>> GetAllAsync();
        Task<string> AddAsync(VisitantesCreateDTO visitantes);
    }
}
