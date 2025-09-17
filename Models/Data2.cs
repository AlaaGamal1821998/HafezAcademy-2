using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace lec2.Models
{
    public class Data2
    {
        public int Id { get; set; }
        [Required]
        [DisplayName("الاسم")]
        public string Name { get; set; }
        [Required]
        [DisplayName("البريد الالكتروني")]
        public string Email { get; set; }
        [Required]
        [DisplayName("مستوى التعليم")]
        public string Learn { get; set; }
        [DisplayName("رقم التليفون")]
        public string Phone { get; set; }
        [Required]
        [DisplayName("2رقم التليفون")]
        public string Phone2{ get; set; }
        [Required]
        [DisplayName("اسم المحافظة")]
        public string Mohfza { get; set; }
        [Required]
        [DisplayName("اسم المدينة")]
        public string Mdina { get; set; }
           [Required]
        [DisplayName("محل الإقامة الحالية")]
        public string IqamaHalia { get; set; }  
        [Required]
        [DisplayName("الجنسية")]
        public string Nationality { get; set; } 
        [Required]
        [DisplayName("تاريخ الميلاد")]
        public string BirthDay { get; set; } 
        [Required]
        [DisplayName("تاريخ التخرج")]
        public string DataGratuate { get; set; } 
        [Required]
        [DisplayName("الجامعة")]
        public string Gmaa { get; set; }
        [Required]
        [DisplayName("الكلية")]
        public string Colluge { get; set; } 
        [Required]
        [DisplayName("عدد سنوات الخبرة")]
        public string Kbra { get; set; }

    }


}