using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using generatorDataBase.components;
using Microsoft.Data.Sqlite;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace generatorDataBase.tools
{
    public static class ParserOfSqlite
    {
        public static DataBase Reater(string file)
        {
            string fileName = Path.GetFileName(file);
            DataBase data = new DataBase()
            {
                Db = "sqlite",
                Body = new DataBaseBody()
                {
                    Name = fileName,
                    Tables = new Dictionary<string, Table>()
                }
            };

            var con = new SqliteConnection($"Data Source={file}");
            con.Open();

            var command = con.CreateCommand();
            command.CommandText = @"
            SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%';
            ";

            var colReader = command.ExecuteReader();
            while (colReader.Read())
            {
                string tableName = colReader.GetString(0);
                Table table = new Table() { Colums = new Dictionary<string, Colum>() };

                var command2 = con.CreateCommand();
                command2.CommandText = $"PRAGMA table_info({tableName});";

                var colReader2 = command2.ExecuteReader();
                while(colReader2.Read())
                {
                    string colName = colReader2.GetString(1);
                    string colType = colReader2.GetString(2);
                    bool   colIsNull = colReader2.GetInt32(3) == 1;
                    bool   colPrimery = colReader2.GetInt32(5) == 1;

                    table.Colums[colName] = new Colum()
                    {
                        Type = MapType(colType),
                        IsNull = colIsNull,
                        Primary = colPrimery,
                        Autoincrement = colType.ToLower().Contains("integer") && colPrimery

                    };
                }
                data.Body.Tables[tableName] = table;
            }

            con.Close();
            return data;
        }
        
        public static string ToJSON(DataBase data)
        {
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            return json;
        }

        public static void ToJSON(DataBase data, string path)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };


            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(path, json);
        }

        static string MapType(string type)
        {
            return type switch
            {
                "INTEGER"   => "int",
                "TEXT"      => "text",
                "REAL"      => "float",
                "BLOB"      => "byte",
                _           => "text"
            };
        }
    }
}
