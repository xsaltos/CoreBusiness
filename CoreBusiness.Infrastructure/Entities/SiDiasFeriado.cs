using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_dias_feriados")]
public partial class SiDiasFeriado
{
    [Column("df_ciudad")]
    public byte DfCiudad { get; set; }

    [Column("df_fecha", TypeName = "datetime")]
    public DateTime DfFecha { get; set; }
}
