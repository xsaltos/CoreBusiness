using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_producto")]
public partial class SiProducto
{
    [Column("pd_producto")]
    public byte PdProducto { get; set; }

    [Column("pd_descripcion")]
    [StringLength(60)]
    [Unicode(false)]
    public string PdDescripcion { get; set; } = null!;

    [Column("pd_abreviatura")]
    [StringLength(3)]
    [Unicode(false)]
    public string PdAbreviatura { get; set; } = null!;

    [Column("pd_fecha_apertura", TypeName = "datetime")]
    public DateTime PdFechaApertura { get; set; }

    [Column("pd_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PdEstado { get; set; }

    [Column("pd_tipo")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PdTipo { get; set; }

    [Column("pd_saldo_minimo", TypeName = "money")]
    public decimal? PdSaldoMinimo { get; set; }

    [Column("pd_costo", TypeName = "money")]
    public decimal? PdCosto { get; set; }
}
