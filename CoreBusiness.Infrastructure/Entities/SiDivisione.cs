using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_divisiones")]
public partial class SiDivisione
{
    [Column("div_filial")]
    public int? DivFilial { get; set; }

    [Column("div_oficina")]
    public int? DivOficina { get; set; }

    [Column("div_descripcion")]
    [StringLength(200)]
    [Unicode(false)]
    public string? DivDescripcion { get; set; }
}
