using Health_Care_System.Data;
using Health_Care_System.Entities;

namespace Health_Care_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var Patient1 = new Patient
            {
                Name = "Ahmed hany",
                BirthDate = new DateTime(2000, 3, 3)
            };
            var Patient2 = new Patient
            {
                Name = "Ali",
                BirthDate = new DateTime(1990, 2, 2)
            };
            var Doctor1 = new Doctor
            {
                Name = "Dr. Yahia",
                Specialization = "Cardiology"
            };
            var Doctor2 = new Doctor
            {
                Name = "Dr. A'laa",
                Specialization = "Dermatology"
            };
            var Appointment1 = new Appointment
            {
                Patient = Patient1,
                Doctor = Doctor1,
                AppointmentDate = new DateTime(2024, 6, 15)
            };
            var Appointment2 = new Appointment
            {
                Patient = Patient2,
                Doctor = Doctor2,
                AppointmentDate = new DateTime(2024, 6, 16)
            };
            using var dbContext = new ApplicationDbContext();
            //dbContext.Patients.Add(Patient1);
            //dbContext.Patients.Add(Patient2);
            //dbContext.Doctors.Add(Doctor1);
            //dbContext.Doctors.Add(Doctor2);
            //dbContext.Appointments.Add(Appointment1);
            //dbContext.Appointments.Add(Appointment2);

            //Patient? targetPatient1 = dbContext.Patients.FirstOrDefault(p => p.Id == 2);
            //if (targetPatient1 != null)
            //    targetPatient1.Name = "Ali Mohamed";

            Doctor? targetDoctor1 = dbContext.Doctors.FirstOrDefault(d => d.Id == 2);
            if (targetDoctor1 != null)
                dbContext.Remove(targetDoctor1);

            dbContext.SaveChanges();
        }
    }
}
