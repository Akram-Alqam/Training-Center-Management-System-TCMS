using System;
using System.Collections.Generic;
using System.Text;

namespace TCMS.Models{
    public class Trainee : User{
        public string Phone { get; set; }
        public ICollection<Registration> Registrations { get; set; }
        public ICollection<TrainingGroup> TrainingGroups { get; set; }

    }
}