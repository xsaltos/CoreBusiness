using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_transporte")]
public partial class SiTransporte
{
    [Column("trp_codtransporte")]
    public int TrpCodtransporte { get; set; }

    [Column("trp_transp_nomlar")]
    [StringLength(120)]
    [Unicode(false)]
    public string TrpTranspNomlar { get; set; } = null!;

    [Column("trp_direccion")]
    [StringLength(255)]
    [Unicode(false)]
    public string? TrpDireccion { get; set; }

    [Column("trp_telefono")]
    [StringLength(120)]
    [Unicode(false)]
    public string? TrpTelefono { get; set; }

    [Column("trp_ubicacion")]
    [StringLength(120)]
    [Unicode(false)]
    public string? TrpUbicacion { get; set; }

    [Column("trp_destinos")]
    [StringLength(120)]
    [Unicode(false)]
    public string? TrpDestinos { get; set; }

    [Column("trp_observacion")]
    [StringLength(255)]
    [Unicode(false)]
    public string? TrpObservacion { get; set; }
}
