using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_ciudad")]
public partial class SiCiudad
{
    [Column("ci_ciudad")]
    public short CiCiudad { get; set; }

    [Column("ci_descripcion")]
    [StringLength(60)]
    [Unicode(false)]
    public string CiDescripcion { get; set; } = null!;

    [Column("ci_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? CiEstado { get; set; }

    [Column("ci_provincia")]
    public byte? CiProvincia { get; set; }

    [Column("ci_pais")]
    public short? CiPais { get; set; }
}
