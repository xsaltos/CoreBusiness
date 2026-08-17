using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_cod_autorizaciones")]
public partial class SiCodAutorizacione
{
    [Column("au_codigo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? AuCodigo { get; set; }

    [Column("au_des_codigo")]
    [StringLength(200)]
    [Unicode(false)]
    public string? AuDesCodigo { get; set; }
}
