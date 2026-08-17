using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_pro_rol")]
public partial class SiProRol
{
    [Column("pr_rol")]
    public byte PrRol { get; set; }

    [Column("pr_producto")]
    public byte PrProducto { get; set; }

    [Column("pr_moneda")]
    public byte PrMoneda { get; set; }

    [Column("pr_fecha_crea", TypeName = "datetime")]
    public DateTime? PrFechaCrea { get; set; }

    [Column("pr_autorizante")]
    public short PrAutorizante { get; set; }

    [Column("pr_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PrEstado { get; set; }

    [Column("pr_fecha_ult_mod", TypeName = "datetime")]
    public DateTime? PrFechaUltMod { get; set; }
}
