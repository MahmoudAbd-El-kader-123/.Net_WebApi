using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppConsumer
{
    internal class CoursesData
    {
        //{"id":1,"crs_name":"C#","crs_desc":"Programming Lang","duration":30}
        public int id { get; set; }
        public string crs_name { get; set; }
        public string crs_desc { get; set; }
        public int duration { get; set; }
    }
}
