using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_tabla")]
public partial class SiTabla
{
    [Column("ta_filial")]
    public byte TaFilial { get; set; }

    [Column("ta_oficina")]
    public short TaOficina { get; set; }

    [Column("ta_codigo")]
    public short TaCodigo { get; set; }

    [Column("ta_tabla")]
    [StringLength(30)]
    [Unicode(false)]
    public string TaTabla { get; set; } = null!;

    [Column("ta_descripcion")]
    [StringLength(60)]
    [Unicode(false)]
    public string TaDescripcion { get; set; } = null!;
}
