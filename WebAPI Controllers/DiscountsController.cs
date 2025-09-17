using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using akrmra.Models;
using lec2.Models;

namespace akrmra.WebAPI_Controllers
{
    public class DiscountsController : ApiController
    {
        private SchoolMvcLec2Contextt db = new SchoolMvcLec2Contextt();

        // GET: api/Discounts
        public IQueryable<Discount> GetDiscounts()
        {
            return db.Discounts.OrderByDescending(d => d.ExpiryDate);
        }

        // GET: api/Discounts/discountCode
        [ResponseType(typeof(Discount))]
        [Route("api/GetDiscount/{dicountCode}")]
        public IHttpActionResult GetDiscount(String dicountCode)
        {
            Discount discount = db.Discounts.Where( x => x.DiscountCode.ToLower().Equals(dicountCode.ToLower())).FirstOrDefault();

            if (discount == null)
            {
                discount = new Discount() { Amount = 0 ,DiscountCode=""};
            }

            return Ok(discount);
        }

        // PUT: api/Discounts/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutDiscount(int id, Discount discount)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != discount.ID)
            {
                return BadRequest();
            }

            db.Entry(discount).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DiscountExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        // POST: api/Discounts
        [ResponseType(typeof(Discount))]
        public IHttpActionResult PostDiscount(Discount discount)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Discounts.Add(discount);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = discount.ID }, discount);
        }

        // DELETE: api/Discounts/5
        [ResponseType(typeof(Discount))]
        public IHttpActionResult DeleteDiscount(int id)
        {
            Discount discount = db.Discounts.Find(id);
            if (discount == null)
            {
                return NotFound();
            }

            db.Discounts.Remove(discount);
            db.SaveChanges();

            return Ok(discount);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool DiscountExists(int id)
        {
            return db.Discounts.Count(e => e.ID == id) > 0;
        }
    }
}