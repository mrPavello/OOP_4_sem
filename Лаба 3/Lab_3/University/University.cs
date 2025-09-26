using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University
{
    internal class University
    {
        public string Name { get; set; }
        public List<Student> Students { get; set; }
        public double TuitionFees { get; set; }

        public University(string name, List<Student> students, double tuitionFees)
        {
            Name = name;
            Students = students;
            TuitionFees = tuitionFees;
        }

        public University(string name, double tuitionFees)
        {
            Name = name;
            TuitionFees = tuitionFees;
            Students = new List<Student>();
        }

        public University()
        {
            Name = string.Empty;
            Students = new List<Student>();
            TuitionFees = 0.0;
        }

        public double GetBudget()
        {
            return TuitionFees * Students.Count;
        }
    }
}
