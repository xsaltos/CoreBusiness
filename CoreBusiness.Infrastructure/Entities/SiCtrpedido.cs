using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_ctrpedido")]
public partial class SiCtrpedido
{
    [Column("ctr_filial")]
    public byte CtrFilial { get; set; }

    [Column("ctr_oficina")]
    public short CtrOficina { get; set; }

    [Column("ctr_horabase")]
    public int CtrHorabase { get; set; }

    [Column("ctr_motivo")]
    [StringLength(25)]
    [Unicode(false)]
    public string CtrMotivo { get; set; } = null!;
}
