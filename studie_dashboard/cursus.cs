using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace studie_dashboard
{
    public partial class cursus : UserControl
    {
        public int Cursus_ID { get; set; }
        public string Cursus_Naam
        {
            get { return lbl_Cursus_Naam.Text; }
            set { lbl_Cursus_Naam.Text = value; }
        }
        public DateTime? Datum
        {
            get { return DateTime.ParseExact(lbl_Datum.Text,"yyyy-MM-dd", CultureInfo.InvariantCulture);  }
            set 
            {
                if (value != null)
                {
                    lbl_Datum.Text = $"datum {value.Value.ToString("yyyy-MM-dd")} ";

                }
                else
                {
                    lbl_Datum.Text = $"datum: - ";

                }
                //lbl_Datum.Text = $"datum {value.Value.ToString("yyyy-MM-dd")}";
            }
        }
        public int Studie_Punten
        {
            get { return int.Parse(label_punten.Text); }
            set { label_punten.Text = value.ToString(); }
        }
        public int Studie_Blok
        {
            get { return int.Parse(lbl_Studie_Blok.Text); }
            set { lbl_Studie_Blok.Text = $" blok: {value}" ; }
        }
        private int _Cursus_Status;
        public int Cursus_Status 
        {
            get { return _Cursus_Status; }
            set 
            {
                _Cursus_Status = value;
                set_status(value); 
            } 
        }
        public int Cursus_Type { get; set; }
        public cursus()
        {
            InitializeComponent();
            set_status(Cursus_Status);
        }

        void set_status(int Status)
        {
            if (Status == 1)
            {
                lbl_Cursus_Status.Text = "nog te volgen";
            }
            else if (Status == 2)
            {
                lbl_Cursus_Status.Text = "behaald";
            }
            else
            {
                lbl_Cursus_Status.Text = "niet behaald";
            }
        }

    }
}
