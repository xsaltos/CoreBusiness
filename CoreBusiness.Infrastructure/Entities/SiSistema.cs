using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Table("si_sistemas")]
public partial class SiSistema
{
    [Key]
    [Column("sis_id")]
    [StringLength(4)]
    [Unicode(false)]
    public string SisId { get; set; } = null!;

    [Column("sis_descripcion")]
    [StringLength(50)]
    [Unicode(false)]
    public string? SisDescripcion { get; set; }

    [Column("sis_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? SisEstado { get; set; }

    [Column("aud_usuario_proc")]
    [StringLength(50)]
    [Unicode(false)]
    public string? AudUsuarioProc { get; set; }

    [Column("aud_fecha_proc", TypeName = "datetime")]
    public DateTime? AudFechaProc { get; set; }
}
