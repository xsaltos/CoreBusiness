using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[PrimaryKey("UsPeId", "UsUsername")]
[Table("si_usuarios_new")]
public partial class SiUsuariosNew
{
    [Key]
    [Column("us_pe_id")]
    public int UsPeId { get; set; }

    [Key]
    [Column("us_username")]
    [StringLength(50)]
    [Unicode(false)]
    public string UsUsername { get; set; } = null!;

    [Column("us_password")]
    [StringLength(250)]
    [Unicode(false)]
    public string UsPassword { get; set; } = null!;

    [Column("us_tipo_usuario")]
    [StringLength(4)]
    [Unicode(false)]
    public string UsTipoUsuario { get; set; } = null!;

    [Column("us_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string UsEstado { get; set; } = null!;

    [Column("aud_usuario_proc")]
    [StringLength(50)]
    [Unicode(false)]
    public string? AudUsuarioProc { get; set; }

    [Column("aud_fecha_proc", TypeName = "datetime")]
    public DateTime? AudFechaProc { get; set; }
}
