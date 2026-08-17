using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_errores")]
public partial class SiErrore
{
    [Column("numero")]
    public int Numero { get; set; }

    [Column("severidad")]
    public int Severidad { get; set; }

    [Column("mensaje")]
    [StringLength(132)]
    [Unicode(false)]
    public string Mensaje { get; set; } = null!;
}
