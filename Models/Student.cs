using System;
using System.Collections.Generic;
using System.Text;

namespace Handsondotnet.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Gender { get; set; }
        public string Class { get; set; }  

        public List<Grade> Grades { get; set; } = new List<Grade>();

        public float AverageGrade() => Grades.Count == 0 ? 0 : Grades.Average(grade => grade.GradeValue);
    }
}
