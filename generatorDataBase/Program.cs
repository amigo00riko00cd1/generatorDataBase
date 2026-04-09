using generatorDataBase.tools;

namespace generatorDataBase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string json = ParserOfJSON.JSONToString("text.json");

            var obj = ParserOfJSON.Reader(json);

            if (SearcherErrors.Check(obj))
            {
                //GeneratorSQL.CreatedTable(obj);

                //Implementer.Build("./sqlite", obj.Body.Name);

                var data = ParserOfSqlite.Reater("./sqlite/myDB.db");
                //Console.WriteLine(ParserOfSqlite.ToJSON(data));

                ParserOfSqlite.ToJSON(data, "./sqlite/data.json");
            }
        }
    }
}
