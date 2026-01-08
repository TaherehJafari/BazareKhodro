using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Portal
{
    public class HallMap
    {
        private static object updateStatusLock = new object();
        public string HallImage { get; set; }
        public int BlockId { get; set; }
        public string BlockName { get; set; }
        public string Shape { get; set; }
        public string coord { get; set; }

    }
}