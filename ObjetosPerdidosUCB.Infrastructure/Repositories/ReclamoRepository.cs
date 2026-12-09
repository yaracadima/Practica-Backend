using Microsoft.EntityFrameworkCore;
using ObjetosPerdidosUCB.Core.Entities;
using ObjetosPerdidosUCB.Core.Interfaces;
using ObjetosPerdidosUCB.Infrastructure.Data;
using static System.Net.Mime.MediaTypeNames;

namespace ObjetosPerdidosUCB.Infrastructure.Repositories
{
    public class ReclamoRepository : BaseRepository<Reclamo>, IReclamoRepository
    {
        private readonly ObjetosPerdidosContext _context;

        public ReclamoRepository(ObjetosPerdidosContext context): base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Reclamo>> GetAllReclamosAsync()
        {
            return await _context.Reclamos
                .AsNoTracking()
                .Include(r => r.IdObjetoNavigation)
                .Include(r => r.IdUsuarioNavigation)
                .OrderByDescending(r => r.FechaEmitida)
                .ToListAsync();
        }

       

        public async Task<bool> ExistsPendienteAsync(uint idObjeto, uint idUsuario)
        {
            return await _context.Reclamos.AnyAsync(r =>
                r.IdObjeto == idObjeto &&
                r.IdUsuario == idUsuario &&
                r.Estado == "pendiente");
        }

        public async Task<IEnumerable<Reclamo>> GetReclamosPendientesAsync(uint idObjeto)
        {
            return await _context.Reclamos.Where(x => x.IdObjeto == idObjeto && x.Estado == "pendiente").ToListAsync();
        }

        public async Task<IEnumerable<Reclamo>> GetReclamosByUsuarioAsync(uint idUsuario)
        {
            return await _context.Reclamos.Where(x => x.IdUsuario == idUsuario).ToListAsync();
        }
    }
}
