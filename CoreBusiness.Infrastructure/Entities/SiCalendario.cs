using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_calendario")]
public partial class SiCalendario
{
    [Column("ca_filial")]
    public byte CaFilial { get; set; }

    [Column("ca_oficina")]
    public short CaOficina { get; set; }

    [Column("ca_ano")]
    public int CaAno { get; set; }

    [Column("ca_mes")]
    public int CaMes { get; set; }

    [Column("ca_dia")]
    public int CaDia { get; set; }

    [Column("ca_semana")]
    public int CaSemana { get; set; }

    [Column("ca_dia_des")]
    [StringLength(20)]
    [Unicode(false)]
    public string CaDiaDes { get; set; } = null!;

    [Column("ca_fecha", TypeName = "datetime")]
    public DateTime CaFecha { get; set; }

    [Column("ca_dia_est")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CaDiaEst { get; set; }
}
