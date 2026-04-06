using System;
using System.Collections.Generic;
using System.Text;

namespace Handsondotnet.Models
{
    public class Grade
    {
        public string Subject { get; set; }

        public float GradeValue { get; set; }

        public Grade(string subject, float gradeValue)
        {
            Subject = subject;
            GradeValue = gradeValue;
        }
    }
}
