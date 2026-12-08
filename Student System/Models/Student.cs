using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Student_System.Models
{
    internal class Student
    {
        public int StudentId { get; set; }
        [Column(TypeName = "varchar(100)")]
        public string Name { get; set; }
        
        [MaxLength(10)]
        public string? PhoneNumber { get; set; }
        public DateTime RegisteredOn { get; set; }
        public DateTime? Birthday { get; set; }

    }
}
