using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_nemonicos")]
public partial class SiNemonico
{
    [Column("ne_nemonico")]
    [StringLength(50)]
    [Unicode(false)]
    public string NeNemonico { get; set; } = null!;

    [Column("ne_des_nemonico")]
    [StringLength(250)]
    [Unicode(false)]
    public string? NeDesNemonico { get; set; }
}
