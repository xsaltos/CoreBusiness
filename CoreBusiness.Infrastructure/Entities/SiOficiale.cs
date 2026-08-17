using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[PrimaryKey("OfFilial", "OfOficina", "OfCodigo")]
[Table("si_oficiales")]
public partial class SiOficiale
{
    [Key]
    [Column("of_filial")]
    public byte OfFilial { get; set; }

    [Key]
    [Column("of_oficina")]
    public short OfOficina { get; set; }

    [Key]
    [Column("of_codigo")]
    public int OfCodigo { get; set; }

    [Column("of_descripcion")]
    [StringLength(255)]
    [Unicode(false)]
    public string? OfDescripcion { get; set; }

    [Column("of_cod_chofer")]
    public int? OfCodChofer { get; set; }

    [Column("of_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? OfEstado { get; set; }
}
