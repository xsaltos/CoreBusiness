using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("clientes")]
public partial class Cliente
{
    [Column("STATUS")]
    public bool Status { get; set; }

    [Column("CODIGO")]
    [StringLength(255)]
    public string? Codigo { get; set; }

    [Column("NOMBRE")]
    [StringLength(255)]
    public string? Nombre { get; set; }

    [Column("DIRECCION")]
    [StringLength(255)]
    public string? Direccion { get; set; }

    [Column("TELEFONO")]
    [StringLength(255)]
    public string? Telefono { get; set; }

    [Column("FECHA_INGRESO", TypeName = "smalldatetime")]
    public DateTime? FechaIngreso { get; set; }

    [Column("CEDULA")]
    [StringLength(255)]
    public string? Cedula { get; set; }

    [Column("CONTACTO")]
    [StringLength(255)]
    public string? Contacto { get; set; }

    [Column("DOMICILIO")]
    [StringLength(255)]
    public string? Domicilio { get; set; }

    [Column("TELDOM")]
    [StringLength(255)]
    public string? Teldom { get; set; }

    [Column("FAX")]
    [StringLength(255)]
    public string? Fax { get; set; }

    [Column("EMAIL")]
    [StringLength(255)]
    public string? Email { get; set; }

    [Column("TRANSPORTE")]
    [StringLength(255)]
    public string? Transporte { get; set; }

    [Column("ZONA")]
    [StringLength(255)]
    public string? Zona { get; set; }

    [Column("CIUDAD")]
    [StringLength(255)]
    public string? Ciudad { get; set; }

    [Column("VENDEDOR")]
    [StringLength(255)]
    public string? Vendedor { get; set; }

    [Column("CATEGORIA")]
    [StringLength(255)]
    public string? Categoria { get; set; }

    [Column("CUPO")]
    public double? Cupo { get; set; }

    [Column("OBSERVACIONES")]
    [StringLength(255)]
    public string? Observaciones { get; set; }

    [Column("DEBITO_S")]
    public double? DebitoS { get; set; }

    [Column("CREDITO_S")]
    public double? CreditoS { get; set; }

    [Column("DEBITO_D")]
    public double? DebitoD { get; set; }

    [Column("CREDITO_D")]
    public double? CreditoD { get; set; }

    [Column("ULTIMO_PAGO", TypeName = "smalldatetime")]
    public DateTime? UltimoPago { get; set; }

    [Column("ULTIMA_FACTURA", TypeName = "smalldatetime")]
    public DateTime? UltimaFactura { get; set; }

    [Column("FOTO")]
    [StringLength(255)]
    public string? Foto { get; set; }

    [Column("VER_CEDULA")]
    public bool VerCedula { get; set; }

    [Column("CTACONTABLE")]
    [StringLength(255)]
    public string? Ctacontable { get; set; }

    [Column("EXTRANJERO")]
    public bool Extranjero { get; set; }

    [Column("USUARIO_ING")]
    [StringLength(255)]
    public string? UsuarioIng { get; set; }

    [Column("FECHA_ING", TypeName = "smalldatetime")]
    public DateTime? FechaIng { get; set; }

    [Column("HORA_ING")]
    [StringLength(255)]
    public string? HoraIng { get; set; }

    [Column("USUARIO_ACT")]
    [StringLength(255)]
    public string? UsuarioAct { get; set; }

    [Column("FECHA_ACT", TypeName = "smalldatetime")]
    public DateTime? FechaAct { get; set; }

    [Column("HORA_ACT")]
    [StringLength(255)]
    public string? HoraAct { get; set; }
}
