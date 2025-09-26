using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University
{
    public class Student
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Patronymic { get; set; }
        public string Faculty { get; set; }
        public string Specialization { get; set; }
        public DateTime BirthDate { get; set; }
        public string Course { get; set; }
        public string Group {  get; set; }
        public string AverageScore { get; set; }
        public string Sex { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }
        public decimal TuitionFee { get; set; }
        public Work PlaceOfWork { get; set; }

        public Student(string firstName, string lastName, string patronymic, 
                        string faculty, string specialization, DateTime birthDate, 
                        string course, string group, string averageScore, string notes,
                        string sex, string address, decimal tuitionFee, Work placeOfWork)
        {
            FirstName = firstName;
            LastName = lastName;
            Patronymic = patronymic;
            Faculty = faculty;
            Specialization = specialization;
            BirthDate = birthDate;
            Course = course;
            Group = group;
            AverageScore = averageScore;
            Sex = sex;
            Address = address;
            Notes = notes;
            TuitionFee = tuitionFee;
            PlaceOfWork = placeOfWork;
        }
        
        public Student()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            Patronymic = string.Empty;
            Faculty = string.Empty;
            Specialization = string.Empty;
            BirthDate = DateTime.MinValue;
            Course = string.Empty;
            Group = string.Empty;
            AverageScore = string.Empty;
            Sex = string.Empty;
            Address = string.Empty;
            Notes = string.Empty;
            TuitionFee = decimal.Zero;
            PlaceOfWork = new Work();
        }
    }
}
