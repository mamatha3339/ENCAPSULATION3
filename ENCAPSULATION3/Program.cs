using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ENCAPSULATION3
{
    class patient
    {
        private string name;
        private int age;
        private string medicalhistory;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Age
        {
            get { return age; }
        }
        public string Medicalhistory
        {
            set { medicalhistory = value; }
        }
        public patient(string patientname,int patientage)
        {
            this.name = patientname;
            this.age = patientage;
        }
        public bool IsEligibleforSurgery()
        {
            return age>= 18;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            patient p = new patient("ravi", 25);
            p.Medicalhistory = "diabetic";
           Console.WriteLine("is eligible or not we are checking"+ p.IsEligibleforSurgery());
            Console.WriteLine($"patient name is {p.Name} age is{p.Age}");

        }
    }
}
