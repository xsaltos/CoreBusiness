using CoreBusiness.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreBusiness.Application.Interfaces
{
    public interface IEnteService
    {
        Task<List<EnteDto>> ObtenerTodosAsync();
        Task<List<EnteDto>> BuscarAsync(int IdEnte);
    }
}
