using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_transaccion")]
public partial class SiTransaccion
{
    [Column("tn_trn_code")]
    public int TnTrnCode { get; set; }

    [Column("tn_descripcion")]
    [StringLength(120)]
    [Unicode(false)]
    public string TnDescripcion { get; set; } = null!;

    [Column("tn_nemonico")]
    [StringLength(120)]
    [Unicode(false)]
    public string? TnNemonico { get; set; }

    [Column("tn_desc_larga")]
    [StringLength(254)]
    [Unicode(false)]
    public string? TnDescLarga { get; set; }

    [Column("tn_trn_padre")]
    public int? TnTrnPadre { get; set; }

    [Column("tn_trn_nivel")]
    public int? TnTrnNivel { get; set; }
}
