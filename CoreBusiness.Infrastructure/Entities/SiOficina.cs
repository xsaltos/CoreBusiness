using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_oficina")]
public partial class SiOficina
{
    [Column("of_filial")]
    public byte OfFilial { get; set; }

    [Column("of_oficina")]
    public short OfOficina { get; set; }

    [Column("of_nombre")]
    [StringLength(64)]
    [Unicode(false)]
    public string OfNombre { get; set; } = null!;

    [Column("of_direccion")]
    [StringLength(150)]
    [Unicode(false)]
    public string OfDireccion { get; set; } = null!;

    [Column("of_ciudad")]
    public short OfCiudad { get; set; }

    [Column("of_telefono")]
    [StringLength(60)]
    [Unicode(false)]
    public string? OfTelefono { get; set; }

    [Column("of_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? OfEstado { get; set; }

    [Column("of_autorizacion_ventas")]
    [StringLength(20)]
    [Unicode(false)]
    public string? OfAutorizacionVentas { get; set; }
}
