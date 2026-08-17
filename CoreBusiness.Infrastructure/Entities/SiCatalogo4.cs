using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_catalogo4")]
public partial class SiCatalogo4
{
    [Column("ca4_filial")]
    public int Ca4Filial { get; set; }

    [Column("ca4_oficina")]
    public int Ca4Oficina { get; set; }

    [Column("ca4_codigo")]
    public int Ca4Codigo { get; set; }

    [Column("ca4_descripcion")]
    [StringLength(60)]
    [Unicode(false)]
    public string Ca4Descripcion { get; set; } = null!;
}
