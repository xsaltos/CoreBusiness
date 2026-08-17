using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[PrimaryKey("MeSisId", "MeId", "MeProId")]
[Table("si_menu")]
public partial class SiMenu
{
    [Key]
    [Column("me_sis_id")]
    [StringLength(4)]
    [Unicode(false)]
    public string MeSisId { get; set; } = null!;

    [Key]
    [Column("me_id")]
    public int MeId { get; set; }

    [Column("me_descripcion")]
    [StringLength(50)]
    [Unicode(false)]
    public string MeDescripcion { get; set; } = null!;

    [Column("me_tipo")]
    [StringLength(1)]
    [Unicode(false)]
    public string? MeTipo { get; set; }

    [Key]
    [Column("me_pro_id")]
    public int MeProId { get; set; }

    [Column("me_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? MeEstado { get; set; }

    [Column("aud_usuario_proc")]
    [StringLength(50)]
    [Unicode(false)]
    public string? AudUsuarioProc { get; set; }

    [Column("aud_fecha_proc", TypeName = "datetime")]
    public DateTime? AudFechaProc { get; set; }

    [Column("me_padre")]
    public int? MePadre { get; set; }
}
