using System;
using System.Collections.Generic;
using System.Text;

namespace generatorDataBase.components
{
    public class DataBaseBody
    {
       
        public string Name { get; set; }
        public Dictionary<string, Table> Tables { get; set; }
    }
}
