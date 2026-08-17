using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_bancos")]
public partial class SiBanco
{
    [Column("ba_filial")]
    public byte BaFilial { get; set; }

    [Column("ba_oficina")]
    public short BaOficina { get; set; }

    [Column("ba_codbanco")]
    public int BaCodbanco { get; set; }

    [Column("ba_desbanco")]
    [StringLength(120)]
    [Unicode(false)]
    public string BaDesbanco { get; set; } = null!;
}
