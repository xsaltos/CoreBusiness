using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_sec_factura")]
public partial class SiSecFactura
{
    [Column("sf_filial")]
    public int? SfFilial { get; set; }

    [Column("sf_oficina")]
    public int? SfOficina { get; set; }

    [Column("sf_sec")]
    [StringLength(50)]
    [Unicode(false)]
    public string? SfSec { get; set; }
}
