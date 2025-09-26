using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University
{
    public class Work
    {
        public string Company {  get; set; }
        public string Post {  get; set; }
        public string Experience { get; set; }
        public string Salary { get; set; }

        public Work(string company, string post, string experience, string salary)
        {
            Company = company;
            Post = post;
            Experience = experience;
            Salary = salary;
        }

        public Work()
        {
            Company = string.Empty;
            Post = string.Empty;
            Experience = string.Empty;
            Salary = string.Empty;
        }
    }
}
