using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_recicladores")]
public partial class SiRecicladore
{
    [Column("rec_filial")]
    public byte RecFilial { get; set; }

    [Column("rec_oficina")]
    public short RecOficina { get; set; }

    [Column("rec_codreciclador")]
    public int RecCodreciclador { get; set; }

    [Column("rec_tipo")]
    [StringLength(1)]
    [Unicode(false)]
    public string? RecTipo { get; set; }

    [Column("rec_paterno")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecPaterno { get; set; }

    [Column("rec_materno")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecMaterno { get; set; }

    [Column("rec_nombrecompleto")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecNombrecompleto { get; set; }

    [Column("rec_nombrecompania")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecNombrecompania { get; set; }

    [Column("rec_replegal")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecReplegal { get; set; }

    [Column("rec_nomlar")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecNomlar { get; set; }

    [Column("rec_cedula")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecCedula { get; set; }

    [Column("rec_telefono")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecTelefono { get; set; }

    [Column("rec_pasaporte")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecPasaporte { get; set; }

    [Column("rec_referencia")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecReferencia { get; set; }

    [Column("rec_direccion")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecDireccion { get; set; }

    [Column("rec_comentario")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecComentario { get; set; }

    [Column("rec_empleado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? RecEmpleado { get; set; }

    [Column("rec_codcamion")]
    public int? RecCodcamion { get; set; }

    [Column("rec_descamion")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecDescamion { get; set; }

    [Column("rec_codubicacion")]
    public int? RecCodubicacion { get; set; }

    [Column("rec_desubicacion")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecDesubicacion { get; set; }

    [Column("rec_codprocedencia")]
    public int? RecCodprocedencia { get; set; }

    [Column("rec_desprocedencia")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecDesprocedencia { get; set; }

    [Column("rec_codproveedor")]
    public int? RecCodproveedor { get; set; }

    [Column("rec_desproveedor")]
    [StringLength(120)]
    [Unicode(false)]
    public string? RecDesproveedor { get; set; }

    [Column("rec_fecha_crea", TypeName = "datetime")]
    public DateTime? RecFechaCrea { get; set; }

    [Column("rec_fecha_mod", TypeName = "datetime")]
    public DateTime? RecFechaMod { get; set; }

    [Column("rec_usuario_crea")]
    [StringLength(20)]
    [Unicode(false)]
    public string? RecUsuarioCrea { get; set; }

    [Column("rec_usuario_mod")]
    [StringLength(20)]
    [Unicode(false)]
    public string? RecUsuarioMod { get; set; }

    [Column("rec_estado")]
    [StringLength(20)]
    [Unicode(false)]
    public string? RecEstado { get; set; }
}
