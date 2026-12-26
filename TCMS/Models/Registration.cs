using System;
using System.Collections.Generic;
using System.Text;

namespace TCMS.Models{
    public class Registration{
        public int RegistrationId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public double? Result { get; set; }
        public int TraineeId { get; set; }
        public Trainee Trainee { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public ICollection<Payment> Payments { get; set; }

    }
}
