using Handsondotnet.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Handsondotnet.Services
{
    public class StudentService(SchemaService schemaService)
    {
        private readonly SchemaService _schemaService = schemaService;

        /// <summary>
        /// Gets students grouped by class and gender without grade breakdown.
        /// </summary>
        public async Task<Dictionary<string, List<StudentsByGradeResult>>> GetStudentsByClassAndGender(List<Student> students)
        {
            var schemas = await _schemaService.GetGradeSchema();
            var schemaDict = schemas.ToDictionary(s => s.Class);
            var result = new Dictionary<string, List<StudentsByGradeResult>>();

            var byClass = students
                .GroupBy(s => s.Class)
                .OrderBy(g => g.Key);

            foreach (var classGroup in byClass)
            {
                if (!schemaDict.TryGetValue(classGroup.Key, out var schema))
                    continue;

                var sortedGrades = schema.Schemas.OrderBy(s => s.Point).ToList();

                var byGender = classGroup
                    .GroupBy(s => s.Gender)
                    .OrderBy(g => g.Key);

                foreach (var genderGroup in byGender)
                {
                    var gradeGroups = genderGroup
                        .GroupBy(student =>
                            sortedGrades.LastOrDefault(g => student.AverageGrade() >= g.Point)?.Name ?? sortedGrades.First().Name
                        )
                        .ToDictionary(
                            g => g.Key,
                            g => g.ToList()
                        );

                    var key = $"{classGroup.Key}_{genderGroup.Key}";

                    result[key] =
                    [
                        new StudentsByGradeResult
                        {
                            Class = classGroup.Key,
                            Gender = genderGroup.Key,
                            GradeGroups = gradeGroups
                        }
                    ];
                }
            }

            return result;
        }
    }
}