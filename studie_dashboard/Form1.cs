using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibraryDB.model;
using ClassLibraryDB.data;

namespace studie_dashboard
{
    public partial class Form1 : Form
    {
        List<voortgang> voortgangen = new List<voortgang>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            string connectionString = "server=localhost;database=studie-dashbaord; user=root; password=";

            DBstudie_dashbaord DB_Studie_dashbaord = new DBstudie_dashbaord(connectionString);

            voortgangen = DB_Studie_dashbaord.GetData();
            //MessageBox.Show(voortgangen.ToString());

            for (int i = 0; i < voortgangen.Count; i++)
            {
                cursus cursus = new cursus()
                {
                    Cursus_ID = voortgangen[i].Cursus_ID,
                    Cursus_Naam = voortgangen[i].Cursus_Naam,
                    Studie_Punten = voortgangen[i].Studie_Punten,
                    Studie_Blok = voortgangen[i].Studie_Blok,
                    Cursus_Status = voortgangen[i].Cursus_Status,
                    Cursus_Type = voortgangen[i].Cursus_Type
                };
                if (voortgangen[i].Datum != null )
                {
                    cursus.Datum = voortgangen[i].Datum;
                }
                else
                {
                    cursus.Datum = null;
                }
                cursus.Width = 460;
                if (cursus.Cursus_Type == 1)
                {
                    flp_for.Controls.Add(cursus);
                }
                else //if type is 2
                {
                    flp_sum.Controls.Add(cursus);
                }
            }

        }
    }
}
