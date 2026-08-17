using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_contactos")]
public partial class SiContacto
{
    [Column("cn_filial")]
    public byte CnFilial { get; set; }

    [Column("cn_oficina")]
    public short CnOficina { get; set; }

    [Column("cn_ente")]
    public int CnEnte { get; set; }

    [Column("cn_sec")]
    public int CnSec { get; set; }

    [Column("cn_nombre")]
    [StringLength(125)]
    [Unicode(false)]
    public string CnNombre { get; set; } = null!;

    [Column("cn_telefono")]
    [StringLength(12)]
    [Unicode(false)]
    public string? CnTelefono { get; set; }

    [Column("cn_cargo")]
    public short? CnCargo { get; set; }
}
