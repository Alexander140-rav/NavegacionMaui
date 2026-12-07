using System.Text.Json;
using NavegacionMaui.Models;
using SQLite;

namespace NavegacionMaui.Services;

[Table("Usuarios")]
public class UsuarioEntity
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Rol { get; set; } = "Usuario"; // "Admin" o "Usuario"
}

[Table("Convocatorias")]
public class ConvocatoriaEntity
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string DataJson { get; set; } = string.Empty;
}

[Table("Solicitudes")]
public class SolicitudEntity
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public int ConvocatoriaId { get; set; }
    public string CorreoParticipante { get; set; } = string.Empty;
    public string DataJson { get; set; } = string.Empty;
}

public class BecaService
{
    private static BecaService? _instancia;
    public static BecaService Instancia => _instancia ??= new BecaService();

    private readonly SQLiteConnection _db;

    public UsuarioEntity? UsuarioActual { get; private set; }
    public List<Convocatoria> Convocatorias { get; private set; } = new();
    public List<Solicitud> Solicitudes { get; private set; } = new();
    public List<CampoCatalogo> CatalogoCampos { get; private set; } = new();

    private BecaService()
    {
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "mibeca.db3");
        _db = new SQLiteConnection(dbPath);
        _db.CreateTable<UsuarioEntity>();
        _db.CreateTable<ConvocatoriaEntity>();
        _db.CreateTable<SolicitudEntity>();

        SembrarUsuariosIniciales();
        InicializarCatalogo();
        CargarDesdeSqlite();
    }

    // --- GESTIÓN DE USUARIOS ILIMITADOS ---

    private void SembrarUsuariosIniciales()
    {
        if (_db.Table<UsuarioEntity>().Count() == 0)
        {
            _db.Insert(new UsuarioEntity
            {
                Nombre = "Administrador General",
                Correo = "admin@mibeca.gob.mx",
                Password = "123",
                Rol = "Admin"
            });

            _db.Insert(new UsuarioEntity
            {
                Nombre = "Estudiante Demo",
                Correo = "alumno@mibeca.gob.mx",
                Password = "123",
                Rol = "Usuario"
            });
        }
    }

    public UsuarioEntity? IniciarSesion(string correo, string password)
    {
        string correoLimpio = correo.Trim().ToLower();
        var user = _db.Table<UsuarioEntity>()
            .FirstOrDefault(u => u.Correo.ToLower() == correoLimpio && u.Password == password);

        UsuarioActual = user;
        return user;
    }

    public void CerrarSesion() => UsuarioActual = null;

    public (bool Exito, string Mensaje) RegistrarUsuario(string nombre, string correo, string password, string rol)
    {
        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(password))
            return (false, "Completa todos los campos para registrar la cuenta.");

        string correoLimpio = correo.Trim().ToLower();
        bool existe = _db.Table<UsuarioEntity>().Any(u => u.Correo.ToLower() == correoLimpio);
        if (existe)
            return (false, "Ya existe una cuenta registrada con ese correo.");

        _db.Insert(new UsuarioEntity
        {
            Nombre = nombre.Trim(),
            Correo = correoLimpio,
            Password = password,
            Rol = rol == "Admin" ? "Admin" : "Usuario"
        });

        return (true, "Cuenta registrada correctamente en SQLite.");
    }

    // --- CATÁLOGO Y REGLAS DE NEGOCIO ---

    private void InicializarCatalogo()
    {
        CatalogoCampos = new List<CampoCatalogo>
        {
            new() { Id = 1, Clave = "nombre", Etiqueta = "Nombre completo", Tipo = TipoCampo.Texto },
            new() { Id = 2, Clave = "correo", Etiqueta = "Correo electrónico", Tipo = TipoCampo.Correo },
            new() { Id = 3, Clave = "fecha_nac", Etiqueta = "Fecha de nacimiento", Tipo = TipoCampo.Fecha },
            new() { Id = 4, Clave = "curp", Etiqueta = "CURP", Tipo = TipoCampo.Texto },
            new() { Id = 5, Clave = "nivel", Etiqueta = "Nivel educativo", Tipo = TipoCampo.Seleccion, Opciones = new List<string> { "Preparatoria", "Universidad", "Posgrado" } },
            new() { Id = 6, Clave = "promedio", Etiqueta = "Promedio general", Tipo = TipoCampo.Texto },
            new() { Id = 7, Clave = "comprobante_estudios", Etiqueta = "Comprobante de estudios (PDF)", Tipo = TipoCampo.ArchivoPdf },
            new() { Id = 8, Clave = "identificacion", Etiqueta = "Identificación oficial (PDF)", Tipo = TipoCampo.ArchivoPdf }
        };
    }

    public string GenerarFolio(int anio)
    {
        int siguiente = Convocatorias.Count(c => c.Anio == anio) + 1;
        return $"BEC-{anio}-{siguiente:D2}";
    }

    public (bool Exito, string Mensaje) PublicarConvocatoria(Convocatoria conv)
    {
        if (conv.FormularioConfigurado == null || conv.FormularioConfigurado.Campos.Count == 0)
            return (false, "Configura al menos 1 campo en el formulario antes de publicar.");

        conv.Estado = EstadoConvocatoria.Publicada;
        GuardarConvocatoria(conv);
        return (true, "La convocatoria ahora es pública y visible para los aspirantes.");
    }

    public bool TieneSolicitudes(int convocatoriaId)
    {
        return _db.Table<SolicitudEntity>().Any(s => s.ConvocatoriaId == convocatoriaId);
    }

    public bool YaEstaInscrito(int convocatoriaId, string correo)
    {
        return _db.Table<SolicitudEntity>()
            .Any(s => s.ConvocatoriaId == convocatoriaId &&
                      s.CorreoParticipante.ToLower() == correo.Trim().ToLower());
    }

    // --- PERSISTENCIA SQLITE ---

    public void CargarDesdeSqlite()
    {
        var convEntities = _db.Table<ConvocatoriaEntity>().ToList();
        if (convEntities.Count == 0)
        {
            SembrarConvocatoriasIniciales();
            convEntities = _db.Table<ConvocatoriaEntity>().ToList();
        }

        Convocatorias = convEntities
            .Select(e =>
            {
                var c = JsonSerializer.Deserialize<Convocatoria>(e.DataJson) ?? new Convocatoria();
                c.Id = e.Id;
                return c;
            })
            .ToList();

        Solicitudes = _db.Table<SolicitudEntity>()
            .ToList()
            .Select(e =>
            {
                var s = JsonSerializer.Deserialize<Solicitud>(e.DataJson) ?? new Solicitud();
                s.Id = e.Id;
                return s;
            })
            .ToList();
    }

    private void SembrarConvocatoriasIniciales()
    {
        var beca1 = new Convocatoria
        {
            Folio = "BEC-2026-01",
            Anio = 2026,
            Consecutivo = 1,
            Titulo = "Beca de Excelencia Académica",
            Area = "Académica",
            Monto = "$3,500 MXN / mes",
            TipoApoyo = "Beca económica",
            Descripcion = "Apoyo económico mensual para estudiantes con promedio mínimo de 9.0.",
            Objetivos = "Reconocer y respaldar el desempeño académico sobresaliente.",
            Requisitos = "Ser estudiante activo con promedio general mínimo de 9.0.",
            Documentacion = "Comprobante de estudios vigente en formato PDF.",
            Indicaciones = "Completa tus datos personales y adjunta tu comprobante.",
            FechaApertura = DateTime.Now,
            FechaCierre = DateTime.Now.AddDays(45),
            Estado = EstadoConvocatoria.Publicada,
            FormularioConfigurado = new Formulario
            {
                Id = 1,
                Campos = new List<CampoFormulario>
                {
                    new() { Id = 1, CampoBase = CatalogoCampos[0], Etapa = 1, Orden = 1, Obligatorio = true },
                    new() { Id = 2, CampoBase = CatalogoCampos[1], Etapa = 1, Orden = 2, Obligatorio = true },
                    new() { Id = 3, CampoBase = CatalogoCampos[2], Etapa = 1, Orden = 3, Obligatorio = true },
                    new() { Id = 4, CampoBase = CatalogoCampos[4], Etapa = 2, Orden = 1, Obligatorio = true },
                    new() { Id = 5, CampoBase = CatalogoCampos[5], Etapa = 2, Orden = 2, Obligatorio = true },
                    new() { Id = 6, CampoBase = CatalogoCampos[6], Etapa = 2, Orden = 3, Obligatorio = true }
                }
            }
        };

        GuardarConvocatoria(beca1);
    }

    public void GuardarConvocatoria(Convocatoria convocatoria)
    {
        var entity = new ConvocatoriaEntity
        {
            Id = convocatoria.Id,
            Folio = convocatoria.Folio,
            Titulo = convocatoria.Titulo,
            DataJson = JsonSerializer.Serialize(convocatoria)
        };

        if (convocatoria.Id == 0)
        {
            _db.Insert(entity);
            convocatoria.Id = entity.Id;
            entity.DataJson = JsonSerializer.Serialize(convocatoria);
            _db.Update(entity);
        }
        else
        {
            _db.Update(entity);
        }

        CargarDesdeSqlite();
    }

    public void AgregarSolicitud(Solicitud solicitud)
    {
        var entity = new SolicitudEntity
        {
            ConvocatoriaId = solicitud.ConvocatoriaId,
            CorreoParticipante = solicitud.CorreoParticipante,
            DataJson = JsonSerializer.Serialize(solicitud)
        };

        _db.Insert(entity);
        solicitud.Id = entity.Id;
        entity.DataJson = JsonSerializer.Serialize(solicitud);
        _db.Update(entity);

        CargarDesdeSqlite();
    }
}