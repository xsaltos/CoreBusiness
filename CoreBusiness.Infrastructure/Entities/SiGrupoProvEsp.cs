using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[PrimaryKey("GpeFilial", "GpeOficina", "GpeCodprov")]
[Table("si_grupo_prov_esp")]
public partial class SiGrupoProvEsp
{
    [Key]
    [Column("gpe_filial")]
    public byte GpeFilial { get; set; }

    [Key]
    [Column("gpe_oficina")]
    public short GpeOficina { get; set; }

    [Column("gpe_codgrupo")]
    [StringLength(20)]
    [Unicode(false)]
    public string GpeCodgrupo { get; set; } = null!;

    [Column("gpe_nomgrupo")]
    [StringLength(50)]
    [Unicode(false)]
    public string GpeNomgrupo { get; set; } = null!;

    [Key]
    [Column("gpe_codprov")]
    public int GpeCodprov { get; set; }

    [Column("gpe_proveedor")]
    [StringLength(250)]
    [Unicode(false)]
    public string? GpeProveedor { get; set; }

    [Column("gpe_fecha_ing", TypeName = "datetime")]
    public DateTime? GpeFechaIng { get; set; }

    [Column("gpe_fecha_mod", TypeName = "datetime")]
    public DateTime? GpeFechaMod { get; set; }

    [Column("gpe_usuario")]
    [StringLength(20)]
    [Unicode(false)]
    public string? GpeUsuario { get; set; }

    [Column("gpe_estado")]
    [StringLength(20)]
    [Unicode(false)]
    public string? GpeEstado { get; set; }
}
