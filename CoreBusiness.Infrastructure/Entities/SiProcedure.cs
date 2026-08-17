using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_procedure")]
public partial class SiProcedure
{
    [Column("pd_procedure")]
    public short PdProcedure { get; set; }

    [Column("pd_stored_procedure")]
    [StringLength(30)]
    [Unicode(false)]
    public string PdStoredProcedure { get; set; } = null!;

    [Column("pd_base_datos")]
    [StringLength(30)]
    [Unicode(false)]
    public string PdBaseDatos { get; set; } = null!;

    [Column("pd_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PdEstado { get; set; }

    [Column("pd_fecha_ult_mod", TypeName = "datetime")]
    public DateTime? PdFechaUltMod { get; set; }

    [Column("pd_archivo")]
    [StringLength(14)]
    [Unicode(false)]
    public string? PdArchivo { get; set; }
}
