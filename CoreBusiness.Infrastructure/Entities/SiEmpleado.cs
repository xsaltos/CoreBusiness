using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_empleados")]
public partial class SiEmpleado
{
    [Column("em_filial")]
    public byte EmFilial { get; set; }

    [Column("em_oficina")]
    public short EmOficina { get; set; }

    [Column("em_empleado")]
    public int EmEmpleado { get; set; }

    [Column("em_apellido_paterno")]
    [StringLength(25)]
    [Unicode(false)]
    public string EmApellidoPaterno { get; set; } = null!;

    [Column("em_apellido_materno")]
    [StringLength(25)]
    [Unicode(false)]
    public string? EmApellidoMaterno { get; set; }

    [Column("em_nombre_completo")]
    [StringLength(40)]
    [Unicode(false)]
    public string? EmNombreCompleto { get; set; }

    [Column("em_nomlar")]
    [StringLength(254)]
    [Unicode(false)]
    public string? EmNomlar { get; set; }

    [Column("em_fecha_nacimiento", TypeName = "datetime")]
    public DateTime? EmFechaNacimiento { get; set; }

    [Column("em_cedula")]
    [StringLength(14)]
    [Unicode(false)]
    public string? EmCedula { get; set; }

    [Column("em_estado_civil")]
    [StringLength(25)]
    [Unicode(false)]
    public string? EmEstadoCivil { get; set; }

    [Column("em_sexo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EmSexo { get; set; }

    [Column("em_direccion")]
    [StringLength(254)]
    [Unicode(false)]
    public string? EmDireccion { get; set; }

    [Column("em_telefono")]
    [StringLength(150)]
    [Unicode(false)]
    public string? EmTelefono { get; set; }

    [Column("em_pasaporte")]
    [StringLength(20)]
    [Unicode(false)]
    public string? EmPasaporte { get; set; }

    [Column("em_ciudad")]
    public short? EmCiudad { get; set; }

    [Column("em_provincia")]
    public short? EmProvincia { get; set; }

    [Column("em_region")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmRegion { get; set; }

    [Column("em_comentario")]
    [StringLength(254)]
    [Unicode(false)]
    public string? EmComentario { get; set; }

    [Column("em_fecha_crea", TypeName = "datetime")]
    public DateTime? EmFechaCrea { get; set; }

    [Column("em_fecha_mod", TypeName = "datetime")]
    public DateTime? EmFechaMod { get; set; }

    [Column("em_pais")]
    public short? EmPais { get; set; }

    [Column("em_lugar_naci")]
    public short? EmLugarNaci { get; set; }

    [Column("em_ubicacion")]
    public int? EmUbicacion { get; set; }

    [Column("em_referencia")]
    [StringLength(60)]
    [Unicode(false)]
    public string? EmReferencia { get; set; }

    [Column("em_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmEstado { get; set; }

    [Column("em_profes")]
    public short? EmProfes { get; set; }

    [Column("em_cargo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EmCargo { get; set; }

    [Column("em_cedulamilitar")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EmCedulamilitar { get; set; }

    [Column("em_cod_jefe")]
    public int? EmCodJefe { get; set; }

    [Column("em_autorizado_cheque")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmAutorizadoCheque { get; set; }

    [Column("em_codseccion")]
    public int? EmCodseccion { get; set; }

    [Column("em_des_seccion")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EmDesSeccion { get; set; }

    [Column("em_codempresa")]
    public int? EmCodempresa { get; set; }

    [Column("em_des_empresa")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EmDesEmpresa { get; set; }

    [Column("em_tipo_rol")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EmTipoRol { get; set; }

    [Column("em_rol")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EmRol { get; set; }

    [Column("em_sexo_rr")]
    public short? EmSexoRr { get; set; }

    [Column("em_cargo_rr")]
    public int? EmCargoRr { get; set; }

    [Column("em_estado_civil_rr")]
    public short? EmEstadoCivilRr { get; set; }

    [Column("em_cargas")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmCargas { get; set; }

    [Column("em_forma_pago")]
    public short? EmFormaPago { get; set; }

    [Column("em_tipo_contrato")]
    public short? EmTipoContrato { get; set; }

    [Column("em_num_afiliacion")]
    [StringLength(30)]
    [Unicode(false)]
    public string? EmNumAfiliacion { get; set; }

    [Column("em_turno")]
    public short? EmTurno { get; set; }

    [Column("em_sueldo")]
    public double? EmSueldo { get; set; }

    [Column("em_seccionlaboral")]
    public short? EmSeccionlaboral { get; set; }

    [Column("em_fecha_contratacion", TypeName = "datetime")]
    public DateTime? EmFechaContratacion { get; set; }

    [Column("em_horas_lab")]
    public short? EmHorasLab { get; set; }

    [Column("em_alimentacion")]
    public double? EmAlimentacion { get; set; }

    [Column("em_transporte")]
    public double? EmTransporte { get; set; }

    [Column("em_seguro")]
    public double? EmSeguro { get; set; }

    [Column("em_sobretiempo")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmSobretiempo { get; set; }

    [Column("em_sueldo_iess")]
    public double? EmSueldoIess { get; set; }

    [Column("em_sueldo_extra")]
    public double? EmSueldoExtra { get; set; }

    [Column("em_mano_obra")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmManoObra { get; set; }

    [Column("em_fecha_afil", TypeName = "datetime")]
    public DateTime? EmFechaAfil { get; set; }

    [Column("em_fecha_sal", TypeName = "datetime")]
    public DateTime? EmFechaSal { get; set; }

    [Column("em_motivo_sal")]
    [StringLength(255)]
    [Unicode(false)]
    public string? EmMotivoSal { get; set; }

    [Column("em_cuenta_conta")]
    [StringLength(20)]
    [Unicode(false)]
    public string? EmCuentaConta { get; set; }

    [Column("em_valor_hora")]
    public double? EmValorHora { get; set; }

    [Column("em_codcosto")]
    public int? EmCodcosto { get; set; }

    [Column("em_costo")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EmCosto { get; set; }

    [Column("em_codocupacion")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EmCodocupacion { get; set; }

    [Column("em_sueldo_int")]
    public double? EmSueldoInt { get; set; }

    [Column("em_sueldo_bonificacion")]
    public double? EmSueldoBonificacion { get; set; }

    [Column("em_sueldo_iess_rep")]
    public double? EmSueldoIessRep { get; set; }

    [Column("em_otros_ingresos")]
    public double? EmOtrosIngresos { get; set; }

    [Column("em_almuerzos")]
    public double? EmAlmuerzos { get; set; }

    [Column("em_amortizacion_vehicular")]
    public double? EmAmortizacionVehicular { get; set; }

    [Column("em_dias_vac")]
    public int? EmDiasVac { get; set; }

    [Column("em_descuento")]
    public double? EmDescuento { get; set; }

    [Column("em_sueldo_adelanto")]
    public double? EmSueldoAdelanto { get; set; }

    [Column("em_aportaciones")]
    public double? EmAportaciones { get; set; }

    [Column("em_horaent", TypeName = "datetime")]
    public DateTime? EmHoraent { get; set; }

    [Column("em_horasal", TypeName = "datetime")]
    public DateTime? EmHorasal { get; set; }

    [Column("em_anticipo_prestamos")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmAnticipoPrestamos { get; set; }

    [Column("em_anticipo_iess")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmAnticipoIess { get; set; }

    [Column("em_anticipo_multas")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmAnticipoMultas { get; set; }

    [Column("em_anticipo_horasextras")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmAnticipoHorasextras { get; set; }

    [Column("em_iess")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmIess { get; set; }

    [Column("em_codigo_multinivel")]
    public int? EmCodigoMultinivel { get; set; }

    [Column("em_anticipo_comisiones")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmAnticipoComisiones { get; set; }

    [Column("em_anticipo_domicilio")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmAnticipoDomicilio { get; set; }

    [Column("em_anticipo_propinas")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmAnticipoPropinas { get; set; }

    [Column("em_anticipo_seguro")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmAnticipoSeguro { get; set; }

    [Column("em_anticipo_alimentacion")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmAnticipoAlimentacion { get; set; }

    [Column("em_anticipo_transporte")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmAnticipoTransporte { get; set; }

    [Column("em_domicilio")]
    public double? EmDomicilio { get; set; }

    [Column("em_propinas")]
    public double? EmPropinas { get; set; }

    [Column("em_horas_extras")]
    public double? EmHorasExtras { get; set; }

    [Column("em_residencia")]
    public double? EmResidencia { get; set; }

    [Column("em_grupo_empleado")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EmGrupoEmpleado { get; set; }

    [Column("em_sub_divisiones")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EmSubDivisiones { get; set; }

    [Column("em_fuerza_ventas")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EmFuerzaVentas { get; set; }

    [Column("em_num_orden")]
    public int? EmNumOrden { get; set; }
}
