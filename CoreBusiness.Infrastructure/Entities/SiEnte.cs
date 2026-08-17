using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

[Keyless]
[Table("si_ente")]
public partial class SiEnte
{
    [Column("en_filial")]
    public byte EnFilial { get; set; }

    [Column("en_oficina")]
    public short EnOficina { get; set; }

    [Column("en_grupo")]
    public byte EnGrupo { get; set; }

    [Column("en_subtipo")]
    [StringLength(1)]
    [Unicode(false)]
    public string EnSubtipo { get; set; } = null!;

    [Column("en_ente")]
    public int EnEnte { get; set; }

    [Column("en_apellido_paterno")]
    [StringLength(120)]
    [Unicode(false)]
    public string EnApellidoPaterno { get; set; } = null!;

    [Column("en_apellido_materno")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnApellidoMaterno { get; set; }

    [Column("en_nombre_completo")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnNombreCompleto { get; set; }

    [Column("en_sexo")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnSexo { get; set; }

    [Column("en_estado_civil")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnEstadoCivil { get; set; }

    [Column("en_fecha_nacimiento", TypeName = "datetime")]
    public DateTime? EnFechaNacimiento { get; set; }

    [Column("en_ced_ruc")]
    [StringLength(14)]
    [Unicode(false)]
    public string? EnCedRuc { get; set; }

    [Column("en_pasaporte")]
    [StringLength(20)]
    [Unicode(false)]
    public string? EnPasaporte { get; set; }

    [Column("en_telefono")]
    [StringLength(150)]
    [Unicode(false)]
    public string? EnTelefono { get; set; }

    [Column("en_otros_telf")]
    [StringLength(150)]
    [Unicode(false)]
    public string? EnOtrosTelf { get; set; }

    [Column("en_ciudad")]
    public short? EnCiudad { get; set; }

    [Column("en_direccion")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnDireccion { get; set; }

    [Column("en_referencia")]
    [StringLength(60)]
    [Unicode(false)]
    public string? EnReferencia { get; set; }

    [Column("en_casilla")]
    [StringLength(24)]
    [Unicode(false)]
    public string? EnCasilla { get; set; }

    [Column("en_pais")]
    public short? EnPais { get; set; }

    [Column("en_actividad")]
    [StringLength(60)]
    [Unicode(false)]
    public string? EnActividad { get; set; }

    [Column("en_mala_referencia")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnMalaReferencia { get; set; }

    [Column("en_comentario")]
    [StringLength(254)]
    [Unicode(false)]
    public string? EnComentario { get; set; }

    [Column("en_cont_malas")]
    public short? EnContMalas { get; set; }

    [Column("en_nomlar")]
    [StringLength(80)]
    [Unicode(false)]
    public string? EnNomlar { get; set; }

    [Column("en_fecha_crea", TypeName = "datetime")]
    public DateTime? EnFechaCrea { get; set; }

    [Column("en_fecha_mod", TypeName = "datetime")]
    public DateTime? EnFechaMod { get; set; }

    [Column("en_ubicacion")]
    public short? EnUbicacion { get; set; }

    [Column("en_credito")]
    public short? EnCredito { get; set; }

    [Column("en_cupo")]
    public double? EnCupo { get; set; }

    [Column("en_vendedor")]
    public int? EnVendedor { get; set; }

    [Column("en_replegal")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnReplegal { get; set; }

    [Column("en_credito_auto")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnCreditoAuto { get; set; }

    [Column("en_clasificacion")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnClasificacion { get; set; }

    [Column("en_estado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnEstado { get; set; }

    [Column("en_legalruc")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnLegalruc { get; set; }

    [Column("en_namecomer")]
    [StringLength(125)]
    [Unicode(false)]
    public string? EnNamecomer { get; set; }

    [Column("en_categoria")]
    public int? EnCategoria { get; set; }

    [Column("en_clasific")]
    public int? EnClasific { get; set; }

    [Column("en_division")]
    public byte? EnDivision { get; set; }

    [Column("en_zona")]
    public byte? EnZona { get; set; }

    [Column("en_ruta")]
    public byte? EnRuta { get; set; }

    [Column("en_email")]
    [StringLength(30)]
    [Unicode(false)]
    public string? EnEmail { get; set; }

    [Column("en_direc_email")]
    [StringLength(125)]
    [Unicode(false)]
    public string? EnDirecEmail { get; set; }

    [Column("en_www")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnWww { get; set; }

    [Column("en_contacto1")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnContacto1 { get; set; }

    [Column("en_telfcontacto1")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnTelfcontacto1 { get; set; }

    [Column("en_cargocontacto1")]
    [StringLength(2)]
    [Unicode(false)]
    public string? EnCargocontacto1 { get; set; }

    [Column("en_contacto2")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnContacto2 { get; set; }

    [Column("en_telfcontacto2")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnTelfcontacto2 { get; set; }

    [Column("en_cargocontacto2")]
    [StringLength(2)]
    [Unicode(false)]
    public string? EnCargocontacto2 { get; set; }

    [Column("en_contacto3")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnContacto3 { get; set; }

    [Column("en_telfcontacto3")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnTelfcontacto3 { get; set; }

    [Column("en_cargocontacto3")]
    [StringLength(2)]
    [Unicode(false)]
    public string? EnCargocontacto3 { get; set; }

    [Column("en_contacto4")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnContacto4 { get; set; }

    [Column("en_telfcontacto4")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnTelfcontacto4 { get; set; }

    [Column("en_cargocontacto4")]
    [StringLength(2)]
    [Unicode(false)]
    public string? EnCargocontacto4 { get; set; }

    [Column("en_asociaciones1")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnAsociaciones1 { get; set; }

    [Column("en_cedrucasociaciones1")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnCedrucasociaciones1 { get; set; }

    [Column("en_asociaciones2")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnAsociaciones2 { get; set; }

    [Column("en_cedrucasociaciones2")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnCedrucasociaciones2 { get; set; }

    [Column("en_asociaciones3")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnAsociaciones3 { get; set; }

    [Column("en_cedrucasociaciones3")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnCedrucasociaciones3 { get; set; }

    [Column("en_asociaciones4")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnAsociaciones4 { get; set; }

    [Column("en_cedrucasociaciones4")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnCedrucasociaciones4 { get; set; }

    [Column("en_num_visita")]
    public int? EnNumVisita { get; set; }

    [Column("en_comentario_saldo")]
    [StringLength(255)]
    [Unicode(false)]
    public string? EnComentarioSaldo { get; set; }

    [Column("en_tipop")]
    [StringLength(12)]
    [Unicode(false)]
    public string? EnTipop { get; set; }

    [Column("en_fax")]
    [StringLength(70)]
    [Unicode(false)]
    public string? EnFax { get; set; }

    [Column("en_tipop1")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnTipop1 { get; set; }

    [Column("en_tipop2")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnTipop2 { get; set; }

    [Column("en_tipop3")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnTipop3 { get; set; }

    [Column("en_tipop4")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnTipop4 { get; set; }

    [Column("en_coautcom")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EnCoautcom { get; set; }

    [Column("en_conumaut")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EnConumaut { get; set; }

    [Column("en_conumser")]
    [StringLength(3)]
    [Unicode(false)]
    public string? EnConumser { get; set; }

    [Column("en_conumcom")]
    [StringLength(12)]
    [Unicode(false)]
    public string? EnConumcom { get; set; }

    [Column("en_cofecval", TypeName = "datetime")]
    public DateTime? EnCofecval { get; set; }

    [Column("en_auto_fac")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnAutoFac { get; set; }

    [Column("en_usuario_auto_fac")]
    [StringLength(30)]
    [Unicode(false)]
    public string? EnUsuarioAutoFac { get; set; }

    [Column("en_credito_may_auto")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnCreditoMayAuto { get; set; }

    [Column("en_credito_m")]
    public short? EnCreditoM { get; set; }

    [Column("en_tipoproveedor")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnTipoproveedor { get; set; }

    [Column("en_suspendido")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnSuspendido { get; set; }

    [Column("en_tipo_grupo")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnTipoGrupo { get; set; }

    [Column("en_nuevos_grupos")]
    [StringLength(30)]
    [Unicode(false)]
    public string? EnNuevosGrupos { get; set; }

    [Column("en_autorizado_cheque")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnAutorizadoCheque { get; set; }

    [Column("en_razon_social")]
    [StringLength(255)]
    [Unicode(false)]
    public string? EnRazonSocial { get; set; }

    [Column("en_cuenta_conta")]
    [StringLength(24)]
    [Unicode(false)]
    public string? EnCuentaConta { get; set; }

    [Column("en_medios_compra")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EnMediosCompra { get; set; }

    [Column("en_tipo_ente")]
    public int? EnTipoEnte { get; set; }

    [Column("en_ocultos")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnOcultos { get; set; }

    [Column("en_desprocedencia")]
    [StringLength(200)]
    [Unicode(false)]
    public string? EnDesprocedencia { get; set; }

    [Column("en_tipo_prov")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnTipoProv { get; set; }

    [Column("en_tipo_cliente")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnTipoCliente { get; set; }

    [Column("en_auditado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnAuditado { get; set; }

    [Column("en_usuario")]
    [StringLength(20)]
    [Unicode(false)]
    public string? EnUsuario { get; set; }

    [Column("en_fecha_mod_user", TypeName = "datetime")]
    public DateTime? EnFechaModUser { get; set; }

    [Column("en_usuario_mod")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EnUsuarioMod { get; set; }

    [Column("en_categoria_cliente_vinces")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnCategoriaClienteVinces { get; set; }

    [Column("en_val_categoria_cliente_vinces")]
    public double? EnValCategoriaClienteVinces { get; set; }

    [Column("env_des_fecha_desde", TypeName = "datetime")]
    public DateTime? EnvDesFechaDesde { get; set; }

    [Column("env_convenio")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnvConvenio { get; set; }

    [Column("env_valor_hasta_dic2010")]
    public double? EnvValorHastaDic2010 { get; set; }

    [Column("env_menos_exoneracion")]
    public double? EnvMenosExoneracion { get; set; }

    [Column("env_menos_50porc")]
    public double? EnvMenos50porc { get; set; }

    [Column("env_cant_mensual")]
    public double? EnvCantMensual { get; set; }

    [Column("env_val_mensual")]
    public double? EnvValMensual { get; set; }

    [Column("env_abono")]
    public double? EnvAbono { get; set; }

    [Column("env_saldo")]
    public double? EnvSaldo { get; set; }

    [Column("env_cant_x_cancelar")]
    public int? EnvCantXCancelar { get; set; }

    [Column("env_fecha_ult_visita", TypeName = "datetime")]
    public DateTime? EnvFechaUltVisita { get; set; }

    [Column("env_num_casa")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EnvNumCasa { get; set; }

    [Column("env_doc1")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnvDoc1 { get; set; }

    [Column("env_doc1_valor")]
    public double? EnvDoc1Valor { get; set; }

    [Column("env_doc1_coment")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnvDoc1Coment { get; set; }

    [Column("env_doc1_abonos")]
    public double? EnvDoc1Abonos { get; set; }

    [Column("env_doc1_saldo")]
    public double? EnvDoc1Saldo { get; set; }

    [Column("env_doc2")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnvDoc2 { get; set; }

    [Column("env_doc2_valor")]
    public double? EnvDoc2Valor { get; set; }

    [Column("env_doc2_coment")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnvDoc2Coment { get; set; }

    [Column("env_doc2_abonos")]
    public double? EnvDoc2Abonos { get; set; }

    [Column("env_doc2_saldo")]
    public double? EnvDoc2Saldo { get; set; }

    [Column("env_doc3")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnvDoc3 { get; set; }

    [Column("env_doc3_valor")]
    public double? EnvDoc3Valor { get; set; }

    [Column("env_doc3_coment")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnvDoc3Coment { get; set; }

    [Column("env_doc3_abonos")]
    public double? EnvDoc3Abonos { get; set; }

    [Column("env_doc3_saldo")]
    public double? EnvDoc3Saldo { get; set; }

    [Column("en_pobreza_ext")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnPobrezaExt { get; set; }

    [Column("en_cod_institucion_financ")]
    [StringLength(20)]
    [Unicode(false)]
    public string? EnCodInstitucionFinanc { get; set; }

    [Column("en_des_institucion_financ")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnDesInstitucionFinanc { get; set; }

    [Column("en_cod_cta_banco")]
    [StringLength(20)]
    [Unicode(false)]
    public string? EnCodCtaBanco { get; set; }

    [Column("en_des_cta_banco")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnDesCtaBanco { get; set; }

    [Column("en_tipo_cta_banco")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnTipoCtaBanco { get; set; }

    [Column("env_val_mensual_resp")]
    public double? EnvValMensualResp { get; set; }

    [Column("env_valor_hasta_dic2010_resp")]
    public double? EnvValorHastaDic2010Resp { get; set; }

    [Column("env_comentario_medicion")]
    [StringLength(250)]
    [Unicode(false)]
    public string? EnvComentarioMedicion { get; set; }

    [Column("env_des_fecha_desde_Abril2013", TypeName = "datetime")]
    public DateTime? EnvDesFechaDesdeAbril2013 { get; set; }

    [Column("env_convenio_Abril2013")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnvConvenioAbril2013 { get; set; }

    [Column("env_valor_hasta_dic2010_Abril2013")]
    public double? EnvValorHastaDic2010Abril2013 { get; set; }

    [Column("env_menos_exoneracion_Abril2013")]
    public double? EnvMenosExoneracionAbril2013 { get; set; }

    [Column("env_menos_50porc_Abril2013")]
    public double? EnvMenos50porcAbril2013 { get; set; }

    [Column("env_cant_mensual_Abril2013")]
    public double? EnvCantMensualAbril2013 { get; set; }

    [Column("env_val_mensual_Abril2013")]
    public double? EnvValMensualAbril2013 { get; set; }

    [Column("env_abono_Abril2013")]
    public double? EnvAbonoAbril2013 { get; set; }

    [Column("env_saldo_Abril2013")]
    public double? EnvSaldoAbril2013 { get; set; }

    [Column("env_cant_x_cancelar_Abril2013")]
    public int? EnvCantXCancelarAbril2013 { get; set; }

    [Column("env_fecha_ult_visita_Abril2013", TypeName = "datetime")]
    public DateTime? EnvFechaUltVisitaAbril2013 { get; set; }

    [Column("env_num_casa_Abril2013")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EnvNumCasaAbril2013 { get; set; }

    [Column("env_doc1_Abril2013")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnvDoc1Abril2013 { get; set; }

    [Column("env_doc1_valor_Abril2013")]
    public double? EnvDoc1ValorAbril2013 { get; set; }

    [Column("env_doc1_coment_Abril2013")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnvDoc1ComentAbril2013 { get; set; }

    [Column("env_doc1_abonos_Abril2013")]
    public double? EnvDoc1AbonosAbril2013 { get; set; }

    [Column("env_doc1_saldo_Abril2013")]
    public double? EnvDoc1SaldoAbril2013 { get; set; }

    [Column("env_doc2_Abril2013")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnvDoc2Abril2013 { get; set; }

    [Column("env_doc2_valor_Abril2013")]
    public double? EnvDoc2ValorAbril2013 { get; set; }

    [Column("env_doc2_coment_Abril2013")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnvDoc2ComentAbril2013 { get; set; }

    [Column("env_doc2_abonos_Abril2013")]
    public double? EnvDoc2AbonosAbril2013 { get; set; }

    [Column("env_doc2_saldo_Abril2013")]
    public double? EnvDoc2SaldoAbril2013 { get; set; }

    [Column("env_doc3_Abril2013")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnvDoc3Abril2013 { get; set; }

    [Column("env_doc3_valor_Abril2013")]
    public double? EnvDoc3ValorAbril2013 { get; set; }

    [Column("env_doc3_coment_Abril2013")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnvDoc3ComentAbril2013 { get; set; }

    [Column("env_doc3_abonos_Abril2013")]
    public double? EnvDoc3AbonosAbril2013 { get; set; }

    [Column("env_doc3_saldo_Abril2013")]
    public double? EnvDoc3SaldoAbril2013 { get; set; }

    [Column("en_pobreza_ext_Abril2013")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnPobrezaExtAbril2013 { get; set; }

    [Column("en_cod_institucion_financ_Abril2013")]
    [StringLength(20)]
    [Unicode(false)]
    public string? EnCodInstitucionFinancAbril2013 { get; set; }

    [Column("en_des_institucion_financ_Abril2013")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnDesInstitucionFinancAbril2013 { get; set; }

    [Column("en_cod_cta_banco_Abril2013")]
    [StringLength(20)]
    [Unicode(false)]
    public string? EnCodCtaBancoAbril2013 { get; set; }

    [Column("en_des_cta_banco_Abril2013")]
    [StringLength(120)]
    [Unicode(false)]
    public string? EnDesCtaBancoAbril2013 { get; set; }

    [Column("en_tipo_cta_banco_Abril2013")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnTipoCtaBancoAbril2013 { get; set; }

    [Column("env_val_mensual_resp_Abril2013")]
    public double? EnvValMensualRespAbril2013 { get; set; }

    [Column("env_valor_hasta_dic2010_resp_Abril2013")]
    public double? EnvValorHastaDic2010RespAbril2013 { get; set; }

    [Column("env_comentario_medicion_Abril2013")]
    [StringLength(250)]
    [Unicode(false)]
    public string? EnvComentarioMedicionAbril2013 { get; set; }

    [Column("en_exterior")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnExterior { get; set; }

    [Column("en_relacionado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnRelacionado { get; set; }

    [Column("en_tipo_cliente1")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EnTipoCliente1 { get; set; }

    [Column("en_estado_actualizado")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EnEstadoActualizado { get; set; }

    [Column("en_cliente_negociacion")]
    public int? EnClienteNegociacion { get; set; }

    [Column("en_factor_comision")]
    public double? EnFactorComision { get; set; }

    [Column("en_correo_electronico")]
    [StringLength(150)]
    [Unicode(false)]
    public string? EnCorreoElectronico { get; set; }
}
