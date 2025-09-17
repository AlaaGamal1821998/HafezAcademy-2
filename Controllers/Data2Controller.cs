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
    public class Data2Controller : Controller
    {
        private SchoolMvcLec2Contextt db = new SchoolMvcLec2Contextt();

        // GET: Data2
        public ActionResult Index()
        {
            return View(db.Datas2.ToList());
        }

        // GET: Data2/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Data2 data2 = db.Datas2.Find(id);
            if (data2 == null)
            {
                return HttpNotFound();
            }
            return View(data2);
        }

        // GET: Data2/Create
        public ActionResult Create()
        {
            return View();
        } 
        public ActionResult Indexxx()
        {
            return View();
        }

        // POST: Data2/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Name,Email,Learn,Phone,Phone2,Mohfza,Mdina,IqamaHalia,Nationality,BirthDay,DataGratuate,Gmaa,Colluge,Kbra")] Data2 data2)
        {
            if (ModelState.IsValid)
            {
                db.Datas2.Add(data2);
                db.SaveChanges();
                return RedirectToAction("Indexxx");
            }

            return View(data2);
        }

        // GET: Data2/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Data2 data2 = db.Datas2.Find(id);
            if (data2 == null)
            {
                return HttpNotFound();
            }
            return View(data2);
        }

        // POST: Data2/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,Email,Learn,Phone,Phone2,Mohfza,Mdina,IqamaHalia,Nationality,BirthDay,DataGratuate,Gmaa,Colluge,Kbra")] Data2 data2)
        {
            if (ModelState.IsValid)
            {
                db.Entry(data2).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(data2);
        }

        // GET: Data2/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Data2 data2 = db.Datas2.Find(id);
            if (data2 == null)
            {
                return HttpNotFound();
            }
            return View(data2);
        }

        // POST: Data2/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Data2 data2 = db.Datas2.Find(id);
            db.Datas2.Remove(data2);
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
