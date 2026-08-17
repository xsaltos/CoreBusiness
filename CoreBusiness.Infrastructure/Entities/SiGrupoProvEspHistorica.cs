using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[PrimaryKey("GpehFilial", "GpehOficina", "GpehCodprov", "GpehFechaMod")]
[Table("si_grupo_prov_esp_historica")]
public partial class SiGrupoProvEspHistorica
{
    [Key]
    [Column("gpeh_filial")]
    public byte GpehFilial { get; set; }

    [Key]
    [Column("gpeh_oficina")]
    public short GpehOficina { get; set; }

    [Column("gpeh_codgrupo")]
    [StringLength(20)]
    [Unicode(false)]
    public string GpehCodgrupo { get; set; } = null!;

    [Column("gpeh_nomgrupo")]
    [StringLength(50)]
    [Unicode(false)]
    public string GpehNomgrupo { get; set; } = null!;

    [Key]
    [Column("gpeh_codprov")]
    public int GpehCodprov { get; set; }

    [Column("gpeh_proveedor")]
    [StringLength(250)]
    [Unicode(false)]
    public string? GpehProveedor { get; set; }

    [Column("gpeh_fecha_ing", TypeName = "datetime")]
    public DateTime? GpehFechaIng { get; set; }

    [Key]
    [Column("gpeh_fecha_mod", TypeName = "datetime")]
    public DateTime GpehFechaMod { get; set; }

    [Column("gpeh_usuario")]
    [StringLength(20)]
    [Unicode(false)]
    public string? GpehUsuario { get; set; }

    [Column("gpeh_usuario_mod")]
    [StringLength(20)]
    [Unicode(false)]
    public string? GpehUsuarioMod { get; set; }

    [Column("gpeh_estado")]
    [StringLength(20)]
    [Unicode(false)]
    public string? GpehEstado { get; set; }
}
