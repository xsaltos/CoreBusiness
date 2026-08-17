using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_precio_sector")]
public partial class SiPrecioSector
{
    [Column("ps_filial")]
    public int? PsFilial { get; set; }

    [Column("ps_oficina")]
    public int? PsOficina { get; set; }

    [Column("ps_cod_sector")]
    [StringLength(50)]
    [Unicode(false)]
    public string? PsCodSector { get; set; }

    [Column("ps_des_sector")]
    [StringLength(50)]
    [Unicode(false)]
    public string? PsDesSector { get; set; }

    [Column("ps_valor_agua")]
    public double? PsValorAgua { get; set; }

    [Column("ps_valor_alcantarillado")]
    public double? PsValorAlcantarillado { get; set; }

    [Column("ps_valor_servicios")]
    public double? PsValorServicios { get; set; }

    [Column("ps_valor_otros")]
    public double? PsValorOtros { get; set; }

    [Column("ps_comentario")]
    [StringLength(120)]
    [Unicode(false)]
    public string? PsComentario { get; set; }
}
