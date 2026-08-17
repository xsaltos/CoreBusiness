using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_pro_transaccion")]
public partial class SiProTransaccion
{
    [Column("pt_producto")]
    public byte PtProducto { get; set; }

    [Column("pt_moneda")]
    public byte PtMoneda { get; set; }

    [Column("pt_transaccion")]
    public short PtTransaccion { get; set; }

    [Column("pt_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PtEstado { get; set; }

    [Column("pt_fecha_ult_mod", TypeName = "datetime")]
    public DateTime? PtFechaUltMod { get; set; }

    [Column("pt_procedure")]
    public short? PtProcedure { get; set; }
}
