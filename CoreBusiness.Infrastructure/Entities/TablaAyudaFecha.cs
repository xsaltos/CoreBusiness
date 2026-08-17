using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("tabla_ayuda_fecha")]
public partial class TablaAyudaFecha
{
    [Column("fecha", TypeName = "datetime")]
    public DateTime? Fecha { get; set; }

    [Column("dia")]
    public int? Dia { get; set; }
}
