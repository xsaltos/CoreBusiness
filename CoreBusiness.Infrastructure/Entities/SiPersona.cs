using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[PrimaryKey("PeId", "PeNuc")]
[Table("si_personas")]
public partial class SiPersona
{
    [Key]
    [Column("pe_id")]
    public int PeId { get; set; }

    [Key]
    [Column("pe_nuc")]
    [StringLength(50)]
    [Unicode(false)]
    public string PeNuc { get; set; } = null!;

    [Column("pe_apellidos")]
    [StringLength(50)]
    [Unicode(false)]
    public string PeApellidos { get; set; } = null!;

    [Column("pe_nombres")]
    [StringLength(50)]
    [Unicode(false)]
    public string PeNombres { get; set; } = null!;

    [Column("pe_email")]
    [StringLength(50)]
    [Unicode(false)]
    public string PeEmail { get; set; } = null!;

    [Column("pe_direccion")]
    [StringLength(150)]
    [Unicode(false)]
    public string PeDireccion { get; set; } = null!;

    [Column("pe_telefonos")]
    [StringLength(50)]
    [Unicode(false)]
    public string PeTelefonos { get; set; } = null!;

    [Column("pe_fecha_nac")]
    public DateOnly PeFechaNac { get; set; }

    [Column("pe_lugar_nac")]
    [StringLength(50)]
    [Unicode(false)]
    public string PeLugarNac { get; set; } = null!;

    [Column("pe_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string PeEstado { get; set; } = null!;

    [Column("aud_usuario_proc")]
    [StringLength(50)]
    [Unicode(false)]
    public string? AudUsuarioProc { get; set; }

    [Column("aud_fecha_proc", TypeName = "datetime")]
    public DateTime? AudFechaProc { get; set; }
}
