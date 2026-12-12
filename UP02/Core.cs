using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP02
{
    public static class Core
    {
        public static MaterialsAppDBEntities DB { get; set; } = new MaterialsAppDBEntities();
        public static User CurrentUser { get; set; }
    }
}
