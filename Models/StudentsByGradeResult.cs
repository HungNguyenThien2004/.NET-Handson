using System;
using System.Collections.Generic;

namespace Handsondotnet.Models
{
    public class StudentsByGradeResult
    {
        public string Class { get; set; }
        public string Gender { get; set; }

        public Dictionary<string, List<Student>> GradeGroups { get; set; } = new();
    }
}
