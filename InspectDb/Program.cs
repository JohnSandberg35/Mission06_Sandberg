using System;
using Microsoft.Data.Sqlite;
using System.IO;

class Program
{
    static int Main(string[] args)
    {
        var defaultPath = Path.Combine("..", "JoelHiltonMovieCollection.sqlite");
        var dbPath = args.Length > 0 ? args[0] : defaultPath;

        dbPath = Path.GetFullPath(dbPath);
        Console.WriteLine($"Inspecting DB: {dbPath}");
        if (!File.Exists(dbPath))
        {
            Console.WriteLine("ERROR: file not found. Provide full path as argument or place the .sqlite file at: " + defaultPath);
            return 2;
        }

        try
        {
            using var conn = new SqliteConnection($"Data Source={dbPath}");
            conn.Open();

            Console.WriteLine("\n-- Tables --");
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' ORDER BY name;";
                using var r = cmd.ExecuteReader();
                while (r.Read()) Console.WriteLine(r.GetString(0));
            }

            Console.WriteLine("\n-- CREATE for 'Movies' table (if present) --");
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT sql FROM sqlite_master WHERE type='table' AND name='Movies';";
                var create = cmd.ExecuteScalar() as string;
                Console.WriteLine(create ?? "(Movies table not found)");
            }

            Console.WriteLine("\n-- PRAGMA table_info('Movies') --");
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "PRAGMA table_info('Movies');";
                using var r = cmd.ExecuteReader();
                if (!r.HasRows) { Console.WriteLine("(no columns returned)"); }
                else
                {
                    Console.WriteLine("cid | name | type | notnull | dflt_value | pk");
                    while (r.Read())
                    {
                        var cid = r.GetInt32(0);
                        var name = r.GetString(1);
                        var type = r.GetString(2);
                        var notnull = r.GetInt32(3);
                        var dflt = r.IsDBNull(4) ? "NULL" : r.GetValue(4).ToString();
                        var pk = r.GetInt32(5);

                        Console.WriteLine($"{cid} | {name} | {type} | {notnull} | {dflt} | {pk}");
                    }
                }
            }

            conn.Close();
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR inspecting DB: " + ex.Message);
            return 3;
        }
    }
}