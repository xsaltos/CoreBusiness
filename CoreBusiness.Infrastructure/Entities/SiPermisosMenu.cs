using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_permisos_menu")]
public partial class SiPermisosMenu
{
    [Column("per_menu_cia")]
    public int? PerMenuCia { get; set; }

    [Column("per_menu_id")]
    public int? PerMenuId { get; set; }

    [Column("per_menu_username")]
    [StringLength(50)]
    [Unicode(false)]
    public string? PerMenuUsername { get; set; }

    [Column("per_menu_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PerMenuEstado { get; set; }

    [Column("aud_usuario_proc")]
    [StringLength(50)]
    [Unicode(false)]
    public string? AudUsuarioProc { get; set; }

    [Column("aud_fecha_proc", TypeName = "datetime")]
    public DateTime? AudFechaProc { get; set; }
}
