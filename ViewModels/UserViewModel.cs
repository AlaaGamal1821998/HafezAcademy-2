using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace lec2.ViewModels
{
    public class UserViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "لابد من كتابة اسم المستخدم ")]
        [Display(Name = "اسم المستخدم")]
        public string Name { get; set; }
        [Required(ErrorMessage = "لابد من كتابة البريد الاكتروني ")]
        [Display(Name = "البريد الألكتروني")]
        public string Email { get; set; }
        [Required(ErrorMessage = "لابد من كتابة كلمة السر ")]
        [Display(Name = "كلمة السر")]
        public string Password { get; set; }
        [Required(ErrorMessage = "لابد من كتابة تأكيد كلمة السر ")]
        [Compare("Password", ErrorMessage = "لابد من تطابق كلمة السر وتأكيد كلمة السر !!")]
        [Display(Name = "تأكيد كلمة السر")]
        public string ConfirmPassword { get; set; }
        [Display(Name = "دور المستخدم")]
        public int RoleID { get; set; }
        public string RoleName { get; set; }
    }
}