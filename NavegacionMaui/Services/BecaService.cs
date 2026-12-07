using NavegacionMaui.Models;

namespace NavegacionMaui.Services
{
    public class BecaService
    {
        private static BecaService? _instancia;
        public static BecaService Instancia => _instancia ??= new BecaService();

        public List<Convocatoria> Convocatorias { get; private set; } = new();
        public List<CampoCatalogo> CatalogoCampos { get; private set; } = new();
        public List<Solicitud> Solicitudes { get; private set; } = new();
        public Administrador AdminActual { get; private set; }

        private int _consecutivo2026 = 0;

        private BecaService()
        {
            AdminActual = new Administrador
            {
                Id = 1,
                Nombre = "Administrador Mi Beca",
                Correo = "admin@mibeca.gob.mx",
                Contrasena = "123"
            };

            InicializarCatalogo();
            InicializarDatosPrueba();
        }

        private void InicializarCatalogo()
        {
            CatalogoCampos = new List<CampoCatalogo>
            {
                new() { Id = 1, Clave = "nombre", Etiqueta = "Nombre completo", Tipo = TipoCampo.Texto },
                new() { Id = 2, Clave = "fecha_nac", Etiqueta = "Fecha de nacimiento", Tipo = TipoCampo.Fecha },
                new() { Id = 3, Clave = "correo", Etiqueta = "Correo electrónico", Tipo = TipoCampo.Correo },
                new() { Id = 4, Clave = "telefono", Etiqueta = "Teléfono de contacto", Tipo = TipoCampo.Texto },
                new() { Id = 5, Clave = "municipio", Etiqueta = "Municipio de residencia", Tipo = TipoCampo.Seleccion, Opciones = new() { "Cajeme", "Hermosillo", "Navojoa", "Guaymas", "Nogales" } },
                new() { Id = 6, Clave = "nivel", Etiqueta = "Nivel educativo", Tipo = TipoCampo.Seleccion, Opciones = new() { "Preparatoria", "Universidad / TSU", "Ingeniería / Licenciatura", "Posgrado" } },
                new() { Id = 7, Clave = "doc_identificacion", Etiqueta = "Identificación o Constancia (PDF máx. 4 MB)", Tipo = TipoCampo.ArchivoPdf },
                new() { Id = 8, Clave = "doc_comprobante", Etiqueta = "Comprobante de domicilio (PDF máx. 4 MB)", Tipo = TipoCampo.ArchivoPdf }
            };
        }

        private void InicializarDatosPrueba()
        {
            var conv1 = new Convocatoria
            {
                Id = 1,
                Folio = GenerarFolio(2026),
                Anio = 2026,
                Consecutivo = 1,
                Titulo = "Beca Impulso Digital",
                Area = "Tecnología",
                Monto = "5000 pesos",
                TipoApoyo = "Beca económica",
                Descripcion = "Apoyo económico dirigido a estudiantes de áreas tecnológicas y desarrollo de software.",
                Objetivos = "Fomentar la permanencia escolar y el acceso a herramientas digitales.",
                Requisitos = "Promedio mínimo de 8.5 y estar inscrito en el periodo actual.",
                Documentacion = "Constancia de estudios vigente en formato PDF.",
                Indicaciones = "Completa las 3 etapas del formulario y adjunta tu archivo menor a 4 MB.",
                FechaApertura = DateTime.Now.AddDays(-10),
                FechaCierre = DateTime.Now.AddDays(30),
                Estado = EstadoConvocatoria.Publicada,
                FormularioConfigurado = new Formulario
                {
                    Id = 1,
                    Campos = new List<CampoFormulario>
                    {
                        new() { Id = 1, CampoBase = CatalogoCampos[0], Etapa = 1, Orden = 1, Obligatorio = true },
                        new() { Id = 2, CampoBase = CatalogoCampos[2], Etapa = 1, Orden = 2, Obligatorio = true },
                        new() { Id = 3, CampoBase = CatalogoCampos[4], Etapa = 1, Orden = 3, Obligatorio = true },
                        new() { Id = 4, CampoBase = CatalogoCampos[5], Etapa = 2, Orden = 4, Obligatorio = true },
                        new() { Id = 5, CampoBase = CatalogoCampos[6], Etapa = 2, Orden = 5, Obligatorio = true }
                    }
                },
                Avisos = new List<Aviso>
                {
                    new() { Id = 1, ConvocatoriaId = 1, Titulo = "Ampliación de recepción", Contenido = "Recuerden subir sus constancias legibles en formato PDF.", FechaPublicacion = DateTime.Now.AddDays(-2) }
                }
            };

            var conv2 = new Convocatoria
            {
                Id = 2,
                Folio = GenerarFolio(2026),
                Anio = 2026,
                Consecutivo = 2,
                Titulo = "Liderazgo y Comunidad",
                Area = "Desarrollo personal",
                Monto = "2500 pesos",
                TipoApoyo = "Beca económica",
                Descripcion = "Estímulo para estudiantes que participan en proyectos sociales y comunitarios.",
                Objetivos = "Reconocer e impulsar iniciativas estudiantiles con impacto social.",
                Requisitos = "Carta de exposición de motivos y comprobante de inscripción.",
                Documentacion = "Identificación oficial o credencial escolar en PDF.",
                Indicaciones = "Revisa tus datos antes de enviar tu solicitud.",
                FechaApertura = DateTime.Now.AddDays(-5),
                FechaCierre = DateTime.Now.AddDays(20),
                Estado = EstadoConvocatoria.Publicada,
                FormularioConfigurado = new Formulario
                {
                    Id = 2,
                    Campos = new List<CampoFormulario>
                    {
                        new() { Id = 6, CampoBase = CatalogoCampos[0], Etapa = 1, Orden = 1, Obligatorio = true },
                        new() { Id = 7, CampoBase = CatalogoCampos[2], Etapa = 1, Orden = 2, Obligatorio = true },
                        new() { Id = 8, CampoBase = CatalogoCampos[3], Etapa = 1, Orden = 3, Obligatorio = false },
                        new() { Id = 9, CampoBase = CatalogoCampos[6], Etapa = 2, Orden = 4, Obligatorio = true }
                    }
                }
            };

            Convocatorias.Add(conv1);
            Convocatorias.Add(conv2);
        }

        public string GenerarFolio(int anio)
        {
            if (anio == 2026) _consecutivo2026++;
            return $"CONV-{anio}-{_consecutivo2026:D3}";
        }

        public bool ValidarLogin(string correo, string contrasena)
        {
            return correo.Trim().Equals(AdminActual.Correo, StringComparison.OrdinalIgnoreCase)
                   && contrasena == AdminActual.Contrasena;
        }

        public bool TieneSolicitudes(int convocatoriaId)
        {
            return Solicitudes.Any(s => s.ConvocatoriaId == convocatoriaId);
        }

        public bool YaEstaInscrito(int convocatoriaId, string correo)
        {
            return Solicitudes.Any(s => s.ConvocatoriaId == convocatoriaId &&
                                        s.CorreoParticipante.Equals(correo.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public (bool exito, string mensaje) PublicarConvocatoria(Convocatoria conv)
        {
            if (conv.FormularioConfigurado == null || !conv.FormularioConfigurado.EstaConfigurado)
                return (false, "No puedes publicar la convocatoria sin configurar su formulario (mínimo 1 campo, máximo 7).");

            conv.Estado = EstadoConvocatoria.Publicada;
            return (true, "Convocatoria publicada correctamente.");
        }
    }
}