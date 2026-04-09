using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using generatorDataBase.components;

namespace generatorDataBase.tools
{
    public static class ParserOfJSON
    {
        public static string JSONToString(string path)
        {
            var text = File.ReadAllText(path, Encoding.UTF8);

            return text;
        }

        public static DataBase? Reader(string json)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var body = JsonSerializer.Deserialize<DataBase>(IsJSON(json), options);
            return body;
        }

        
        static string IsJSON(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);

                return json;
            }
            catch (Exception e)
            { 
                return e.Message;
            }
        }
    }
}
