using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_pais")]
public partial class SiPai
{
    [Column("pa_pais")]
    public short PaPais { get; set; }

    [Column("pa_descripcion")]
    [StringLength(60)]
    [Unicode(false)]
    public string PaDescripcion { get; set; } = null!;

    [Column("pa_abreviatura")]
    [StringLength(3)]
    [Unicode(false)]
    public string PaAbreviatura { get; set; } = null!;

    [Column("pa_nacionalidad")]
    [StringLength(30)]
    [Unicode(false)]
    public string PaNacionalidad { get; set; } = null!;

    [Column("pa_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PaEstado { get; set; }

    [Column("pa_continente")]
    [StringLength(3)]
    [Unicode(false)]
    public string PaContinente { get; set; } = null!;
}
