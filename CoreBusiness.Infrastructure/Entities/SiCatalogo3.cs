using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_catalogo3")]
public partial class SiCatalogo3
{
    [Column("ca3_filial")]
    public int Ca3Filial { get; set; }

    [Column("ca3_oficina")]
    public int Ca3Oficina { get; set; }

    [Column("ca3_codigo")]
    public int Ca3Codigo { get; set; }

    [Column("ca3_descripcion")]
    [StringLength(60)]
    [Unicode(false)]
    public string Ca3Descripcion { get; set; } = null!;

    [Column("ca3_des_item")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Ca3DesItem { get; set; }

    [Column("ca3_descripcion_x")]
    [StringLength(120)]
    [Unicode(false)]
    public string? Ca3DescripcionX { get; set; }
}
