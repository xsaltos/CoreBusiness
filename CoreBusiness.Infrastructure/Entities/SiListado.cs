using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_listado")]
public partial class SiListado
{
    [Column("numero")]
    public int? Numero { get; set; }

    [Column("estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Estado { get; set; }
}
