using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("temp_saldo_cartera")]
public partial class TempSaldoCartera
{
    [Column("filial")]
    public int? Filial { get; set; }

    [Column("oficina")]
    public int? Oficina { get; set; }

    [Column("saldo")]
    public double? Saldo { get; set; }
}
