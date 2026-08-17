using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_catalogo")]
public partial class SiCatalogo
{
    [Column("ca_filial")]
    public byte CaFilial { get; set; }

    [Column("ca_oficina")]
    public short CaOficina { get; set; }

    [Column("ca_tabla")]
    public short CaTabla { get; set; }

    [Column("ca_codigo")]
    public int CaCodigo { get; set; }

    [Column("ca_valor")]
    [StringLength(60)]
    [Unicode(false)]
    public string CaValor { get; set; } = null!;

    [Column("ca_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string CaEstado { get; set; } = null!;

    [Column("ca_valor_compras")]
    [StringLength(120)]
    [Unicode(false)]
    public string? CaValorCompras { get; set; }
}
