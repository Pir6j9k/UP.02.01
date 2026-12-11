using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP02
{
    public static class Core
    {
        public static ToyAppDBEntities DB { get; set; } = new ToyAppDBEntities();
        public static User CurrentUser { get; set; }
    }
}
