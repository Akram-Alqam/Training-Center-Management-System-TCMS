using System;
using System.Collections.Generic;
using System.Text;

namespace TCMS.Models{
    public class Course { 
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Fee { get; set; }
        public int? TrainerId { get; set; }
        public Trainer Trainer { get; set; }
        public ICollection<Registration> Registrations { get; set; }
        public ICollection<TrainingGroup> TrainingGroups { get; set; }

    }
}
