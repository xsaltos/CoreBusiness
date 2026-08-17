using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("Permisos_Transaccion")]
public partial class PermisosTransaccion
{
    [Column("filial")]
    public int? Filial { get; set; }

    [Column("oficina")]
    public int? Oficina { get; set; }

    [Column("tr")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Tr { get; set; }

    [Column("tipo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Tipo { get; set; }

    [Column("usuario")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Usuario { get; set; }
}
