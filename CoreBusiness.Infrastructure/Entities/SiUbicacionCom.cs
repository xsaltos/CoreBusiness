using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_ubicacion_com")]
public partial class SiUbicacionCom
{
    [Column("ub_ubicacion")]
    public short UbUbicacion { get; set; }

    [Column("ub_descripcion")]
    [StringLength(60)]
    [Unicode(false)]
    public string UbDescripcion { get; set; } = null!;

    [Column("ub_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? UbEstado { get; set; }

    [Column("ub_ciudad")]
    public short? UbCiudad { get; set; }
}
