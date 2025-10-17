using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using ControlAsistencia.Models;

namespace ControlAsistencia.Controllers
{
    public class PersonasController : Controller
    {
        private ControlAsistenciaContext db = new ControlAsistenciaContext ();

        // GET: Personas
        public ActionResult Index()
        {
            var personas = db.Personas
                .OrderBy(p => p.Apellido)
                .ThenBy(p => p.Nombre)
                .ToList();

            return View(personas);
        }

        // GET: Personas/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var persona = db.Personas
                .Include(p => p.Asistencias)
                .FirstOrDefault(p => p.Id == id);

            if (persona == null)
            {
                return HttpNotFound();
            }

            return View(persona);
        }

        // GET: Personas/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Personas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Nombre,Apellido")] Persona persona)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Personas.Add(persona);
                    db.SaveChanges();

                    TempData["Mensaje"] = "Persona creada exitosamente";
                    TempData["TipoMensaje"] = "success";

                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);
            }

            return View(persona);
        }

        // GET: Personas/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Persona persona = db.Personas.Find(id);

            if (persona == null)
            {
                return HttpNotFound();
            }

            return View(persona);
        }

        // POST: Personas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Nombre,Apellido")] Persona persona)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(persona).State = EntityState.Modified;
                    db.SaveChanges();

                    TempData["Mensaje"] = "Persona actualizada exitosamente";
                    TempData["TipoMensaje"] = "info";

                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);
            }

            return View(persona);
        }

        // GET: Personas/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Persona persona = db.Personas.Find(id);

            if (persona == null)
            {
                return HttpNotFound();
            }

            return View(persona);
        }

        // POST: Personas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                Persona persona = db.Personas.Find(id);

                if (persona != null)
                {
                    db.Personas.Remove(persona);
                    db.SaveChanges();

                    TempData["Mensaje"] = "Persona eliminada exitosamente";
                    TempData["TipoMensaje"] = "danger";
                }
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Error: " + ex.Message;
                TempData["TipoMensaje"] = "danger";
            }

            return RedirectToAction("Index");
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