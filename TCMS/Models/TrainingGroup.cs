using System;
using System.Collections.Generic;
using System.Text;

namespace TCMS.Models{
    public class TrainingGroup{
        public int TrainingGroupId { get; set; }
        public string Time { get; set; }
        public string Room { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public ICollection<Trainee> Trainees { get; set; }

    }
}
