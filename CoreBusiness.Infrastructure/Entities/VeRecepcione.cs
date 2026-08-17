using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("ve_recepciones")]
public partial class VeRecepcione
{
    [Column("re_filial")]
    public byte ReFilial { get; set; }

    [Column("re_oficina")]
    public short ReOficina { get; set; }

    [Column("re_num_recepcion")]
    public int ReNumRecepcion { get; set; }

    [Column("re_fecha_recepcion", TypeName = "datetime")]
    public DateTime ReFechaRecepcion { get; set; }

    [Column("re_hora_recepcion")]
    [StringLength(8)]
    [Unicode(false)]
    public string? ReHoraRecepcion { get; set; }

    [Column("re_proveedor")]
    public int ReProveedor { get; set; }

    [Column("re_categoria")]
    public short? ReCategoria { get; set; }

    [Column("re_ubicacion")]
    public int ReUbicacion { get; set; }

    [Column("re_direccion")]
    [StringLength(64)]
    [Unicode(false)]
    public string? ReDireccion { get; set; }

    [Column("re_cedularuc")]
    [StringLength(64)]
    [Unicode(false)]
    public string? ReCedularuc { get; set; }

    [Column("re_nombre")]
    [StringLength(64)]
    [Unicode(false)]
    public string? ReNombre { get; set; }

    [Column("re_ci")]
    [StringLength(64)]
    [Unicode(false)]
    public string? ReCi { get; set; }

    [Column("re_num_placa")]
    [StringLength(64)]
    [Unicode(false)]
    public string? ReNumPlaca { get; set; }

    [Column("re_nombre_transporte")]
    [StringLength(64)]
    [Unicode(false)]
    public string? ReNombreTransporte { get; set; }

    [Column("re_comentario")]
    [StringLength(64)]
    [Unicode(false)]
    public string? ReComentario { get; set; }

    [Column("re_fecha_ingreso", TypeName = "datetime")]
    public DateTime? ReFechaIngreso { get; set; }

    [Column("re_fecha_ult_mod", TypeName = "datetime")]
    public DateTime? ReFechaUltMod { get; set; }

    [Column("re_estado")]
    [StringLength(12)]
    [Unicode(false)]
    public string? ReEstado { get; set; }

    [Column("re_usuario_mod")]
    [StringLength(10)]
    [Unicode(false)]
    public string? ReUsuarioMod { get; set; }

    [Column("re_total_recepcion")]
    public double? ReTotalRecepcion { get; set; }

    [Column("re_liquidacion")]
    [StringLength(1)]
    [Unicode(false)]
    public string? ReLiquidacion { get; set; }

    [Column("re_procesado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? ReProcesado { get; set; }
}
