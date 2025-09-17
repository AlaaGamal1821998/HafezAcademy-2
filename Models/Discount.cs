using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace akrmra.Models
{
    public class Discount
    {

        public int ID { get; set; }
        [StringLength(10)]
        [Required(ErrorMessage ="لابد من ادخال كود الخصم")]
        [Display(Name="كود الخصم")]
        public string DiscountCode { get; set; }
        [Required(ErrorMessage ="لابد من ادخال  القيمة بالجنيه المصري")]
        [Display(Name = "القيمة بالجنيه المصري")]
        public decimal Amount { get; set; }
        [Display(Name = "تاريخ انتهاء صلاحية الكود")]
        [Required(ErrorMessage ="لابد من ادخال تاريخ انتهاء صلاحية كود الخصم")]
        public DateTime ExpiryDate { get; set; }
    }
}