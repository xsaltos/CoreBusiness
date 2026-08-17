using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_estados_cal")]
public partial class SiEstadosCal
{
    [Column("ec_filial")]
    public byte EcFilial { get; set; }

    [Column("ec_oficina")]
    public short EcOficina { get; set; }

    [Column("ec_tipo")]
    [StringLength(20)]
    [Unicode(false)]
    public string EcTipo { get; set; } = null!;

    [Column("ec_descripcion")]
    [StringLength(150)]
    [Unicode(false)]
    public string EcDescripcion { get; set; } = null!;
}
