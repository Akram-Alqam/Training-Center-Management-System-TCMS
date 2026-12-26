using TCMS.Data;
using TCMS.Models;

namespace TCMS{
    internal static class Program{
        [STAThread]
        static void Main(){
            ApplicationConfiguration.Initialize();
            // Add a secretary user to the database and check if the database is empty before adding the user
            TcmsContext tcmsContext = new TcmsContext();
            if (!tcmsContext.Users.Any()) {
                Trainer trainer = new Trainer() { 
                    Name = "Ahmad",
                    Address = "Hebron", 
                    Salary = 3000M 
                };
                tcmsContext.Trainers.Add(trainer);
                // Add a secretary user to the database
                Secretary secretary = new Secretary() {
                    Name = "Samer",
                    Address = "Hebron",
                    Username = "Samer",
                    Password = "1234cs" 
                };
                tcmsContext.Secretaries.Add(secretary);

                // Add a Trainee user to the database
                Trainee trainee = new Trainee() { 
                    Name = "Ali",
                    Address = "Bethlehem", 
                    Phone = "0599999999" 
                };
                tcmsContext.Trainees.Add(trainee);

                // Add a Course to the database
                Course course = new Course() {
                    Title = "Introduction to Programming",
                    Description = "Learn the Basics of one Programming Language", 
                    Fee = 500M,
                    Trainer = trainer
                };
                tcmsContext.Courses.Add(course);

                tcmsContext.SaveChanges();
            }
            Application.Run(new LoginForm());
        }
    }
}