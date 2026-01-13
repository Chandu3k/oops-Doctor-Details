using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_Example3
{
    internal class Doctor
    {
        public int doctorId, doctorAge; double doctorfee;
        string doctorName, doctorSpecialization; // instace variable

        public void GetDoctorDetails()
        {
            Console.WriteLine("Enter Doctor Id:");
            doctorId = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Doctor Name:");
            doctorName = Console.ReadLine();
            Console.WriteLine("Enter Doctor Specialization:");
            doctorSpecialization = Console.ReadLine();
            Console.WriteLine("Enter Doctor Age:");
            doctorAge = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Doctor Fee:");
            doctorfee = Convert.ToDouble(Console.ReadLine());
        }
        public void DisplayDoctorDetails()
        {
            Console.WriteLine("Doctor Id: " + doctorId);
            Console.WriteLine("Doctor Name: " + doctorName);
            Console.WriteLine("Doctor Specialization: " + doctorSpecialization);
            Console.WriteLine("Doctor Age: " + doctorAge);
            Console.WriteLine("Doctor Fee: " + doctorfee);
        }
    }
}
