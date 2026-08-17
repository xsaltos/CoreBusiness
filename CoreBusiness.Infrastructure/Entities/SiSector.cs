using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_sector")]
public partial class SiSector
{
    [Column("se_codigo")]
    public byte SeCodigo { get; set; }

    [Column("se_descripcion")]
    [StringLength(60)]
    [Unicode(false)]
    public string SeDescripcion { get; set; } = null!;
}
