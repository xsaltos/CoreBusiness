using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_usuario_aut")]
public partial class SiUsuarioAut
{
    [Column("ua_filial")]
    public int UaFilial { get; set; }

    [Column("ua_oficina")]
    public int UaOficina { get; set; }

    [Column("ua_usuario")]
    [StringLength(50)]
    [Unicode(false)]
    public string UaUsuario { get; set; } = null!;

    [Column("ua_referencia")]
    [StringLength(150)]
    [Unicode(false)]
    public string UaReferencia { get; set; } = null!;

    [Column("ua_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string UaEstado { get; set; } = null!;

    [Column("ua_comentario")]
    [StringLength(150)]
    [Unicode(false)]
    public string? UaComentario { get; set; }

    [Column("ua_fecha_ingreso", TypeName = "datetime")]
    public DateTime UaFechaIngreso { get; set; }

    [Column("ua_fecha_modif", TypeName = "datetime")]
    public DateTime? UaFechaModif { get; set; }
}
