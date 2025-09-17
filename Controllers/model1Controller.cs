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
    public class model1Controller : Controller
    {
        private SchoolMvcLec2Contextt db = new SchoolMvcLec2Contextt();

        // GET: model1
        public ActionResult Index()
        {
            return View(db.model1s.ToList());
        }
        public ActionResult Indexxx()
        {
            return View();
        }

        // GET: model1/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            model1 model1 = db.model1s.Find(id);
            if (model1 == null)
            {
                return HttpNotFound();
            }
            return View(model1);
        }

        // GET: model1/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: model1/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Name,Email,AnswerForQ1,AnswerForQ2,AnswerForQ3,AnswerForQ4,AnswerForQ5,AnswerForQ6,AnswerForQ7,AnswerForQ8,AnswerForQ9,AnswerForQ10,AnswerForQ11,AnswerForQ12,AnswerForQ13,AnswerForQ14,AnswerForQ15")] model1 model1)
        {
            if (ModelState.IsValid)
            {
                db.model1s.Add(model1);
                db.SaveChanges();
                return RedirectToAction("Indexxx");
            }

            return View(model1);
        }

        // GET: model1/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            model1 model1 = db.model1s.Find(id);
            if (model1 == null)
            {
                return HttpNotFound();
            }
            return View(model1);
        }

        // POST: model1/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,Email,AnswerForQ1,AnswerForQ2,AnswerForQ3,AnswerForQ4,AnswerForQ5,AnswerForQ6,AnswerForQ7,AnswerForQ8,AnswerForQ9,AnswerForQ10,AnswerForQ11,AnswerForQ12,AnswerForQ13,AnswerForQ14,AnswerForQ15")] model1 model1)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model1).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model1);
        }

        // GET: model1/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            model1 model1 = db.model1s.Find(id);
            if (model1 == null)
            {
                return HttpNotFound();
            }
            return View(model1);
        }

        // POST: model1/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            model1 model1 = db.model1s.Find(id);
            db.model1s.Remove(model1);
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
