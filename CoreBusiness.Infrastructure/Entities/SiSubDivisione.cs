using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_sub_divisiones")]
public partial class SiSubDivisione
{
    [Column("sdiv_filial")]
    public int? SdivFilial { get; set; }

    [Column("sdiv_oficina")]
    public int? SdivOficina { get; set; }

    [Column("sdiv_descripcion")]
    [StringLength(200)]
    [Unicode(false)]
    public string? SdivDescripcion { get; set; }
}
