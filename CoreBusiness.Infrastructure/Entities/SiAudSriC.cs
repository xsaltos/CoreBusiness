using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_aud_sri_c")]
public partial class SiAudSriC
{
    [Column("au_filial")]
    public byte AuFilial { get; set; }

    [Column("au_oficina")]
    public short AuOficina { get; set; }

    [Column("au_secuencial")]
    public int AuSecuencial { get; set; }

    [Column("au_fecha_ejecucion", TypeName = "datetime")]
    public DateTime AuFechaEjecucion { get; set; }

    [Column("au_user_ejecuta")]
    [StringLength(12)]
    [Unicode(false)]
    public string AuUserEjecuta { get; set; } = null!;

    [Column("au_ejecutado")]
    [StringLength(1)]
    [Unicode(false)]
    public string AuEjecutado { get; set; } = null!;
}
