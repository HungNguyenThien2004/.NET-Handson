using System;
using System.Collections.Generic;

namespace Handsondotnet.Models
{
    public class GradeSummaryReport
    {
        public string Class { get; set; }
        public string Gender { get; set; }
        public string Grade { get; set; }

        public int StudentCount { get; set; }
    }
}
