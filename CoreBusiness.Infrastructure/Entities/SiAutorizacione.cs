using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_autorizaciones")]
public partial class SiAutorizacione
{
    [Column("au_filial")]
    public byte AuFilial { get; set; }

    [Column("au_oficina")]
    public short AuOficina { get; set; }

    [Column("au_usuario")]
    [StringLength(30)]
    [Unicode(false)]
    public string AuUsuario { get; set; } = null!;

    [Column("au_clave")]
    [StringLength(30)]
    [Unicode(false)]
    public string AuClave { get; set; } = null!;

    [Column("au_producto")]
    public byte AuProducto { get; set; }

    [Column("au_trn")]
    public int AuTrn { get; set; }

    [Column("au_fecha_crea", TypeName = "datetime")]
    public DateTime AuFechaCrea { get; set; }

    [Column("au_creador")]
    [StringLength(30)]
    [Unicode(false)]
    public string AuCreador { get; set; } = null!;

    [Column("au_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string AuEstado { get; set; } = null!;

    [Column("au_fecha_ult_mod", TypeName = "datetime")]
    public DateTime? AuFechaUltMod { get; set; }
}
