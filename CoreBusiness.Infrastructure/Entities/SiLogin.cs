using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_login")]
public partial class SiLogin
{
    [Column("lo_login")]
    [StringLength(30)]
    [Unicode(false)]
    public string LoLogin { get; set; } = null!;

    [Column("lo_terminal")]
    [StringLength(30)]
    [Unicode(false)]
    public string LoTerminal { get; set; } = null!;

    [Column("lo_server")]
    [StringLength(10)]
    [Unicode(false)]
    public string LoServer { get; set; } = null!;

    [Column("lo_fecha_in", TypeName = "datetime")]
    public DateTime LoFechaIn { get; set; }

    [Column("lo_fecha_out", TypeName = "datetime")]
    public DateTime? LoFechaOut { get; set; }
}
