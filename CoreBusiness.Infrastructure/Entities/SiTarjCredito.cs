using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_tarj_credito")]
public partial class SiTarjCredito
{
    [Column("tj_codigo")]
    public int TjCodigo { get; set; }

    [Column("tj_destarjeta")]
    [StringLength(150)]
    [Unicode(false)]
    public string TjDestarjeta { get; set; } = null!;

    [Column("tj_bco_emisor")]
    public int? TjBcoEmisor { get; set; }
}
