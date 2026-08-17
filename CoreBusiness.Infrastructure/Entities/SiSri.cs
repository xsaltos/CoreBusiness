using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_sri")]
public partial class SiSri
{
    [Column("sr_filial")]
    public byte SrFilial { get; set; }

    [Column("sr_oficina")]
    public short SrOficina { get; set; }

    [Column("sr_proveedor")]
    public int SrProveedor { get; set; }

    [Column("sr_num_compra")]
    public int SrNumCompra { get; set; }

    [Column("sr_cofecemi", TypeName = "datetime")]
    public DateTime SrCofecemi { get; set; }

    [Column("sr_cofecreg", TypeName = "datetime")]
    public DateTime SrCofecreg { get; set; }

    [Column("sr_cofecval", TypeName = "datetime")]
    public DateTime SrCofecval { get; set; }

    [Column("sr_cotipcom")]
    public int SrCotipcom { get; set; }

    [Column("sr_corucced")]
    [StringLength(30)]
    [Unicode(false)]
    public string SrCorucced { get; set; } = null!;

    [Column("sr_conumaut")]
    [StringLength(30)]
    [Unicode(false)]
    public string SrConumaut { get; set; } = null!;

    [Column("sr_conumser")]
    [StringLength(30)]
    [Unicode(false)]
    public string SrConumser { get; set; } = null!;

    [Column("sr_coautcon")]
    [StringLength(30)]
    [Unicode(false)]
    public string SrCoautcon { get; set; } = null!;

    [Column("sr_conumcom")]
    [StringLength(30)]
    [Unicode(false)]
    public string SrConumcom { get; set; } = null!;

    [Column("sr_cosucdol")]
    public int SrCosucdol { get; set; }

    [Column("sr_coveniva")]
    public double SrCoveniva { get; set; }

    [Column("sr_covenexe")]
    public double SrCovenexe { get; set; }

    [Column("sr_corettra")]
    public double SrCorettra { get; set; }

    [Column("sr_coretser")]
    public double SrCoretser { get; set; }

    [Column("sr_coretcie")]
    public double SrCoretcie { get; set; }

    [Column("sr_cocoddes")]
    public int SrCocoddes { get; set; }

    [Column("sr_cocommod")]
    public double? SrCocommod { get; set; }

    [Column("sr_coemimod")]
    public double? SrCoemimod { get; set; }

    [Column("sr_cofueuno")]
    public double SrCofueuno { get; set; }

    [Column("sr_cofuecin")]
    public double SrCofuecin { get; set; }

    [Column("sr_cotippro")]
    public int SrCotippro { get; set; }

    [Column("sr_conumerr")]
    public int SrConumerr { get; set; }

    [Column("sr_fecha_ingreso", TypeName = "datetime")]
    public DateTime SrFechaIngreso { get; set; }

    [Column("sr_fecha_ult_mod", TypeName = "datetime")]
    public DateTime? SrFechaUltMod { get; set; }

    [Column("sr_estado")]
    [StringLength(30)]
    [Unicode(false)]
    public string SrEstado { get; set; } = null!;

    [Column("sr_usuario_mod")]
    [StringLength(30)]
    [Unicode(false)]
    public string SrUsuarioMod { get; set; } = null!;
}
