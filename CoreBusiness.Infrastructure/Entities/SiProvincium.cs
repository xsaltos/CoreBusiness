using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_provincia")]
public partial class SiProvincium
{
    [Column("pv_provincia")]
    public short PvProvincia { get; set; }

    [Column("pv_descripcion")]
    [StringLength(30)]
    [Unicode(false)]
    public string PvDescripcion { get; set; } = null!;

    [Column("pv_region_nat")]
    [StringLength(2)]
    [Unicode(false)]
    public string? PvRegionNat { get; set; }

    [Column("pv_pais")]
    public short PvPais { get; set; }

    [Column("pv_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PvEstado { get; set; }
}
