using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_bodega")]
public partial class SiBodega
{
    [Column("bo_codigo")]
    public byte BoCodigo { get; set; }

    [Column("bo_descripcion")]
    [StringLength(60)]
    [Unicode(false)]
    public string BoDescripcion { get; set; } = null!;
}
