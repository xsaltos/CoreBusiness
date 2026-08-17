using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_equivalencias")]
public partial class SiEquivalencia
{
    [Column("eq_filial")]
    public byte EqFilial { get; set; }

    [Column("eq_oficina")]
    public short EqOficina { get; set; }

    [Column("eq_codorigen")]
    public int EqCodorigen { get; set; }

    [Column("eq_coddestino")]
    public int EqCoddestino { get; set; }

    [Column("eq_factor")]
    public double EqFactor { get; set; }
}
