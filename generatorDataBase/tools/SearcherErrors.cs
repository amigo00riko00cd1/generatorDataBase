using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using generatorDataBase.components;

namespace generatorDataBase.tools
{
    public static class SearcherErrors
    {
        public static bool Check(DataBase data)
        {
            List<string> errors = new();

            errors.AddRange(BasicStructureCheck(data));

            string result = "";

            if (errors.Count > 0)
            {
                foreach (var error in errors)
                {
                    result += "ERROR: " + error + Environment.NewLine;
                }

                throw new Exception(result);
            }
            else return  true;



            
        }

        static List<string> BasicStructureCheck(DataBase data)
        {
            List<string> errors = new List<string>();

            if (data != null)
            {
                if (string.IsNullOrEmpty(data.Db)) errors.Add("The db key is missing or empty.");
                if (data.Body == null) errors.Add("The body key is missing or null.");
                else
                {
                    if (string.IsNullOrEmpty(data.Body.Name)) errors.Add("The name key in body is missing or empty.");
                    if (data.Body.Tables == null) errors.Add("The tables key in body is missing or null.");

                    errors.AddRange(CheckTables(data.Body));
                }

            }
            else errors.Add("The JSON format does not contain the db and body keys.");


            return errors;
        }

        static List<string> CheckTables(DataBaseBody body)
        {
            List<string> errors = new List<string>();

            if (body.Tables != null)
            {
                var tables = body.Tables;
                
                foreach ( var table in tables )
                {
                    if(table.Value.Colums == null || table.Value.Colums.Count < 1) errors.Add($"The table '{table.Key}' does not contain any columns.");
                    else
                    {
                        var colums = table.Value.Colums;
                        var columNames = new HashSet<string>();
                        foreach (var colum in colums)
                        {
                            if (string.IsNullOrEmpty(colum.Key)) errors.Add($"A column in table '{table.Key}' has a missing or empty name.");
                            else if (!columNames.Add(colum.Key)) errors.Add($"The column name '{colum.Key}' in table '{table.Key}' is duplicated.");
                            
                        }

                        errors.AddRange(ChackMainKeyToTable(table.Value.Colums, table.Key));
                    }

                }
            }
            else errors.Add("The tables key in body is missing or null.");

            return errors;
        }

        static List<string> ChackMainKeyToTable(Dictionary<string, Colum> keys, string table)
        {
            List<string> errores = new();

            if(keys.Keys.Where(key => key.ToLower() == "id") == null) errores.Add($"The table '{table}' does not contain a primary key named 'id'.");
            else
            {
                var mainKey = keys.Where(key => key.Key.ToLower() == "id").FirstOrDefault();
                if (!mainKey.Value.Primary) errores.Add($"The column 'id' in table '{table}' is not marked as primary key.");
                if (!mainKey.Value.Autoincrement) errores.Add($"The column 'id' in table '{table}' is not marked as autoincrement.");
                if (mainKey.Value.IsNull) errores.Add($"The column 'id' in table '{table}' is marked as nullable, but it should not be.");
            }

            foreach(var el in keys)
            {
                if(el.Value.Type == null) errores.Add($"A column '{el.Key}' in table '{table}' has a missing type.");
            }

            return errores;
        }
    }
}
