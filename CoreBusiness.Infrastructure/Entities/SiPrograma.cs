using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[PrimaryKey("ProSisId", "ProId")]
[Table("si_programas")]
public partial class SiPrograma
{
    [Key]
    [Column("pro_sis_id")]
    [StringLength(40)]
    [Unicode(false)]
    public string ProSisId { get; set; } = null!;

    [Key]
    [Column("pro_id")]
    public int ProId { get; set; }

    [Column("pro_descripcion")]
    [StringLength(150)]
    [Unicode(false)]
    public string ProDescripcion { get; set; } = null!;

    [Column("pro_ruta")]
    [StringLength(150)]
    [Unicode(false)]
    public string ProRuta { get; set; } = null!;

    [Column("pro_icono")]
    [StringLength(200)]
    [Unicode(false)]
    public string? ProIcono { get; set; }

    [Column("pro_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string ProEstado { get; set; } = null!;

    [Column("aud_usuario_proc")]
    [StringLength(50)]
    [Unicode(false)]
    public string? AudUsuarioProc { get; set; }

    [Column("aud_fecha_proc", TypeName = "datetime")]
    public DateTime? AudFechaProc { get; set; }
}
