using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_sector_categoria_vinces")]
public partial class SiSectorCategoriaVince
{
    [Column("scv_filial")]
    public int? ScvFilial { get; set; }

    [Column("scv_oficina")]
    public int? ScvOficina { get; set; }

    [Column("scv_sector")]
    public int? ScvSector { get; set; }

    [Column("scv_des_sector")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ScvDesSector { get; set; }

    [Column("scv_des_categoria")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ScvDesCategoria { get; set; }

    [Column("scv_orden")]
    public int? ScvOrden { get; set; }

    [Column("scv_cod_item")]
    public int? ScvCodItem { get; set; }

    [Column("scv_item")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ScvItem { get; set; }

    [Column("scv_valor")]
    public double? ScvValor { get; set; }
}
