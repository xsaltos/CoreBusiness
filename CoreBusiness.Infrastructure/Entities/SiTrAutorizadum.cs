using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_tr_autorizada")]
public partial class SiTrAutorizadum
{
    [Column("ta_producto")]
    public int TaProducto { get; set; }

    [Column("ta_moneda")]
    public int TaMoneda { get; set; }

    [Column("ta_transaccion")]
    public int TaTransaccion { get; set; }

    [Column("ta_rol")]
    public int TaRol { get; set; }

    [Column("ta_fecha_aut", TypeName = "datetime")]
    public DateTime? TaFechaAut { get; set; }

    [Column("ta_autorizante")]
    public int? TaAutorizante { get; set; }

    [Column("ta_estado")]
    [StringLength(50)]
    [Unicode(false)]
    public string? TaEstado { get; set; }

    [Column("ta_fecha_ult_mod", TypeName = "datetime")]
    public DateTime? TaFechaUltMod { get; set; }
}
