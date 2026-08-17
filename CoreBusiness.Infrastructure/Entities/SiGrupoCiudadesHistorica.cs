using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[PrimaryKey("GchFilial", "GchOficina", "GchCiudadCabecera", "GchCodciudad", "GchFechaMod")]
[Table("si_grupo_ciudades_historica")]
public partial class SiGrupoCiudadesHistorica
{
    [Key]
    [Column("gch_filial")]
    public byte GchFilial { get; set; }

    [Key]
    [Column("gch_oficina")]
    public short GchOficina { get; set; }

    [Key]
    [Column("gch_ciudad_cabecera")]
    public int GchCiudadCabecera { get; set; }

    [Key]
    [Column("gch_codciudad")]
    public int GchCodciudad { get; set; }

    [Column("gch_ciudad")]
    [StringLength(250)]
    [Unicode(false)]
    public string? GchCiudad { get; set; }

    [Column("gch_codgrupo")]
    public int? GchCodgrupo { get; set; }

    [Column("gch_nomgrupo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? GchNomgrupo { get; set; }

    [Column("gch_fecha_ing", TypeName = "datetime")]
    public DateTime? GchFechaIng { get; set; }

    [Key]
    [Column("gch_fecha_mod", TypeName = "datetime")]
    public DateTime GchFechaMod { get; set; }

    [Column("gch_usuario")]
    [StringLength(20)]
    [Unicode(false)]
    public string? GchUsuario { get; set; }

    [Column("gch_usuario_mod")]
    [StringLength(20)]
    [Unicode(false)]
    public string? GchUsuarioMod { get; set; }

    [Column("gch_estado")]
    [StringLength(20)]
    [Unicode(false)]
    public string? GchEstado { get; set; }
}
