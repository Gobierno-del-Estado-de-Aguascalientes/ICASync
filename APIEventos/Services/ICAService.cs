using AngleSharp.Html.Parser;
using APIEventos.Dto;
using ApiICA.Models;
using AppFetchICA.Dto;
using AppFetchICA.Help;
using AppFetchICA.Models;
using System.Net.Http;
using System.Text.Json;

namespace APIEventos.Services
{
    public class ICAService
    {
        private readonly DatabaseService _databaseService;
        private readonly IHtmlParser _sanitizer;

        public ICAService(DatabaseService database, IHtmlParser sanitizer)
        {
            _databaseService = database;
            _sanitizer = sanitizer;

        }

        public async Task<ResponseDto<object>> SyncICAEvents()
        {
            try
            {
                HttpClient client = new HttpClient();
                var dataString = await client.GetStringAsync(new Uri("https://www.viveica.gob.mx/api/activities"));
                var data = JsonSerializer.Deserialize<ResponseICADto>(dataString);
                //obtener solo los tipo eventos
                IEnumerable<EventDto>? events = data?.data?.allActivities?.DistinctBy(e => e._id).Where(e => e.activityType == "Event");



                IEnumerable<CategoryDto>? categories = data?.data?.categories;

                IEnumerable<VenueDto>? venues = data?.data?.availableVenues;

                //LAS PROPIEDADES DE LOS OBJETOS DEBEN ESTAR EN ESTRICTO ORDEN A COMO ESTAN EN LA BASE DE DATOS, PORQUE EL BULK 
                //INGRESA EN EL ORDEN DE LA BASE

                //generar una dt con las categorias para insertar en la base de datos
                var categorySource = categories?.Select(el => new CategoryDBModel
                {
                    nombre = el.name,
                    descripcion = null,
                    imagen = null,
                    activo = true,
                    fecha = el.createdAt,

                });


                var lugaresSource = venues?.Select((ve, index) => new LugaresDBModel
                {

                    subzona = ve.title,
                    latitud = ve.lat.ToString(),
                    longitud = ve.lng.ToString(),
                    zona = ve.title,
                    domicilio = ve.location,
                    lugar = ve.title,
                    numeroFila = index + 1

                });

                var zonasSource = venues?.Select(ve => new ZonasDBModel
                {
                    d_nomzona = ve.title,
                    Domicilio = ve.location,
                    Latitud = ve.lat.ToString(),
                    Longitud = ve.lng.ToString(),

                });

                var subzonasSource = venues?.Select(ve => new SubzonasDBModel
                {
                    d_nomsubzona = ve.title,
                    Latitud = ve.lat.ToString(),
                    Longitud = ve.lng.ToString(),

                });


                var eventSource = events?.Select(ev => new EventDBModel
                {
                    nombre = ev.title,
                    descripcion = _sanitizer.ParseDocument(ev.description).Body.TextContent,
                    costo = ev.prices.First().amount,
                    fecha = ev.eventDate.date,
                    activo = ev.visibility,
                    nombreCategoria = ev.category?.name,
                    nombreLugar = ev.venue.title,
                    urlImageIca = ev.image.First().url

                }).ToList();

                //descargar y transformar las imagenes a base 64
                using var semaforo = new SemaphoreSlim(10);
                var tareas = new List<Task>();

                foreach (var evModel in eventSource)
                {
                    if (string.IsNullOrWhiteSpace(evModel.urlImageIca)) continue;
                    tareas.Add(Task.Run(async () =>
                    {
                        await semaforo.WaitAsync();
                        try
                        {
                            // 1. Descargamos los bytes de la imagen de forma asíncrona
                            HttpClient client = new HttpClient();
                            byte[] imageBytes = await client.GetByteArrayAsync(evModel.urlImageIca);
                            // 2. Convertimos los bytes a una cadena Base64
                            evModel.imagen = $"data:image/jpeg;base64,{Convert.ToBase64String(imageBytes)}";
                        }
                        catch (Exception ex)
                        {
                            // Si una imagen falla (404, timeout, etc.), el flujo no se detiene
                            Console.WriteLine($"Error descargando imagen para {evModel.nombre}: {ex.Message}");
                            evModel.imagen = null;
                        }
                        finally
                        {
                            semaforo.Release();
                        }
                    }));
                }

                await Task.WhenAll(tareas);

                List<HorarioDBModel> horariosSource = new List<HorarioDBModel>();
                foreach (var ev in events)
                {
                    foreach (var date in ev.eventDetails.dates)
                    {
                        horariosSource.Add(new HorarioDBModel
                        {
                            horario = date.date,
                            fecha = ev.eventDate.date,
                            activo = ev.visibility,
                            nombreEvento = ev.title,
                            descripcionCorta = ev.description

                        });
                    }
                }

                var eventosICABitacora = events?.Select(ev => new EventIcaDBModel
                {
                    id_evento_ica = ev._id,
                    nombre = ev.title,
                    tipo_actividad = ev.activityType,
                    precio = ev.prices.First().amount,
                    descripcion = ev.description,
                    autor = ev.author,
                    categoria = ev.category.name,
                    lugar = ev.venue.title,
                    visible = ev.visibility,
                    horario = ev.eventDate.date,
                    fecha_agregado = DateTime.Now,
                    creado_por = ev.createdBy
                });


                List<string> errorMessages = new List<string>();

                var syncSteps = new List<(string Name, Func<Task> Action)> {
                    ("Categorias", async () => {
                         await _databaseService.ExecuteBulkAsync(categorySource?.ToDataTable(), "sp_Categorias_Merge", "SELECT TOP 0 * INTO #copyTable FROM cat_categoria");
                    }),
                    //("Lugares", async () =>{
                    //    await _databaseService.ExecuteBulkAsync(lugaresSource?.ToDataTable(), "sp_Lugares_Merge", "SELECT TOP 0 *, CAST(0 as INT) as numeroFila INTO #copyTable FROM cat_lugares");
                    //}),
                    ("Zonas", async () =>{
                        await _databaseService.ExecuteBulkAsync(zonasSource?.ToDataTable(), "sp_Zonas_Merge", "SELECT TOP 0 * INTO #copyTable FROM cat_zonas");
                    }),
                    ("Subzonas", async () => {
                        await _databaseService.ExecuteBulkAsync(subzonasSource?.ToDataTable(), "sp_Subzonas_Merge", "SELECT TOP 0 *  INTO #copyTable FROM cat_subzonas");
                    }),
                    ("Eventos y Horarios", async () => {
                        await _databaseService.ExecuteBulkAsync(eventSource?.ToDataTable(), "sp_Eventos_Merge", "SELECT TOP 0 *, CAST('' AS VARCHAR(150)) as nombreCategoria, CAST('' AS VARCHAR(400)) as nombreLugar INTO #copyTable FROM tbl_evento");
                        //SOLAMENTE SE EJECUTA CUANDO LOS EVENTOS SI SE HAYAN AÑADIDOS
                        await _databaseService.ExecuteBulkAsync(horariosSource?.ToDataTable(), "sp_Horarios_Merge", "SELECT TOP 0 *, CAST('' AS VARCHAR(150)) AS nombreEvento, CAST(0 AS INT) as id_dependencia, CAST('' AS VARCHAR(MAX)) as descripcionCorta INTO #copyTable FROM tbl_horario");
                    }),
                    ("Autorización y Visibilidad", async () => {
                        await _databaseService.QueryTransactionAsync("sp_ControlEventosAutorizados");
                    }),
                    ("BitacoraICA", async () => {
                        await _databaseService.ExecuteBulkAsyncDirect(eventosICABitacora?.ToDataTable(), "evento_ica_bitacora");
                    })

                };

                foreach (var step in syncSteps)
                {
                    try
                    {
                        await step.Action();
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add($"Sucedio un error en [{step.Name}]. Error: {ex.Message}");
                        break;
                    }
                }

                if (errorMessages.Any())
                {
                    return ResponseDto<object>.Failure("¡Han sucedido errores al momento de sincronizar la información!", errorMessages);
                }


                return ResponseDto<object>.Success("¡La información ha sido correctamente sincronizada!", null);

            }
            catch (Exception ex)
            {
                return ResponseDto<object>.Failure($"Ha sucedido un error al momento de sincronizar los eventos. {ex.Message}");
            }
        }
    }
}
