using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;

namespace generatorDataBase.tools
{
    static class Implementer
    {
        public static void Build(string path, string name)
        {
            string[] allFiles = Directory.GetFiles(path + "/SQL");

            using ( var con = new SqliteConnection($"Data Source={path}/{name}"))
            {
                con.Open();
                foreach ( var file in allFiles )
                {
                    Console.WriteLine(File.ReadAllText(file));
                    var command = con.CreateCommand();
                    command.CommandText = File.ReadAllText(file);
                    command.ExecuteNonQuery();
                }
                con.Close();
            }
        }
    }
}
