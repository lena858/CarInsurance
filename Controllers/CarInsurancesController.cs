using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CarInsurance.Models;

namespace CarInsurance.Controllers
{
    public class CarInsurancesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: CarInsurances
        public ActionResult Index()
        {
            return View(db.Insurances.ToList());
        }

        // GET: CarInsurances/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Insurance insurance = db.Insurances.Find(id);
            if (insurance == null)
            {
                return HttpNotFound();
            }
            return View(insurance);
        }

        // GET: CarInsurances/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CarInsurances/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,DriverName,Age,CarMake,CarModel,CarYear,HadDUI,SpeedingTickets")] Insurance insurance)
        {
            if (ModelState.IsValid)
            {
                insurance.Quote = CalculateQuote(insurance);
                db.Insurances.Add(insurance);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(insurance);
        }

        // GET: CarInsurances/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Insurance insurance = db.Insurances.Find(id);
            if (insurance == null)
            {
                return HttpNotFound();
            }
            return View(insurance);
        }

        // POST: CarInsurances/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,DriverName,Age,CarMake,CarModel,CarYear,HadDUI,SpeedingTickets")] Insurance insurance)
        {
            if (ModelState.IsValid)
            {
                insurance.Quote = CalculateQuote(insurance);
                db.Entry(insurance).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(insurance);
        }

        // GET: CarInsurances/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Insurance insurance = db.Insurances.Find(id);
            if (insurance == null)
            {
                return HttpNotFound();
            }
            return View(insurance);
        }

        // POST: CarInsurances/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Insurance insurance = db.Insurances.Find(id);
            db.Insurances.Remove(insurance);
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

        // Quote calculation logic
        private decimal CalculateQuote(Insurance insurance)
        {
            decimal quote = 50m;

            if (insurance.Age < 25 || insurance.Age > 100)
            {
                quote += 25;
            }
            if (insurance.CarYear < 2000 || insurance.CarYear > 2015)
            {
                quote += 25;
            }
            if (insurance.CarMake.ToLower() == "porsche")
            {
                quote += 25;
                if (insurance.CarModel.ToLower() == "911 carrera")
                {
                    quote += 25;
                }
            }

            quote += insurance.SpeedingTickets * 10;

            if (insurance.HadDUI)
            {
                quote *= 1.25m;
            }

            return quote;
        }
        public ActionResult Admin()
        {
            return View(db.Insurances.ToList());
        }

    }

}
