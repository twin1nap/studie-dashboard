using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDB.model; //datamodel
using MySql.Data.MySqlClient;

namespace ClassLibraryDB.data
{
    public class DBstudie_dashbaord
    {
        string _connectionString;

        public DBstudie_dashbaord(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString)) ;

            _connectionString = connectionString;
        }

        public List<voortgang> GetData()
        {
            List<voortgang> voortgangen = new List<voortgang>();
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = @"SELECT * FROM `voortgang`;";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    conn.Open();

                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        //connection_time = stopwatch.Elapsed.TotalMilliseconds;
                        //Console.WriteLine($"connection took: {connection_time} ms");
                        if (!r.HasRows)
                        {
                            //MessageBox.Show("geen producten gevonden");
                            //LblOutput.Text = "Null";
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            Console.WriteLine("geen voortgang gevonden");
                            Console.ResetColor();
                        }
                        else
                        {
                            while (r.Read())
                            {
                                voortgang Voortgang = new voortgang()
                                {
                                    Cursus_ID = r.GetInt32("Cursus_ID"),
                                    Cursus_Naam = r.GetString("Cursus_Naam"),
                                    Studie_Punten = r.GetInt32("Studie_Punten"),
                                    Studie_Blok = r.GetInt32("Studie_Blok"),
                                    Cursus_Status = r.GetInt32("Cursus_Status"),
                                    Cursus_Type = r.GetInt32("Cursus_Type")
                                };
                                Console.WriteLine(!r.IsDBNull(r.GetOrdinal("Datum")));
                                if (!r.IsDBNull(r.GetOrdinal("Datum")))
                                {
                                    Voortgang.Datum = r.GetDateTime("Datum");
                                }
                                else 
                                {
                                    Voortgang.Datum = null;
                                }
                                voortgangen.Add(Voortgang);
                            }
                        }

                    }
                }

            }
            return voortgangen;
        }
    }
}
