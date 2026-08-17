using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[PrimaryKey("GcFilial", "GcOficina", "GcCodciudad")]
[Table("si_grupo_ciudades")]
public partial class SiGrupoCiudade
{
    [Key]
    [Column("gc_filial")]
    public byte GcFilial { get; set; }

    [Key]
    [Column("gc_oficina")]
    public short GcOficina { get; set; }

    [Column("gc_ciudad_cabecera")]
    public int GcCiudadCabecera { get; set; }

    [Key]
    [Column("gc_codciudad")]
    public int GcCodciudad { get; set; }

    [Column("gc_ciudad")]
    [StringLength(250)]
    [Unicode(false)]
    public string? GcCiudad { get; set; }

    [Column("gc_codgrupo")]
    public int? GcCodgrupo { get; set; }

    [Column("gc_nomgrupo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? GcNomgrupo { get; set; }

    [Column("gc_fecha_ing", TypeName = "datetime")]
    public DateTime? GcFechaIng { get; set; }

    [Column("gc_usuario")]
    [StringLength(20)]
    [Unicode(false)]
    public string? GcUsuario { get; set; }

    [Column("gc_estado")]
    [StringLength(20)]
    [Unicode(false)]
    public string? GcEstado { get; set; }
}
