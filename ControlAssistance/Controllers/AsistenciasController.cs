using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using ControlAsistencia.Models;

namespace ControlAsistencia.Controllers
{
    public class AsistenciasController : Controller
    {
        private ControlAsistenciaContext db = new ControlAsistenciaContext();

        // GET: Asistencias
        public ActionResult Index(DateTime? fecha)
        {
            DateTime fechaConsulta = fecha ?? DateTime.Today;
            ViewBag.FechaActual = fechaConsulta;

            var asistencias = db.Asistencias
                .Include(a => a.Persona)
                .Where(a => DbFunctions.TruncateTime(a.Fecha) == fechaConsulta.Date)
                .OrderBy(a => a.Persona.Apellido)
                .ThenBy(a => a.Persona.Nombre)
                .ToList();

            return View(asistencias);
        }

        // GET: Asistencias/RegistrarPorFecha
        public ActionResult RegistrarPorFecha()
        {
            var viewModel = new RegistroAsistenciaViewModel
            {
                Fecha = DateTime.Today
            };

            CargarPersonasEnViewModel(viewModel);

            return View(viewModel);
        }

        // POST: Asistencias/RegistrarPorFecha
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RegistrarPorFecha(RegistroAsistenciaViewModel viewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Eliminar registros existentes de esa fecha
                    var registrosExistentes = db.Asistencias
                        .Where(a => DbFunctions.TruncateTime(a.Fecha) == viewModel.Fecha.Date)
                        .ToList();

                    if (registrosExistentes.Any())
                    {
                        db.Asistencias.RemoveRange(registrosExistentes);
                    }

                    // Registrar nuevas asistencias
                    foreach (var item in viewModel.Personas)
                    {
                        if (!string.IsNullOrEmpty(item.Estado))
                        {
                            var asistencia = new Asistencia
                            {
                                PersonaId = item.PersonaId,
                                Fecha = viewModel.Fecha,
                                Estado = item.Estado
                            };

                            db.Asistencias.Add(asistencia);
                        }
                    }

                    db.SaveChanges();

                    TempData["Mensaje"] = "Asistencias registradas exitosamente";
                    TempData["TipoMensaje"] = "success";

                    return RedirectToAction("Index", new { fecha = viewModel.Fecha });
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);
            }

            CargarPersonasEnViewModel(viewModel);
            return View(viewModel);
        }

        // GET: Asistencias/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var asistencia = db.Asistencias
                .Include(a => a.Persona)
                .FirstOrDefault(a => a.Id == id);

            if (asistencia == null)
            {
                return HttpNotFound();
            }

            ViewBag.PersonaId = new SelectList(db.Personas.OrderBy(p => p.Apellido), "Id", "NombreCompleto", asistencia.PersonaId);
            ViewBag.Estados = ObtenerListaEstados();

            return View(asistencia);
        }

        // POST: Asistencias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,PersonaId,Fecha,Estado")] Asistencia asistencia)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(asistencia).State = EntityState.Modified;
                    db.SaveChanges();

                    TempData["Mensaje"] = "Asistencia actualizada exitosamente";
                    TempData["TipoMensaje"] = "info";

                    return RedirectToAction("Index", new { fecha = asistencia.Fecha });
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);
            }

            ViewBag.PersonaId = new SelectList(db.Personas.OrderBy(p => p.Apellido), "Id", "NombreCompleto", asistencia.PersonaId);
            ViewBag.Estados = ObtenerListaEstados();

            return View(asistencia);
        }

        // GET: Asistencias/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var asistencia = db.Asistencias
                .Include(a => a.Persona)
                .FirstOrDefault(a => a.Id == id);

            if (asistencia == null)
            {
                return HttpNotFound();
            }

            return View(asistencia);
        }

        // POST: Asistencias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                Asistencia asistencia = db.Asistencias.Find(id);
                DateTime fecha = asistencia.Fecha;

                db.Asistencias.Remove(asistencia);
                db.SaveChanges();

                TempData["Mensaje"] = "Asistencia eliminada exitosamente";
                TempData["TipoMensaje"] = "danger";

                return RedirectToAction("Index", new { fecha = fecha });
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Error: " + ex.Message;
                TempData["TipoMensaje"] = "danger";
                return RedirectToAction("Index");
            }
        }

        // GET: Asistencias/Reporte
        public ActionResult Reporte(DateTime? fechaInicio, DateTime? fechaFin)
        {
            fechaInicio = fechaInicio ?? DateTime.Today.AddDays(-30);
            fechaFin = fechaFin ?? DateTime.Today;

            ViewBag.FechaInicio = fechaInicio;
            ViewBag.FechaFin = fechaFin;

            var asistencias = db.Asistencias
                .Include(a => a.Persona)
                .Where(a => a.Fecha >= fechaInicio && a.Fecha <= fechaFin)
                .OrderBy(a => a.Fecha)
                .ThenBy(a => a.Persona.Apellido)
                .ToList();

            var estadisticas = asistencias
                .GroupBy(a => a.Estado)
                .Select(g => new
                {
                    Estado = g.Key,
                    Cantidad = g.Count()
                })
                .ToList();

            ViewBag.Estadisticas = estadisticas;

            return View(asistencias);
        }

        // MÃ©todos auxiliares
        private void CargarPersonasEnViewModel(RegistroAsistenciaViewModel viewModel)
        {
            var personas = db.Personas
                .OrderBy(p => p.Apellido)
                .ThenBy(p => p.Nombre)
                .ToList();

            var asistenciasExistentes = db.Asistencias
                .Where(a => DbFunctions.TruncateTime(a.Fecha) == viewModel.Fecha.Date)
                .ToDictionary(a => a.PersonaId, a => a.Estado);

            viewModel.Personas = personas.Select(p => new PersonaAsistenciaItem
            {
                PersonaId = p.Id,
                NombreCompleto = p.NombreCompleto,
                Estado = asistenciasExistentes.ContainsKey(p.Id)
                    ? asistenciasExistentes[p.Id]
                    : "Presente"
            }).ToList();
        }

        private SelectList ObtenerListaEstados()
        {
            var estados = new[]
            {
                new { Value = "Presente", Text = "Presente" },
                new { Value = "Ausente", Text = "Ausente" },
                new { Value = "Tarde", Text = "Tarde" },
                new { Value = "Justificado", Text = "Justificado" }
            };

            return new SelectList(estados, "Value", "Text");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}