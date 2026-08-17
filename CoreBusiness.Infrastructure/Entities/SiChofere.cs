using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_choferes")]
public partial class SiChofere
{
    [Column("cho_filial")]
    public byte ChoFilial { get; set; }

    [Column("cho_oficina")]
    public short ChoOficina { get; set; }

    [Column("cho_codchofer")]
    public int ChoCodchofer { get; set; }

    [Column("cho_tipo")]
    [StringLength(1)]
    [Unicode(false)]
    public string? ChoTipo { get; set; }

    [Column("cho_paterno")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoPaterno { get; set; }

    [Column("cho_materno")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoMaterno { get; set; }

    [Column("cho_nombrecompleto")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoNombrecompleto { get; set; }

    [Column("cho_nombrecompania")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoNombrecompania { get; set; }

    [Column("cho_replegal")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoReplegal { get; set; }

    [Column("cho_nomlar")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoNomlar { get; set; }

    [Column("cho_cedula")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoCedula { get; set; }

    [Column("cho_telefono")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoTelefono { get; set; }

    [Column("cho_pasaporte")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoPasaporte { get; set; }

    [Column("cho_referencia")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoReferencia { get; set; }

    [Column("cho_direccion")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoDireccion { get; set; }

    [Column("cho_comentario")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoComentario { get; set; }

    [Column("cho_empleado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? ChoEmpleado { get; set; }

    [Column("cho_codcamion")]
    public int? ChoCodcamion { get; set; }

    [Column("cho_descamion")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoDescamion { get; set; }

    [Column("cho_codubicacion")]
    public int? ChoCodubicacion { get; set; }

    [Column("cho_desubicacion")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoDesubicacion { get; set; }

    [Column("cho_codprocedencia")]
    public int? ChoCodprocedencia { get; set; }

    [Column("cho_desprocedencia")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoDesprocedencia { get; set; }

    [Column("cho_codproveedor")]
    public int? ChoCodproveedor { get; set; }

    [Column("cho_desproveedor")]
    [StringLength(120)]
    [Unicode(false)]
    public string? ChoDesproveedor { get; set; }

    [Column("cho_fecha_crea", TypeName = "datetime")]
    public DateTime? ChoFechaCrea { get; set; }

    [Column("cho_fecha_mod", TypeName = "datetime")]
    public DateTime? ChoFechaMod { get; set; }

    [Column("cho_usuario_crea")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ChoUsuarioCrea { get; set; }

    [Column("cho_usuario_mod")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ChoUsuarioMod { get; set; }

    [Column("cho_estado")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ChoEstado { get; set; }

    [Column("cho_cod_empleado")]
    public int? ChoCodEmpleado { get; set; }

    [Column("cho_pago_comision")]
    [StringLength(1)]
    [Unicode(false)]
    public string? ChoPagoComision { get; set; }
}
