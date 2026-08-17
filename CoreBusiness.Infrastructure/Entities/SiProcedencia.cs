using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_procedencias")]
public partial class SiProcedencia
{
    [Column("pr_filial")]
    public byte PrFilial { get; set; }

    [Column("pr_oficina")]
    public short PrOficina { get; set; }

    [Column("pr_codprocedencia")]
    public int PrCodprocedencia { get; set; }

    [Column("pr_desprocedencia")]
    [StringLength(200)]
    [Unicode(false)]
    public string PrDesprocedencia { get; set; } = null!;
}
