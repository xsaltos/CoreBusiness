using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_camiones")]
public partial class SiCamione
{
    [Column("cam_filial")]
    public byte CamFilial { get; set; }

    [Column("cam_oficina")]
    public short CamOficina { get; set; }

    [Column("cam_codcamion")]
    public int CamCodcamion { get; set; }

    [Column("cam_descamion")]
    [StringLength(120)]
    [Unicode(false)]
    public string CamDescamion { get; set; } = null!;

    [Column("cam_placa")]
    [StringLength(120)]
    [Unicode(false)]
    public string? CamPlaca { get; set; }

    [Column("cam_peso_camion")]
    public double? CamPesoCamion { get; set; }

    [Column("cam_matricula")]
    [StringLength(120)]
    [Unicode(false)]
    public string? CamMatricula { get; set; }

    [Column("cam_modelo")]
    [StringLength(120)]
    [Unicode(false)]
    public string? CamModelo { get; set; }

    [Column("cam_marca")]
    [StringLength(120)]
    [Unicode(false)]
    public string? CamMarca { get; set; }

    [Column("cam_ano")]
    public int? CamAno { get; set; }

    [Column("cam_color")]
    [StringLength(120)]
    [Unicode(false)]
    public string? CamColor { get; set; }

    [Column("cam_serie")]
    [StringLength(120)]
    [Unicode(false)]
    public string? CamSerie { get; set; }

    [Column("cam_estado_camion")]
    [StringLength(120)]
    [Unicode(false)]
    public string? CamEstadoCamion { get; set; }

    [Column("cam_observacion")]
    [StringLength(200)]
    [Unicode(false)]
    public string? CamObservacion { get; set; }

    [Column("cam_fecha_crea", TypeName = "datetime")]
    public DateTime? CamFechaCrea { get; set; }

    [Column("cam_fecha_mod", TypeName = "datetime")]
    public DateTime? CamFechaMod { get; set; }

    [Column("cam_usuario_crea")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CamUsuarioCrea { get; set; }

    [Column("cam_usuario_mod")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CamUsuarioMod { get; set; }

    [Column("cam_estado")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CamEstado { get; set; }
}
