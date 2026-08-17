using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_mensajes")]
public partial class SiMensaje
{
    [Column("me_filial")]
    public byte MeFilial { get; set; }

    [Column("me_oficina")]
    public short MeOficina { get; set; }

    [Column("me_cod_mensaje")]
    public int? MeCodMensaje { get; set; }

    [Column("me_mensaje")]
    [StringLength(255)]
    [Unicode(false)]
    public string? MeMensaje { get; set; }
}
