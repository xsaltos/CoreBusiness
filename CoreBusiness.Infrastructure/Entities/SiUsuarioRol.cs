using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_usuario_rol")]
public partial class SiUsuarioRol
{
    [Column("ur_login")]
    [StringLength(30)]
    [Unicode(false)]
    public string UrLogin { get; set; } = null!;

    [Column("ur_rol")]
    public byte UrRol { get; set; }

    [Column("ur_fecha_aut", TypeName = "datetime")]
    public DateTime UrFechaAut { get; set; }

    [Column("ur_autorizante")]
    public short UrAutorizante { get; set; }

    [Column("ur_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? UrEstado { get; set; }

    [Column("ur_fecha_ult_mod", TypeName = "datetime")]
    public DateTime? UrFechaUltMod { get; set; }
}
