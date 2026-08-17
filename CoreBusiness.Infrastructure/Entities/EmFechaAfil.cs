using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("em_fecha_afil")]
public partial class EmFechaAfil
{
    [Column("em_fecha_afil", TypeName = "datetime")]
    public DateTime? EmFechaAfil1 { get; set; }
}
