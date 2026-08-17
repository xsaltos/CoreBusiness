using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_usuario")]
public partial class SiUsuario
{
    [Column("us_filial")]
    public byte UsFilial { get; set; }

    [Column("us_oficina")]
    public short UsOficina { get; set; }

    [Column("us_login")]
    [StringLength(30)]
    [Unicode(false)]
    public string UsLogin { get; set; } = null!;

    [Column("us_fecha_asig", TypeName = "datetime")]
    public DateTime UsFechaAsig { get; set; }

    [Column("us_clave")]
    [StringLength(30)]
    [Unicode(false)]
    public string? UsClave { get; set; }

    [Column("us_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? UsEstado { get; set; }

    [Column("us_usuario")]
    [StringLength(30)]
    [Unicode(false)]
    public string? UsUsuario { get; set; }

    [Column("us_cambiar")]
    [StringLength(1)]
    [Unicode(false)]
    public string? UsCambiar { get; set; }

    [Column("us_longitud")]
    public int? UsLongitud { get; set; }

    [Column("us_tipo")]
    public int? UsTipo { get; set; }
}
