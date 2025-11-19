using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oberio.Domain.Entities
{
    public class StudentId
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Program { get; set; } = "";
        public string BirthDate { get; set; } = "";
        public int Contact { get; set; }
    }
}

