using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace lec2.Models
{
    public class Iqrar
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Hour1 { get; set; }
        [Required]
        public string Hour2 { get; set; }
        [Required]
        public string Day { get; set; }
        [Required]
        public string Date { get; set; }
      

    }


}