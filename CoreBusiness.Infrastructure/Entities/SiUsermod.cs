using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_usermod")]
public partial class SiUsermod
{
    [Column("um_filial")]
    public byte UmFilial { get; set; }

    [Column("um_oficina")]
    public short UmOficina { get; set; }

    [Column("um_modulo")]
    [StringLength(120)]
    [Unicode(false)]
    public string UmModulo { get; set; } = null!;

    [Column("um_usuario")]
    [StringLength(120)]
    [Unicode(false)]
    public string UmUsuario { get; set; } = null!;
}
