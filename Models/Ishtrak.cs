using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace lec2.Models
{
    public class Ishtrak
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string DateOfbirth { get; set; }
        [Required]
        public string PermanentResidence { get; set; }
        [Required]
        public string TemporaryResidence { get; set; }
        [Required]
        public string Nationality { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string TeleWatts { get; set; }
        [Required]
        public string University { get; set; }
        [Required]
        public string College { get; set; }
        [Required]
        public string GraduationYear { get; set; }
        [Required]
        public string CourseType { get; set; }
        [Required]
        public string Crtificate { get; set; }
        [Required]
        public string NoYearExprenice { get; set; }
        [Required]
        public string Name2 { get; set; }


    }


}