using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[PrimaryKey("VdPeId", "VdPeCiaId")]
[Table("si_vendedores")]
public partial class SiVendedore
{
    [Key]
    [Column("vd_pe_id")]
    public int VdPeId { get; set; }

    [Key]
    [Column("vd_pe_cia_id")]
    public int VdPeCiaId { get; set; }

    [Column("vd_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? VdEstado { get; set; }

    [Column("aud_usuario_proc")]
    [StringLength(50)]
    [Unicode(false)]
    public string? AudUsuarioProc { get; set; }

    [Column("aud_fecha_proc", TypeName = "datetime")]
    public DateTime? AudFechaProc { get; set; }
}
