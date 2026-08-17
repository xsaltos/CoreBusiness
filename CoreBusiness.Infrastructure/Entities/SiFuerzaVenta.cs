using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_fuerza_ventas")]
public partial class SiFuerzaVenta
{
    [Column("fv_filial")]
    public int? FvFilial { get; set; }

    [Column("fv_oficina")]
    public int? FvOficina { get; set; }

    [Column("fv_descripcion")]
    [StringLength(200)]
    [Unicode(false)]
    public string? FvDescripcion { get; set; }
}
