using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("provee")]
public partial class Provee
{
    [Column("cedula")]
    [StringLength(13)]
    [Unicode(false)]
    public string? Cedula { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Nombre { get; set; }

    [Column("direccion")]
    [StringLength(120)]
    [Unicode(false)]
    public string? Direccion { get; set; }

    [Column("telefono")]
    [StringLength(12)]
    [Unicode(false)]
    public string? Telefono { get; set; }

    [Column("ciudad")]
    [StringLength(60)]
    [Unicode(false)]
    public string? Ciudad { get; set; }
}
