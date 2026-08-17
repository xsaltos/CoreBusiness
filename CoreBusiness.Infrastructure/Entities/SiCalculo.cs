using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_calculos")]
public partial class SiCalculo
{
    [Column("ca_filial")]
    public byte CaFilial { get; set; }

    [Column("ca_oficina")]
    public short CaOficina { get; set; }

    [Column("ca_fecha", TypeName = "datetime")]
    public DateTime CaFecha { get; set; }

    [Column("ca_cancelado")]
    [StringLength(1)]
    [Unicode(false)]
    public string CaCancelado { get; set; } = null!;

    [Column("ca_cod_mensaje")]
    public int? CaCodMensaje { get; set; }
}
