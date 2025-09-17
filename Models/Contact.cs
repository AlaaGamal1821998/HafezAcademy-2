
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace lec2.Models
{
    public class Contact
    {
        public int Id { get; set; }
        [Required]
        [DisplayName("الاسم")]
        public string Name { get; set; }
        [Required]
        [DisplayName("البريد الالكتروني")]
        public string Email { get; set; }
        
        [DisplayName("مستوى التعليم")]
        public string Learn { get; set; }
        [DisplayName("رقم التليفون")]
        [Required]
        public string Message { get; set; }
        [Required]
        [DisplayName("رسالتك")]
        public string Phone { get; set; }
      

    }


}