using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_rol")]
public partial class SiRol
{
    [Column("ro_rol")]
    public byte RoRol { get; set; }

    [Column("ro_filial")]
    public byte RoFilial { get; set; }

    [Column("ro_descripcion")]
    [StringLength(60)]
    [Unicode(false)]
    public string RoDescripcion { get; set; } = null!;

    [Column("ro_fecha_crea", TypeName = "datetime")]
    public DateTime RoFechaCrea { get; set; }

    [Column("ro_creador")]
    public short RoCreador { get; set; }

    [Column("ro_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? RoEstado { get; set; }

    [Column("ro_fecha_ult_mod", TypeName = "datetime")]
    public DateTime? RoFechaUltMod { get; set; }
}
