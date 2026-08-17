using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreBusiness.Application.DTOs
{
    public class EnteDto
    {
        public byte EnFilial { get; set; }
        public short EnOficina { get; set; }
        public byte EnGrupo { get; set; }
        public string EnSubtipo { get; set; } = null!;
        public int EnEnte { get; set; }
        public string EnApellidoPaterno { get; set; } = null!;
        public string? EnApellidoMaterno { get; set; }
        public string? EnNombreCompleto { get; set; }
        public string? EnSexo { get; set; }
        public string? EnEstadoCivil { get; set; }
        public DateTime? EnFechaNacimiento { get; set; }
        public string? EnCedRuc { get; set; }
        public string? EnPasaporte { get; set; }
        public string? EnTelefono { get; set; }
        public short? EnCiudad { get; set; }
        public string? EnDireccion { get; set; }
        public string? EnReferencia { get; set; }
        public string? EnCasilla { get; set; }
        public short? EnPais { get; set; }
        public string? EnActividad { get; set; }
        public string? EnMalaReferencia { get; set; }
        public string? EnComentario { get; set; }
        public string? EnNomlar { get; set; }
        public DateTime? EnFechaCrea { get; set; }
        public DateTime? EnFechaMod { get; set; }
        public short? EnUbicacion { get; set; }
        public short? EnCredito { get; set; }
        public double? EnCupo { get; set; }
        public int? EnVendedor { get; set; }
        public string? EnReplegal { get; set; }
        public string? EnEstado { get; set; }
        public string? EnNamecomer { get; set; }
        public string? EnEmail { get; set; }
        public string? EnWww { get; set; }
        public string? EnContacto1 { get; set; }
        public string? EnTelfcontacto1 { get; set; }
        public string? EnTipoGrupo { get; set; }
        public string? EnRazonSocial { get; set; }
        public string? EnCuentaConta { get; set; }
        public string? EnUsuario { get; set; }
        public string? EnUsuarioMod { get; set; }
        public string? EnExterior { get; set; }
        public string? EnRelacionado { get; set; }
        public string? EnCorreoElectronico { get; set; }
    }
}
