using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using generatorDataBase.components;

namespace generatorDataBase.tools
{
    static class GeneratorSQL
    {
        static int layer = 0;

        public static void CreatedTable(DataBase data)
        {     
            if (data == null) return;

            var body = data.Body;

            string? SQL = null;

            string dir = $"./{data.Db}/SQL";

            if (body.Tables.Count > 0)
            {
                SQL += "";
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                    Console.WriteLine("Create directory");
                }
                foreach (var table in body.Tables)
                {
                    Console.WriteLine($"generate SQL for craate table '{table.Key}'");
                    SQL += $"CREATE TABLE {table.Key} {CreateColumns(table.Value.Colums, layer + 1)}\n";
                    File.WriteAllText(dir + $"/CreateTable_{table.Key}.sql", SQL);
                    Console.WriteLine($"save SQL to file for craate table '{table.Key}'");
                    SQL = "";
                }
            }


            
        }

        static string? CreateColumns(Dictionary<string, Colum> colums, int leayr)
        {
            string? SQL = null;
            List<string> foreihtKeys = new List<string>();

            if (colums.Count > 0)
                SQL = "(\n";
            else
                return null;

            int i = 1;
            foreach (var colum in colums)
            {   
                Console.WriteLine($"generate SQL for column '{colum.Key}'");

                SQL += new string('\t', leayr) + $"{colum.Key} {MapType(colum.Value.Type)}";
                if (colum.Value.Primary) SQL += " PRIMARY KEY";
                if (colum.Value.Autoincrement) SQL += " AUTOINCREMENT";
                if (colum.Value.Unique) SQL += " UNIQUE";
                if (colum.Value.IsNull) SQL += " NULL";
                if(colum.Value.ForeignKey != null)
                {
                   string foreignKey = $"FOREIGN KEY({colum.Key}) REFERENCES {colum.Value.ForeignKey.Table}({colum.Value.ForeignKey.Colum})";
                   foreihtKeys.Add(foreignKey);
                }

                if (i < colums.Count)
                {
                    SQL += ",\n";
                    i++;
                }
                else if(foreihtKeys.Count > 0)
                {
                    foreach (var key in foreihtKeys) {
                        SQL += ",";
                        SQL += "\n" + new string('\t', leayr) + key;
                    }
                }
                else SQL += "\n";
            }

            SQL += ")\n";
            return SQL;
        }

        static string MapType(string type)
        {
            return type switch
            {
                "int"   => "INTEGER",
                "text"  => "TEXT",
                "float" => "REAL",
                "byte"  => "BLOB",
                _       => "TEXT"
            };
        }
    }
}
