using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_unidades")]
public partial class SiUnidade
{
    [Column("un_filial")]
    public byte UnFilial { get; set; }

    [Column("un_oficina")]
    public short UnOficina { get; set; }

    [Column("un_codigo")]
    public int UnCodigo { get; set; }

    [Column("un_descripcion")]
    [StringLength(60)]
    [Unicode(false)]
    public string UnDescripcion { get; set; } = null!;

    [Column("un_abreviatura")]
    [StringLength(60)]
    [Unicode(false)]
    public string? UnAbreviatura { get; set; }
}
