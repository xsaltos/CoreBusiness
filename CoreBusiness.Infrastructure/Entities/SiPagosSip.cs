using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_pagos_sip")]
public partial class SiPagosSip
{
    [Column("cod_pago_sip")]
    [StringLength(10)]
    [Unicode(false)]
    public string? CodPagoSip { get; set; }

    [Column("des_pago_sip")]
    [StringLength(120)]
    [Unicode(false)]
    public string? DesPagoSip { get; set; }
}
