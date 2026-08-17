using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Table("si_profile")]
public partial class SiProfile
{
    [Key]
    [Column("pf_cia_id")]
    public int PfCiaId { get; set; }

    [Column("pf_ruc")]
    [StringLength(15)]
    [Unicode(false)]
    public string? PfRuc { get; set; }

    [Column("pf_representante_legal")]
    [StringLength(150)]
    [Unicode(false)]
    public string? PfRepresentanteLegal { get; set; }

    [Column("pf_ruc_rep_legal")]
    [StringLength(15)]
    [Unicode(false)]
    public string? PfRucRepLegal { get; set; }

    [Column("pf_porcentaje_iva")]
    public double? PfPorcentajeIva { get; set; }

    [Column("pf_varias_formas_pago")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PfVariasFormasPago { get; set; }

    [Column("pf_asigna_cajero")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PfAsignaCajero { get; set; }

    [Column("pf_direccion")]
    [StringLength(100)]
    [Unicode(false)]
    public string? PfDireccion { get; set; }

    [Column("pf_telefonos")]
    [StringLength(100)]
    [Unicode(false)]
    public string? PfTelefonos { get; set; }

    [Column("pf_email")]
    [StringLength(50)]
    [Unicode(false)]
    public string? PfEmail { get; set; }
}
