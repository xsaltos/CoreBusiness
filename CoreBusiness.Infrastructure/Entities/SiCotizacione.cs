using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_cotizaciones")]
public partial class SiCotizacione
{
    [Column("cz_moneda")]
    public byte CzMoneda { get; set; }

    [Column("cz_fecha", TypeName = "datetime")]
    public DateTime CzFecha { get; set; }

    [Column("cz_valor", TypeName = "money")]
    public decimal CzValor { get; set; }
}
