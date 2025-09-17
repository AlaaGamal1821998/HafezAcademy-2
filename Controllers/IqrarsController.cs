using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using lec2.Models;

namespace akrmra.Controllers
{
    public class IqrarsController : Controller
    {
        private SchoolMvcLec2Contextt db = new SchoolMvcLec2Contextt();

        // GET: Iqrars
        public ActionResult Index()
        {
            return View(db.IqrarS.ToList());
        }
        public ActionResult Indexxx()
        {
            return View();
        }

        // GET: Iqrars/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Iqrar iqrar = db.IqrarS.Find(id);
            if (iqrar == null)
            {
                return HttpNotFound();
            }
            return View(iqrar);
        }

        // GET: Iqrars/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Iqrars/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Name,Hour1,Hour2,Day,Date")] Iqrar iqrar)
        {
            if (ModelState.IsValid)
            {
                db.IqrarS.Add(iqrar);
                db.SaveChanges();
                return RedirectToAction("Indexxx");
            }

            return View(iqrar);
        }

        // GET: Iqrars/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Iqrar iqrar = db.IqrarS.Find(id);
            if (iqrar == null)
            {
                return HttpNotFound();
            }
            return View(iqrar);
        }

        // POST: Iqrars/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,Hour1,Hour2,Day,Date")] Iqrar iqrar)
        {
            if (ModelState.IsValid)
            {
                db.Entry(iqrar).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(iqrar);
        }

        // GET: Iqrars/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Iqrar iqrar = db.IqrarS.Find(id);
            if (iqrar == null)
            {
                return HttpNotFound();
            }
            return View(iqrar);
        }

        // POST: Iqrars/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Iqrar iqrar = db.IqrarS.Find(id);
            db.IqrarS.Remove(iqrar);
            db.SaveChanges();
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
