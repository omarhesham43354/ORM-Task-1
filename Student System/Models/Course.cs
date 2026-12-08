using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Student_System.Models
{
    internal class Course
    {
        public int CourseId { get; set; }
        [Column(TypeName = "varchar(80)")]
        public string Name { get; set; }
        
        [Unicode(false)]
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        
        
    }
}
