using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_Example3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Doctor d = new Doctor();
            d.GetDoctorDetails();
            d.DisplayDoctorDetails();
            Console.ReadLine();
        }
    }
}
