using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_catalogo2")]
public partial class SiCatalogo2
{
    [Column("ca2_filial")]
    public byte Ca2Filial { get; set; }

    [Column("ca2_oficina")]
    public short Ca2Oficina { get; set; }

    [Column("ca2_tabla")]
    public short Ca2Tabla { get; set; }

    [Column("ca2_codigo")]
    public int Ca2Codigo { get; set; }

    [Column("ca2_valor")]
    [StringLength(60)]
    [Unicode(false)]
    public string Ca2Valor { get; set; } = null!;

    [Column("ca2_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string Ca2Estado { get; set; } = null!;
}
