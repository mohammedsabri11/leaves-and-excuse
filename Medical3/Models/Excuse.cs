using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Medical3.Models
{
    public class Excuse
    {
        public int Id { get; set; }
         [Display(Name = "Title")]
        public string Title { get; set; }
        [Display(Name = "Description")]
        public string Description { get; set; }
         [Display(Name = "Attatch File")]
      
        public string ImageName { get; set; }
         [Display(Name = "From Date")]
         [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:d}")]
         public DateTime StartDate { get; set; }
          [Display(Name = "To Date")]
          [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:d}")]
         public DateTime EndDate { get; set; }

         [Display(Name = "Created At")]
         [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:d}")]
         public DateTime CreatedAt { get; set; } 
         public int Status { get; set; }
         public string UserId { get; set; }
         public virtual ApplicationUser User { get; set; }
        
    }
}