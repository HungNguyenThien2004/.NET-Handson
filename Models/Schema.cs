using System;
using System.Collections.Generic;
using System.Text;

namespace Handsondotnet.Models
    {
        public class Schema
        {
            public string Class { get; set; }

            public List<GradeSchema> Schemas { get; set; }
        }
    }
