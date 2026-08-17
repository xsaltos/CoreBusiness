using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_bancos_sip")]
public partial class SiBancosSip
{
    [Column("sip_cod_banco")]
    [StringLength(10)]
    [Unicode(false)]
    public string? SipCodBanco { get; set; }

    [Column("sip_des_banco")]
    [StringLength(120)]
    [Unicode(false)]
    public string? SipDesBanco { get; set; }
}
