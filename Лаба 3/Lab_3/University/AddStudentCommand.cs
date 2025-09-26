using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University
{
    internal class AddStudentCommand : ICommand
    {
        private UniversityForm form;
        private Student student;
        private List<Student> students;

        public string Description => $"Добавлен студент: {student.LastName} {student.FirstName}";

        public AddStudentCommand(UniversityForm form, Student student, ref List<Student> students)
        {
            this.form = form;
            this.student = student;
            this.students = students;
        }

        public void Execute()
        {
            students.Add(student);
            form.UpdateBudget();
            form.GetObjectCountFromFile();
        }

        public void Undo()
        {
            students.Remove(student);
            form.UpdateBudget();
            form.GetObjectCountFromFile();
        }

        public void Redo()
        {
            Execute();
        }
    }
}
