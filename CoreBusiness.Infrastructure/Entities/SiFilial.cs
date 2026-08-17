using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_filial")]
public partial class SiFilial
{
    [Column("fi_filial")]
    public byte FiFilial { get; set; }

    [Column("fi_nombre")]
    [StringLength(64)]
    [Unicode(false)]
    public string FiNombre { get; set; } = null!;

    [Column("fi_direccion")]
    [StringLength(64)]
    [Unicode(false)]
    public string? FiDireccion { get; set; }

    [Column("fi_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? FiEstado { get; set; }

    [Column("fi_abreviatura")]
    [StringLength(8)]
    [Unicode(false)]
    public string FiAbreviatura { get; set; } = null!;

    [Column("fi_rep_nombre")]
    [StringLength(64)]
    [Unicode(false)]
    public string? FiRepNombre { get; set; }

    [Column("fi_ruc")]
    [StringLength(15)]
    [Unicode(false)]
    public string? FiRuc { get; set; }
}
