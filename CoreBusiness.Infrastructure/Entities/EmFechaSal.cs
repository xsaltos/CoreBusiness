using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("em_fecha_sal")]
public partial class EmFechaSal
{
    [Column("em_fecha_sal", TypeName = "datetime")]
    public DateTime? EmFechaSal1 { get; set; }
}
