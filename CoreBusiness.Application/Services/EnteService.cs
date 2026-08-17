using CoreBusiness.Application.Interfaces;
using CoreBusiness.Application.DTOs;
using CoreBusiness.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreBusiness.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Application.Services
{
    public  class EnteService : IEnteService
    {
        private readonly CoreBusinessDbContext _context;
        public EnteService(CoreBusinessDbContext context)
        {
            _context = context;
        }
        public async Task<List<EnteDto>> ObtenerTodosAsync()
        {
            return await _context.SiEntes
                .Select(e => new EnteDto
                {
                    EnFilial = e.EnFilial,
                    EnOficina = e.EnOficina,
                    EnGrupo = e.EnGrupo,
                    EnSubtipo = e.EnSubtipo,
                    EnEnte = e.EnEnte,
                    EnApellidoPaterno = e.EnApellidoPaterno,
                    EnApellidoMaterno = e.EnApellidoMaterno,
                    EnNombreCompleto = e.EnNombreCompleto,
                    EnSexo = e.EnSexo,
                    EnEstadoCivil = e.EnEstadoCivil,
                    EnFechaNacimiento = e.EnFechaNacimiento,
                    EnCedRuc = e.EnCedRuc,
                    EnPasaporte = e.EnPasaporte,
                    EnTelefono = e.EnTelefono,
                    EnCiudad = e.EnCiudad,
                    EnDireccion = e.EnDireccion,
                    EnReferencia = e.EnReferencia,
                    EnCasilla = e.EnCasilla,
                    EnPais = e.EnPais,
                    EnActividad = e.EnActividad,
                    EnMalaReferencia = e.EnMalaReferencia,
                    EnComentario = e.EnComentario,
                    EnNomlar = e.EnNomlar,
                    EnFechaCrea = e.EnFechaCrea,
                    EnFechaMod = e.EnFechaMod,
                    EnUbicacion = e.EnUbicacion,
                    EnCredito = e.EnCredito,
                    EnCupo = e.EnCupo,
                    EnVendedor = e.EnVendedor,
                    EnReplegal = e.EnReplegal,
                    EnEstado = e.EnEstado,
                    EnNamecomer = e.EnNamecomer,
                    EnEmail = e.EnEmail,
                    EnWww = e.EnWww,
                    EnContacto1 = e.EnContacto1,
                    EnTelfcontacto1 = e.EnTelfcontacto1,
                    EnTipoGrupo = e.EnTipoGrupo,
                    EnRazonSocial = e.EnRazonSocial,
                    EnCuentaConta = e.EnCuentaConta,
                    EnUsuario = e.EnUsuario,
                    EnUsuarioMod = e.EnUsuarioMod,
                    EnExterior = e.EnExterior,
                    EnRelacionado = e.EnRelacionado
                })
                .ToListAsync();
        }
        public async Task<List<EnteDto>> BuscarAsync(int IdEnte)
        {
            return await _context.SiEntes
                .Where(e => e.EnEnte == IdEnte)
                .Select(e => new EnteDto
                {
                    EnFilial = e.EnFilial,
                    EnOficina = e.EnOficina,
                    EnGrupo = e.EnGrupo,
                    EnSubtipo = e.EnSubtipo,
                    EnEnte = e.EnEnte,
                    EnApellidoPaterno = e.EnApellidoPaterno,
                    EnApellidoMaterno = e.EnApellidoMaterno,
                    EnNombreCompleto = e.EnNombreCompleto,
                    EnSexo = e.EnSexo,
                    EnEstadoCivil = e.EnEstadoCivil,
                    EnFechaNacimiento = e.EnFechaNacimiento,
                    EnCedRuc = e.EnCedRuc,
                    EnPasaporte = e.EnPasaporte,
                    EnTelefono = e.EnTelefono,
                    EnCiudad = e.EnCiudad,
                    EnDireccion = e.EnDireccion,
                    EnReferencia = e.EnReferencia,
                    EnCasilla = e.EnCasilla,
                    EnPais = e.EnPais,
                    EnActividad = e.EnActividad,
                    EnMalaReferencia = e.EnMalaReferencia,
                    EnComentario = e.EnComentario,
                    EnNomlar = e.EnNomlar,
                    EnFechaCrea = e.EnFechaCrea,
                    EnFechaMod = e.EnFechaMod,
                    EnUbicacion = e.EnUbicacion,
                    EnCredito = e.EnCredito,
                    EnCupo = e.EnCupo,
                    EnVendedor = e.EnVendedor,
                    EnReplegal = e.EnReplegal,
                    EnEstado = e.EnEstado,
                    EnNamecomer = e.EnNamecomer,
                    EnEmail = e.EnEmail,
                    EnWww = e.EnWww,
                    EnContacto1 = e.EnContacto1,
                    EnTelfcontacto1 = e.EnTelfcontacto1,
                    EnTipoGrupo = e.EnTipoGrupo,
                    EnRazonSocial = e.EnRazonSocial,
                    EnCuentaConta = e.EnCuentaConta,
                    EnUsuario = e.EnUsuario,
                    EnUsuarioMod = e.EnUsuarioMod,
                    EnExterior = e.EnExterior,
                    EnRelacionado = e.EnRelacionado
                })
                .ToListAsync();
        }
    }
}
