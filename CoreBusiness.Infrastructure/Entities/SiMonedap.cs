using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_monedap")]
public partial class SiMonedap
{
    [Column("mo_monedap")]
    public byte MoMonedap { get; set; }

    [Column("mo_descripcionp")]
    [StringLength(60)]
    [Unicode(false)]
    public string? MoDescripcionp { get; set; }

    [Column("mo_paisp")]
    public short MoPaisp { get; set; }

    [Column("mo_estadop")]
    [StringLength(1)]
    [Unicode(false)]
    public string? MoEstadop { get; set; }

    [Column("mo_decimalesp")]
    [StringLength(1)]
    [Unicode(false)]
    public string? MoDecimalesp { get; set; }

    [Column("mo_simbolop")]
    [StringLength(10)]
    [Unicode(false)]
    public string? MoSimbolop { get; set; }
}
