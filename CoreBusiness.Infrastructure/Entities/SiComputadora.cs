using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_computadoras")]
public partial class SiComputadora
{
    [Column("com_equipo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ComEquipo { get; set; }

    [Column("com_usuario_admin")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ComUsuarioAdmin { get; set; }

    [Column("com_clave_admin")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ComClaveAdmin { get; set; }

    [Column("com_usuario_dominio")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ComUsuarioDominio { get; set; }

    [Column("com_clave_dominio")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ComClaveDominio { get; set; }

    [Column("com_sistema_operativo")]
    [StringLength(255)]
    [Unicode(false)]
    public string? ComSistemaOperativo { get; set; }

    [Column("com_ip")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ComIp { get; set; }

    [Column("com_usuario_equipo")]
    [StringLength(255)]
    [Unicode(false)]
    public string? ComUsuarioEquipo { get; set; }

    [Column("com_login_usuario")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ComLoginUsuario { get; set; }

    [Column("com_estado")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ComEstado { get; set; }
}
