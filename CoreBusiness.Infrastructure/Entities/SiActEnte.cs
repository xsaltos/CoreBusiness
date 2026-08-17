using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_act_ente")]
public partial class SiActEnte
{
    [Column("ente")]
    public int? Ente { get; set; }

    [Column("subtipo")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Subtipo { get; set; }

    [Column("apellido_paterno")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ApellidoPaterno { get; set; }

    [Column("apellido_materno")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ApellidoMaterno { get; set; }

    [Column("nombre_completo")]
    [StringLength(120)]
    [Unicode(false)]
    public string? NombreCompleto { get; set; }

    [Column("nomlar")]
    [StringLength(80)]
    [Unicode(false)]
    public string? Nomlar { get; set; }

    [Column("sexo")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Sexo { get; set; }

    [Column("estado_civil")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EstadoCivil { get; set; }

    [Column("namecomercial")]
    [StringLength(120)]
    [Unicode(false)]
    public string? Namecomercial { get; set; }
}
