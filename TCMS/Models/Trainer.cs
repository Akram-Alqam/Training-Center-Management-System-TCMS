using System;
using System.Collections.Generic;
using System.Text;

namespace TCMS.Models{
    public class Trainer : User{
        public decimal Salary { get; set; }
        public ICollection<Course> Courses { get; set; }
        public override string ToString() {
            return $"{Name} ({Id})";
        }
    }
}
