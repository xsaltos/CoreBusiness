using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_asociaciones")]
public partial class SiAsociacione
{
    [Column("as_filial")]
    public byte AsFilial { get; set; }

    [Column("as_oficina")]
    public short AsOficina { get; set; }

    [Column("as_ente")]
    public int AsEnte { get; set; }

    [Column("as_sec")]
    public int AsSec { get; set; }

    [Column("as_rel_ente")]
    public int AsRelEnte { get; set; }

    [Column("as_nombre")]
    [StringLength(125)]
    [Unicode(false)]
    public string AsNombre { get; set; } = null!;

    [Column("as_ruc")]
    [StringLength(13)]
    [Unicode(false)]
    public string? AsRuc { get; set; }
}
