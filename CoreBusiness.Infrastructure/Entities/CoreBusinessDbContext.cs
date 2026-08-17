using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CoreBusiness.Infrastructure.Entities;

public partial class CoreBusinessDbContext : DbContext
{
    public CoreBusinessDbContext()
    {
    }

    public CoreBusinessDbContext(DbContextOptions<CoreBusinessDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<EmFechaAfil> EmFechaAfils { get; set; }

    public virtual DbSet<EmFechaSal> EmFechaSals { get; set; }

    public virtual DbSet<PermisosTransaccion> PermisosTransaccions { get; set; }

    public virtual DbSet<Provee> Provees { get; set; }

    public virtual DbSet<SiActEnte> SiActEntes { get; set; }

    public virtual DbSet<SiAgendum> SiAgenda { get; set; }

    public virtual DbSet<SiAsociacione> SiAsociaciones { get; set; }

    public virtual DbSet<SiAudSri> SiAudSris { get; set; }

    public virtual DbSet<SiAudSriC> SiAudSriCs { get; set; }

    public virtual DbSet<SiAutorizacione> SiAutorizaciones { get; set; }

    public virtual DbSet<SiBanco> SiBancos { get; set; }

    public virtual DbSet<SiBancosSip> SiBancosSips { get; set; }

    public virtual DbSet<SiBodega> SiBodegas { get; set; }

    public virtual DbSet<SiCalculo> SiCalculos { get; set; }

    public virtual DbSet<SiCalendario> SiCalendarios { get; set; }

    public virtual DbSet<SiCalendarioR> SiCalendarioRs { get; set; }

    public virtual DbSet<SiCamione> SiCamiones { get; set; }

    public virtual DbSet<SiCatalogo> SiCatalogos { get; set; }

    public virtual DbSet<SiCatalogo1> SiCatalogo1s { get; set; }

    public virtual DbSet<SiCatalogo2> SiCatalogo2s { get; set; }

    public virtual DbSet<SiCatalogo3> SiCatalogo3s { get; set; }

    public virtual DbSet<SiCatalogo4> SiCatalogo4s { get; set; }

    public virtual DbSet<SiChofere> SiChoferes { get; set; }

    public virtual DbSet<SiCiudad> SiCiudads { get; set; }

    public virtual DbSet<SiCodAutorizacione> SiCodAutorizaciones { get; set; }

    public virtual DbSet<SiCompania> SiCompanias { get; set; }

    public virtual DbSet<SiComputadora> SiComputadoras { get; set; }

    public virtual DbSet<SiContacto> SiContactos { get; set; }

    public virtual DbSet<SiCotizacione> SiCotizaciones { get; set; }

    public virtual DbSet<SiCtrpedido> SiCtrpedidos { get; set; }

    public virtual DbSet<SiDiasFeriado> SiDiasFeriados { get; set; }

    public virtual DbSet<SiDivisione> SiDivisiones { get; set; }

    public virtual DbSet<SiEmpleado> SiEmpleados { get; set; }

    public virtual DbSet<SiEnte> SiEntes { get; set; }

    public virtual DbSet<SiEquivalencia> SiEquivalencias { get; set; }

    public virtual DbSet<SiErrore> SiErrores { get; set; }

    public virtual DbSet<SiEstadosCal> SiEstadosCals { get; set; }

    public virtual DbSet<SiFilial> SiFilials { get; set; }

    public virtual DbSet<SiFormasPago> SiFormasPagos { get; set; }

    public virtual DbSet<SiFuerzaVenta> SiFuerzaVentas { get; set; }

    public virtual DbSet<SiGrupoCiudade> SiGrupoCiudades { get; set; }

    public virtual DbSet<SiGrupoCiudadesHistorica> SiGrupoCiudadesHistoricas { get; set; }

    public virtual DbSet<SiGrupoProvEsp> SiGrupoProvEsps { get; set; }

    public virtual DbSet<SiGrupoProvEspHistorica> SiGrupoProvEspHistoricas { get; set; }

    public virtual DbSet<SiListado> SiListados { get; set; }

    public virtual DbSet<SiLogin> SiLogins { get; set; }

    public virtual DbSet<SiMensaje> SiMensajes { get; set; }

    public virtual DbSet<SiMenu> SiMenus { get; set; }

    public virtual DbSet<SiMonedap> SiMonedaps { get; set; }

    public virtual DbSet<SiMonedum> SiMoneda { get; set; }

    public virtual DbSet<SiNemonico> SiNemonicos { get; set; }

    public virtual DbSet<SiOficiale> SiOficiales { get; set; }

    public virtual DbSet<SiOficina> SiOficinas { get; set; }

    public virtual DbSet<SiPagosSip> SiPagosSips { get; set; }

    public virtual DbSet<SiPai> SiPais { get; set; }

    public virtual DbSet<SiParametro> SiParametros { get; set; }

    public virtual DbSet<SiPermisosMenu> SiPermisosMenus { get; set; }

    public virtual DbSet<SiPermisosPrograma> SiPermisosProgramas { get; set; }

    public virtual DbSet<SiPersona> SiPersonas { get; set; }

    public virtual DbSet<SiPrecioSector> SiPrecioSectors { get; set; }

    public virtual DbSet<SiProRol> SiProRols { get; set; }

    public virtual DbSet<SiProTransaccion> SiProTransaccions { get; set; }

    public virtual DbSet<SiProcedencia> SiProcedencias { get; set; }

    public virtual DbSet<SiProcedure> SiProcedures { get; set; }

    public virtual DbSet<SiProducto> SiProductos { get; set; }

    public virtual DbSet<SiProfile> SiProfiles { get; set; }

    public virtual DbSet<SiPrograma> SiProgramas { get; set; }

    public virtual DbSet<SiProvincium> SiProvincia { get; set; }

    public virtual DbSet<SiRecicladore> SiRecicladores { get; set; }

    public virtual DbSet<SiRol> SiRols { get; set; }

    public virtual DbSet<SiSecFactura> SiSecFacturas { get; set; }

    public virtual DbSet<SiSector> SiSectors { get; set; }

    public virtual DbSet<SiSectorCategoriaVince> SiSectorCategoriaVinces { get; set; }

    public virtual DbSet<SiSeqno> SiSeqnos { get; set; }

    public virtual DbSet<SiSistema> SiSistemas { get; set; }

    public virtual DbSet<SiSri> SiSris { get; set; }

    public virtual DbSet<SiSubDivisione> SiSubDivisiones { get; set; }

    public virtual DbSet<SiTabla> SiTablas { get; set; }

    public virtual DbSet<SiTarjCredito> SiTarjCreditos { get; set; }

    public virtual DbSet<SiTrAutorizadum> SiTrAutorizada { get; set; }

    public virtual DbSet<SiTransaccion> SiTransaccions { get; set; }

    public virtual DbSet<SiTransporte> SiTransportes { get; set; }

    public virtual DbSet<SiUbicacion> SiUbicacions { get; set; }

    public virtual DbSet<SiUbicacionCom> SiUbicacionComs { get; set; }

    public virtual DbSet<SiUnidade> SiUnidades { get; set; }

    public virtual DbSet<SiUsermod> SiUsermods { get; set; }

    public virtual DbSet<SiUsuario> SiUsuarios { get; set; }

    public virtual DbSet<SiUsuarioAut> SiUsuarioAuts { get; set; }

    public virtual DbSet<SiUsuarioRol> SiUsuarioRols { get; set; }

    public virtual DbSet<SiUsuariosNew> SiUsuariosNews { get; set; }

    public virtual DbSet<SiVendedore> SiVendedores { get; set; }

    public virtual DbSet<SiaHistAudsy> SiaHistAudsys { get; set; }

    public virtual DbSet<TablaAyudaFecha> TablaAyudaFechas { get; set; }

    public virtual DbSet<TempSaldoCartera> TempSaldoCarteras { get; set; }

    public virtual DbSet<VeDetRecep> VeDetReceps { get; set; }

    public virtual DbSet<VeDetRecepcione> VeDetRecepciones { get; set; }

    public virtual DbSet<VeRecep> VeReceps { get; set; }

    public virtual DbSet<VeRecepcione> VeRecepciones { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-BCHD033;Database=SIAI;User Id=sa;Password=RominaIvanna0610;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PermisosTransaccion>(entity =>
        {
            entity.HasIndex(e => new { e.Filial, e.Oficina, e.Tr, e.Tipo, e.Usuario }, "IX_Permisos_Transaccion")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiActEnte>(entity =>
        {
            entity.Property(e => e.EstadoCivil).IsFixedLength();
            entity.Property(e => e.Sexo).IsFixedLength();
            entity.Property(e => e.Subtipo).IsFixedLength();
        });

        modelBuilder.Entity<SiAgendum>(entity =>
        {
            entity.HasIndex(e => new { e.AgFilial, e.AgOficina, e.AgEnte, e.AgEnte1 }, "Key_si_agenda")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiAsociacione>(entity =>
        {
            entity.HasIndex(e => new { e.AsEnte, e.AsSec }, "key_ve_asociaciones")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiAudSri>(entity =>
        {
            entity.HasIndex(e => new { e.AuFilial, e.AuOficina, e.AuSecuencial }, "Key_si_aud_sri")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiAudSriC>(entity =>
        {
            entity.HasIndex(e => new { e.AuFilial, e.AuOficina, e.AuSecuencial }, "Key_si_aud_sri_c")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiAutorizacione>(entity =>
        {
            entity.HasIndex(e => new { e.AuUsuario, e.AuProducto, e.AuTrn }, "key_si_autorizaciones")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.AuEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiBanco>(entity =>
        {
            entity.HasIndex(e => new { e.BaFilial, e.BaOficina, e.BaCodbanco }, "key_si_bancos")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiBancosSip>(entity =>
        {
            entity.HasIndex(e => e.SipCodBanco, "PK_si_bancos_sip")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiBodega>(entity =>
        {
            entity.HasIndex(e => e.BoCodigo, "key_si_bodega")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiCalculo>(entity =>
        {
            entity.HasIndex(e => new { e.CaFilial, e.CaOficina, e.CaFecha }, "key_si_calculos")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiCalendario>(entity =>
        {
            entity.HasIndex(e => new { e.CaFilial, e.CaOficina, e.CaFecha }, "key_si_calendario")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiCalendarioR>(entity =>
        {
            entity.HasIndex(e => new { e.CaFilial, e.CaOficina, e.CaFecha }, "key_si_calendarioR")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiCamione>(entity =>
        {
            entity.HasIndex(e => new { e.CamFilial, e.CamOficina, e.CamCodcamion }, "key_si_camiones")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiCatalogo>(entity =>
        {
            entity.HasIndex(e => new { e.CaFilial, e.CaOficina, e.CaTabla, e.CaCodigo }, "key_si_catalogo")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.CaEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiCatalogo1>(entity =>
        {
            entity.HasIndex(e => new { e.Ca1Filial, e.Ca1Oficina, e.Ca1Tabla, e.Ca1Codigo }, "key_si_catalogo1")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.Ca1Estado).IsFixedLength();
        });

        modelBuilder.Entity<SiCatalogo2>(entity =>
        {
            entity.HasIndex(e => new { e.Ca2Filial, e.Ca2Oficina, e.Ca2Tabla, e.Ca2Codigo }, "key_si_catalogo2")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.Ca2Estado).IsFixedLength();
        });

        modelBuilder.Entity<SiCatalogo3>(entity =>
        {
            entity.HasIndex(e => new { e.Ca3Filial, e.Ca3Oficina, e.Ca3Codigo }, "IX_si_catalogo3")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiCatalogo4>(entity =>
        {
            entity.HasIndex(e => new { e.Ca4Filial, e.Ca4Oficina, e.Ca4Codigo }, "PK_si_catalogo4")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiChofere>(entity =>
        {
            entity.HasIndex(e => new { e.ChoFilial, e.ChoOficina, e.ChoCodchofer }, "key_si_choferes")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiCiudad>(entity =>
        {
            entity.HasIndex(e => e.CiCiudad, "key_si_ciudad")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.CiEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiCodAutorizacione>(entity =>
        {
            entity.HasIndex(e => e.AuCodigo, "IX_si_cod_autorizaciones")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiCompania>(entity =>
        {
            entity.Property(e => e.CiaId).ValueGeneratedNever();
            entity.Property(e => e.CiaEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiContacto>(entity =>
        {
            entity.HasIndex(e => new { e.CnEnte, e.CnSec }, "key_ve_contactos")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiCotizacione>(entity =>
        {
            entity.HasIndex(e => new { e.CzMoneda, e.CzFecha }, "key_si_cotizaciones")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiCtrpedido>(entity =>
        {
            entity.HasIndex(e => e.CtrMotivo, "key_si_ctrpedido")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiDiasFeriado>(entity =>
        {
            entity.HasIndex(e => new { e.DfCiudad, e.DfFecha }, "key_si_dias_feriados")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiEmpleado>(entity =>
        {
            entity.HasIndex(e => new { e.EmFilial, e.EmOficina, e.EmEmpleado }, "Pk_si_empleados")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiEnte>(entity =>
        {
            entity.HasIndex(e => new { e.EnFilial, e.EnOficina, e.EnEnte, e.EnGrupo }, "pk_si_ente")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.EnClasificacion).IsFixedLength();
            entity.Property(e => e.EnCreditoAuto).IsFixedLength();
            entity.Property(e => e.EnEstado).IsFixedLength();
            entity.Property(e => e.EnEstadoCivil).IsFixedLength();
            entity.Property(e => e.EnLegalruc).IsFixedLength();
            entity.Property(e => e.EnMalaReferencia).IsFixedLength();
            entity.Property(e => e.EnSexo).IsFixedLength();
            entity.Property(e => e.EnSubtipo).IsFixedLength();
        });

        modelBuilder.Entity<SiEquivalencia>(entity =>
        {
            entity.HasIndex(e => new { e.EqFilial, e.EqOficina, e.EqCodorigen, e.EqCoddestino }, "key_si_equivalencias")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiErrore>(entity =>
        {
            entity.HasIndex(e => e.Numero, "key_si_errores")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiEstadosCal>(entity =>
        {
            entity.HasIndex(e => new { e.EcFilial, e.EcOficina, e.EcTipo }, "key_si_estados_cal")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiFilial>(entity =>
        {
            entity.Property(e => e.FiEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiGrupoCiudade>(entity =>
        {
            entity.HasKey(e => new { e.GcFilial, e.GcOficina, e.GcCodciudad }).IsClustered(false);

            entity.HasIndex(e => new { e.GcCiudadCabecera, e.GcCodciudad }, "IX_si_grupo_ciudades")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiLogin>(entity =>
        {
            entity.HasIndex(e => new { e.LoLogin, e.LoTerminal }, "Key_si_login").IsClustered();
        });

        modelBuilder.Entity<SiMensaje>(entity =>
        {
            entity.HasIndex(e => new { e.MeFilial, e.MeOficina, e.MeCodMensaje }, "key_si_mensajes")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiMenu>(entity =>
        {
            entity.Property(e => e.MeEstado).IsFixedLength();
            entity.Property(e => e.MeTipo).IsFixedLength();
        });

        modelBuilder.Entity<SiMonedap>(entity =>
        {
            entity.HasIndex(e => e.MoMonedap, "key_si_monedap")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.MoDecimalesp).IsFixedLength();
            entity.Property(e => e.MoEstadop).IsFixedLength();
        });

        modelBuilder.Entity<SiMonedum>(entity =>
        {
            entity.HasIndex(e => e.MoMoneda, "key_si_moneda")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.MoDecimales).IsFixedLength();
            entity.Property(e => e.MoEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiNemonico>(entity =>
        {
            entity.HasIndex(e => e.NeNemonico, "key_si_nemonicos")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiOficina>(entity =>
        {
            entity.Property(e => e.OfEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiPagosSip>(entity =>
        {
            entity.HasIndex(e => e.CodPagoSip, "PK_si_pagos_sip")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiPai>(entity =>
        {
            entity.HasIndex(e => e.PaPais, "key_si_pais")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.PaAbreviatura).IsFixedLength();
            entity.Property(e => e.PaContinente).IsFixedLength();
            entity.Property(e => e.PaEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiParametro>(entity =>
        {
            entity.HasIndex(e => new { e.PaProducto, e.PaNemonico }, "key_si_parametro")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.PaNemonico).IsFixedLength();
            entity.Property(e => e.PaProducto).IsFixedLength();
            entity.Property(e => e.PaTipo).IsFixedLength();
        });

        modelBuilder.Entity<SiPermisosMenu>(entity =>
        {
            entity.Property(e => e.PerMenuEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiPermisosPrograma>(entity =>
        {
            entity.Property(e => e.PerEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiPersona>(entity =>
        {
            entity.Property(e => e.PeId).ValueGeneratedOnAdd();
            entity.Property(e => e.PeEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiPrecioSector>(entity =>
        {
            entity.HasIndex(e => new { e.PsFilial, e.PsOficina, e.PsCodSector }, "PK_si_precio_sector")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiProRol>(entity =>
        {
            entity.HasIndex(e => new { e.PrRol, e.PrProducto, e.PrMoneda }, "key_si_pro_rol")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.PrEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiProTransaccion>(entity =>
        {
            entity.HasIndex(e => new { e.PtProducto, e.PtMoneda, e.PtTransaccion, e.PtProcedure }, "key_si_pro_transaccion")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.PtEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiProcedencia>(entity =>
        {
            entity.HasIndex(e => new { e.PrFilial, e.PrOficina, e.PrCodprocedencia }, "key_si_procedencias")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiProcedure>(entity =>
        {
            entity.HasIndex(e => e.PdProcedure, "key_si_procedure")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.PdEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiProducto>(entity =>
        {
            entity.HasIndex(e => e.PdProducto, "key_si_producto")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.PdAbreviatura).IsFixedLength();
            entity.Property(e => e.PdEstado).IsFixedLength();
            entity.Property(e => e.PdTipo).IsFixedLength();
        });

        modelBuilder.Entity<SiProfile>(entity =>
        {
            entity.Property(e => e.PfCiaId).ValueGeneratedNever();
            entity.Property(e => e.PfAsignaCajero).IsFixedLength();
            entity.Property(e => e.PfVariasFormasPago).IsFixedLength();
        });

        modelBuilder.Entity<SiPrograma>(entity =>
        {
            entity.Property(e => e.ProEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiProvincium>(entity =>
        {
            entity.HasIndex(e => e.PvProvincia, "key_si_provincia")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.PvEstado).IsFixedLength();
            entity.Property(e => e.PvRegionNat).IsFixedLength();
        });

        modelBuilder.Entity<SiRecicladore>(entity =>
        {
            entity.HasIndex(e => new { e.RecFilial, e.RecOficina, e.RecCodreciclador }, "key_si_recicladores")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiRol>(entity =>
        {
            entity.HasIndex(e => new { e.RoFilial, e.RoRol }, "key_si_rol")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.RoEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiSecFactura>(entity =>
        {
            entity.HasIndex(e => new { e.SfFilial, e.SfOficina, e.SfSec }, "key_si_sec_factura")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiSector>(entity =>
        {
            entity.HasIndex(e => e.SeCodigo, "key_si_sector")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiSectorCategoriaVince>(entity =>
        {
            entity.HasIndex(e => new { e.ScvFilial, e.ScvOficina, e.ScvSector, e.ScvDesCategoria, e.ScvCodItem }, "PK_si_sector_categoria_vinces")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiSeqno>(entity =>
        {
            entity.HasIndex(e => new { e.Empresa, e.Oficina, e.Tabla }, "key_si_seqnos")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiSistema>(entity =>
        {
            entity.Property(e => e.SisEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiSri>(entity =>
        {
            entity.HasIndex(e => new { e.SrFilial, e.SrOficina, e.SrProveedor, e.SrNumCompra, e.SrCofecemi, e.SrConumaut, e.SrConumser }, "Key_si_sri")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiTabla>(entity =>
        {
            entity.HasIndex(e => new { e.TaFilial, e.TaOficina, e.TaCodigo }, "key_si_tabla")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiTarjCredito>(entity =>
        {
            entity.HasIndex(e => e.TjCodigo, "Key_si_tarj_credito")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiTrAutorizadum>(entity =>
        {
            entity.HasIndex(e => new { e.TaProducto, e.TaMoneda, e.TaTransaccion, e.TaRol }, "key_si_tr_autorizada")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiTransaccion>(entity =>
        {
            entity.HasIndex(e => e.TnTrnCode, "key_si_transaccion")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiTransporte>(entity =>
        {
            entity.HasIndex(e => new { e.TrpCodtransporte, e.TrpTranspNomlar }, "Key_si_transporte")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiUbicacion>(entity =>
        {
            entity.HasIndex(e => e.UbUbicacion, "key_si_ubicacion")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.UbEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiUbicacionCom>(entity =>
        {
            entity.Property(e => e.UbEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiUnidade>(entity =>
        {
            entity.HasIndex(e => new { e.UnFilial, e.UnOficina, e.UnCodigo }, "key_si_unidades")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<SiUsermod>(entity =>
        {
            entity.HasIndex(e => new { e.UmFilial, e.UmOficina, e.UmModulo, e.UmUsuario }, "Key_si_usermod").IsClustered();
        });

        modelBuilder.Entity<SiUsuario>(entity =>
        {
            entity.HasIndex(e => new { e.UsFilial, e.UsOficina, e.UsLogin }, "key_si_usuario")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.UsEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiUsuarioRol>(entity =>
        {
            entity.HasIndex(e => new { e.UrLogin, e.UrRol }, "key_si_usuario_rol")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.UrEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiUsuariosNew>(entity =>
        {
            entity.Property(e => e.UsEstado).IsFixedLength();
        });

        modelBuilder.Entity<SiVendedore>(entity =>
        {
            entity.Property(e => e.VdEstado).IsFixedLength();
        });

        modelBuilder.Entity<TablaAyudaFecha>(entity =>
        {
            entity.HasIndex(e => e.Fecha, "IX_tabla_ayuda_fecha")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<VeDetRecep>(entity =>
        {
            entity.HasIndex(e => new { e.DrFilial, e.DrOficina, e.DrNumRecep, e.DrBodega, e.DrItem, e.DrCategoria }, "Key_pr_det_recep")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<VeDetRecepcione>(entity =>
        {
            entity.HasIndex(e => new { e.DrFilial, e.DrOficina, e.DrNumRecepcion, e.DrBodega, e.DrItem, e.DrCategoria }, "Key_pr_det_recepcion")
                .IsUnique()
                .IsClustered();
        });

        modelBuilder.Entity<VeRecep>(entity =>
        {
            entity.HasIndex(e => new { e.ReFilial, e.ReOficina, e.ReNumRecep, e.ReFechaRecep, e.ReProveedor, e.ReUbicacion }, "Key_ve_recep")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.ReLiquidacion).IsFixedLength();
            entity.Property(e => e.ReProcesado).IsFixedLength();
        });

        modelBuilder.Entity<VeRecepcione>(entity =>
        {
            entity.HasIndex(e => new { e.ReFilial, e.ReOficina, e.ReNumRecepcion, e.ReFechaRecepcion, e.ReProveedor, e.ReUbicacion }, "Key_ve_recepciones")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.ReLiquidacion).IsFixedLength();
            entity.Property(e => e.ReProcesado).IsFixedLength();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
