using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_catalogo1")]
public partial class SiCatalogo1
{
    [Column("ca1_filial")]
    public byte Ca1Filial { get; set; }

    [Column("ca1_oficina")]
    public short Ca1Oficina { get; set; }

    [Column("ca1_tabla")]
    public short Ca1Tabla { get; set; }

    [Column("ca1_codigo")]
    public int Ca1Codigo { get; set; }

    [Column("ca1_valor")]
    [StringLength(60)]
    [Unicode(false)]
    public string Ca1Valor { get; set; } = null!;

    [Column("ca1_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string Ca1Estado { get; set; } = null!;
}
