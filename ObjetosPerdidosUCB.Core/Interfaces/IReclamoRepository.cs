using ObjetosPerdidosUCB.Core.Entities;

namespace ObjetosPerdidosUCB.Core.Interfaces
{
    public interface IReclamoRepository: IBaseRepository<Reclamo>
    {
        Task<IEnumerable<Reclamo>> GetAllReclamosAsync();

        Task<bool> ExistsPendienteAsync(uint idObjeto, uint idUsuario);

        Task<IEnumerable<Reclamo>> GetReclamosPendientesAsync(uint idObjeto);
        Task<IEnumerable<Reclamo>> GetReclamosByUsuarioAsync(uint idUsuario);
    }
}


