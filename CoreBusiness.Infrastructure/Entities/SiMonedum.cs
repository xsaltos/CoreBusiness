using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_moneda")]
public partial class SiMonedum
{
    [Column("mo_moneda")]
    public byte MoMoneda { get; set; }

    [Column("mo_descripcion")]
    [StringLength(60)]
    [Unicode(false)]
    public string? MoDescripcion { get; set; }

    [Column("mo_pais")]
    public short MoPais { get; set; }

    [Column("mo_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? MoEstado { get; set; }

    [Column("mo_decimales")]
    [StringLength(1)]
    [Unicode(false)]
    public string? MoDecimales { get; set; }

    [Column("mo_simbolo")]
    [StringLength(10)]
    [Unicode(false)]
    public string? MoSimbolo { get; set; }
}
