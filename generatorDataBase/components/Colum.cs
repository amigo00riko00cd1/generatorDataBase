using System;
using System.Collections.Generic;
using System.Text;

namespace generatorDataBase.components
{
    public class Colum
    {
        public string Type {  get; set; }
        public ForeignKey? ForeignKey { get; set; }
        public bool Primary { get; set; }
        public bool Autoincrement { get; set; }
        public bool Unique { get; set; }
        public bool IsNull { get; set; }
    }
}
