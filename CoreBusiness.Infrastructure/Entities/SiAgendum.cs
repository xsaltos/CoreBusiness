using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_agenda")]
public partial class SiAgendum
{
    [Column("ag_filial")]
    public int AgFilial { get; set; }

    [Column("ag_oficina")]
    public short AgOficina { get; set; }

    [Column("ag_ente")]
    [StringLength(120)]
    [Unicode(false)]
    public string AgEnte { get; set; } = null!;

    [Column("ag_ente1")]
    [StringLength(120)]
    [Unicode(false)]
    public string AgEnte1 { get; set; } = null!;

    [Column("ag_ente2")]
    [StringLength(120)]
    [Unicode(false)]
    public string? AgEnte2 { get; set; }

    [Column("ag_ente3")]
    [StringLength(120)]
    [Unicode(false)]
    public string? AgEnte3 { get; set; }

    [Column("ag_nombre1")]
    [StringLength(120)]
    [Unicode(false)]
    public string? AgNombre1 { get; set; }

    [Column("ag_direccion1")]
    [StringLength(120)]
    [Unicode(false)]
    public string? AgDireccion1 { get; set; }

    [Column("ag_telefonos1")]
    [StringLength(120)]
    [Unicode(false)]
    public string? AgTelefonos1 { get; set; }

    [Column("ag_nombre2")]
    [StringLength(120)]
    [Unicode(false)]
    public string? AgNombre2 { get; set; }

    [Column("ag_direccion2")]
    [StringLength(120)]
    [Unicode(false)]
    public string? AgDireccion2 { get; set; }

    [Column("ag_telefonos2")]
    [StringLength(120)]
    [Unicode(false)]
    public string? AgTelefonos2 { get; set; }

    [Column("ag_nombre3")]
    [StringLength(120)]
    [Unicode(false)]
    public string? AgNombre3 { get; set; }

    [Column("ag_direccion3")]
    [StringLength(120)]
    [Unicode(false)]
    public string? AgDireccion3 { get; set; }

    [Column("ag_telefonos3")]
    [StringLength(120)]
    [Unicode(false)]
    public string? AgTelefonos3 { get; set; }

    [Column("ag_comentario")]
    [StringLength(120)]
    [Unicode(false)]
    public string? AgComentario { get; set; }
}
