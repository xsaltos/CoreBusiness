using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Table("si_permisos_programas")]
public partial class SiPermisosPrograma
{
    [Key]
    [Column("per_id")]
    public int PerId { get; set; }

    [Column("per_sis_id")]
    [StringLength(4)]
    [Unicode(false)]
    public string PerSisId { get; set; } = null!;

    [Column("per_pro_id")]
    public int PerProId { get; set; }

    [Column("per_cia_id")]
    public int PerCiaId { get; set; }

    [Column("per_us_username")]
    [StringLength(15)]
    [Unicode(false)]
    public string PerUsUsername { get; set; } = null!;

    [Column("per_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PerEstado { get; set; }

    [Column("aud_usuario_proc")]
    [StringLength(50)]
    [Unicode(false)]
    public string? AudUsuarioProc { get; set; }

    [Column("aud_fecha_proc", TypeName = "datetime")]
    public DateTime? AudFechaProc { get; set; }
}
