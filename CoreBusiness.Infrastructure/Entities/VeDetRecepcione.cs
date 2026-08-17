using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("ve_det_recepciones")]
public partial class VeDetRecepcione
{
    [Column("dr_filial")]
    public byte DrFilial { get; set; }

    [Column("dr_oficina")]
    public short DrOficina { get; set; }

    [Column("dr_num_recepcion")]
    public int DrNumRecepcion { get; set; }

    [Column("dr_proveedor")]
    public int DrProveedor { get; set; }

    [Column("dr_ubicacion")]
    public int DrUbicacion { get; set; }

    [Column("dr_cant_envase")]
    public double? DrCantEnvase { get; set; }

    [Column("dr_envase")]
    [StringLength(60)]
    [Unicode(false)]
    public string? DrEnvase { get; set; }

    [Column("dr_valor_x_envase")]
    public double? DrValorXEnvase { get; set; }

    [Column("dr_unid_valor_x_envase")]
    [StringLength(40)]
    [Unicode(false)]
    public string? DrUnidValorXEnvase { get; set; }

    [Column("dr_descripcion")]
    [StringLength(60)]
    [Unicode(false)]
    public string? DrDescripcion { get; set; }

    [Column("dr_desunidad")]
    [StringLength(40)]
    [Unicode(false)]
    public string? DrDesunidad { get; set; }

    [Column("dr_cantidadbruta")]
    public double? DrCantidadbruta { get; set; }

    [Column("dr_desctara")]
    public double? DrDesctara { get; set; }

    [Column("dr_cantidad")]
    public double? DrCantidad { get; set; }

    [Column("dr_categoria")]
    public short DrCategoria { get; set; }

    [Column("dr_variedad")]
    public short? DrVariedad { get; set; }

    [Column("dr_nemonico")]
    [StringLength(40)]
    [Unicode(false)]
    public string? DrNemonico { get; set; }

    [Column("dr_unidad")]
    public short? DrUnidad { get; set; }

    [Column("dr_bodega")]
    public byte DrBodega { get; set; }

    [Column("dr_item")]
    public int DrItem { get; set; }
}
