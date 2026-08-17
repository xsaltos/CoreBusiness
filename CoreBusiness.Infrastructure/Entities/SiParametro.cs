using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_parametro")]
public partial class SiParametro
{
    [Column("pa_producto")]
    [StringLength(3)]
    [Unicode(false)]
    public string PaProducto { get; set; } = null!;

    [Column("pa_nemonico")]
    [StringLength(6)]
    [Unicode(false)]
    public string PaNemonico { get; set; } = null!;

    [Column("pa_parametro")]
    [StringLength(30)]
    [Unicode(false)]
    public string PaParametro { get; set; } = null!;

    [Column("pa_tipo")]
    [StringLength(1)]
    [Unicode(false)]
    public string PaTipo { get; set; } = null!;

    [Column("pa_char")]
    [StringLength(30)]
    [Unicode(false)]
    public string? PaChar { get; set; }

    [Column("pa_tinyint")]
    public byte? PaTinyint { get; set; }

    [Column("pa_smallint")]
    public short? PaSmallint { get; set; }

    [Column("pa_int")]
    public int? PaInt { get; set; }

    [Column("pa_money", TypeName = "money")]
    public decimal? PaMoney { get; set; }

    [Column("pa_datetime", TypeName = "datetime")]
    public DateTime? PaDatetime { get; set; }

    [Column("pa_float")]
    public double? PaFloat { get; set; }
}
