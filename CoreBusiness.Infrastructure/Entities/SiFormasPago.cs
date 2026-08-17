using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_formas_pago")]
public partial class SiFormasPago
{
    [Column("fp_codigo")]
    [StringLength(2)]
    [Unicode(false)]
    public string? FpCodigo { get; set; }

    [Column("fp_des_codigo")]
    [StringLength(100)]
    [Unicode(false)]
    public string? FpDesCodigo { get; set; }
}
