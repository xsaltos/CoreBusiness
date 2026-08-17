using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Table("si_companias")]
public partial class SiCompania
{
    [Key]
    [Column("cia_id")]
    public int CiaId { get; set; }

    [Column("cia_descripcion")]
    [StringLength(150)]
    [Unicode(false)]
    public string CiaDescripcion { get; set; } = null!;

    [Column("cia_ruc")]
    [StringLength(15)]
    [Unicode(false)]
    public string CiaRuc { get; set; } = null!;

    [Column("cia_direccion")]
    [StringLength(150)]
    [Unicode(false)]
    public string CiaDireccion { get; set; } = null!;

    [Column("cia_telefonos")]
    [StringLength(50)]
    [Unicode(false)]
    public string CiaTelefonos { get; set; } = null!;

    [Column("cia_ciudad")]
    [StringLength(50)]
    [Unicode(false)]
    public string CiaCiudad { get; set; } = null!;

    [Column("cia_representante_legal")]
    [StringLength(150)]
    [Unicode(false)]
    public string CiaRepresentanteLegal { get; set; } = null!;

    [Column("cia_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? CiaEstado { get; set; }

    [Column("aud_usuario_proc")]
    [StringLength(50)]
    [Unicode(false)]
    public string? AudUsuarioProc { get; set; }

    [Column("aud_fecha_proc", TypeName = "datetime")]
    public DateTime? AudFechaProc { get; set; }
}
