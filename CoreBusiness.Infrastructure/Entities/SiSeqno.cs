using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_seqnos")]
public partial class SiSeqno
{
    [Column("empresa")]
    public byte Empresa { get; set; }

    [Column("oficina")]
    public short Oficina { get; set; }

    [Column("bdatos")]
    [StringLength(30)]
    [Unicode(false)]
    public string Bdatos { get; set; } = null!;

    [Column("tabla")]
    [StringLength(30)]
    [Unicode(false)]
    public string Tabla { get; set; } = null!;

    [Column("siguiente")]
    public int Siguiente { get; set; }

    [Column("pkey")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Pkey { get; set; }
}
