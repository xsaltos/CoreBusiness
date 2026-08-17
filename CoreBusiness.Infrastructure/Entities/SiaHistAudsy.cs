using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[PrimaryKey("HaFilial", "HaOficina", "HaNumero", "HaUsuario")]
[Table("sia_hist_audsys")]
public partial class SiaHistAudsy
{
    [Key]
    [Column("ha_filial")]
    public int HaFilial { get; set; }

    [Key]
    [Column("ha_oficina")]
    public int HaOficina { get; set; }

    [Key]
    [Column("ha_numero")]
    public int HaNumero { get; set; }

    [Key]
    [Column("ha_usuario")]
    [StringLength(100)]
    [Unicode(false)]
    public string HaUsuario { get; set; } = null!;

    [Column("ha_fecha", TypeName = "datetime")]
    public DateTime? HaFecha { get; set; }

    [Column("ha_referencia")]
    [StringLength(100)]
    [Unicode(false)]
    public string? HaReferencia { get; set; }

    [Column("ha_motivo")]
    [StringLength(255)]
    [Unicode(false)]
    public string? HaMotivo { get; set; }
}
