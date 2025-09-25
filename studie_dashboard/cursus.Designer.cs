namespace studie_dashboard
{
    partial class cursus
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_Cursus_Naam = new System.Windows.Forms.Label();
            this.lbl_Datum = new System.Windows.Forms.Label();
            this.lbl_Studie_Blok = new System.Windows.Forms.Label();
            this.lbl_Cursus_Status = new System.Windows.Forms.Label();
            this.label_punten = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_Cursus_Naam
            // 
            this.lbl_Cursus_Naam.AutoSize = true;
            this.lbl_Cursus_Naam.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Cursus_Naam.Location = new System.Drawing.Point(3, 1);
            this.lbl_Cursus_Naam.Name = "lbl_Cursus_Naam";
            this.lbl_Cursus_Naam.Size = new System.Drawing.Size(127, 20);
            this.lbl_Cursus_Naam.TabIndex = 0;
            this.lbl_Cursus_Naam.Text = "Cursus_Naam";
            // 
            // lbl_Datum
            // 
            this.lbl_Datum.AutoSize = true;
            this.lbl_Datum.Location = new System.Drawing.Point(5, 40);
            this.lbl_Datum.Name = "lbl_Datum";
            this.lbl_Datum.Size = new System.Drawing.Size(56, 16);
            this.lbl_Datum.TabIndex = 1;
            this.lbl_Datum.Text = "Datum: -";
            // 
            // lbl_Studie_Blok
            // 
            this.lbl_Studie_Blok.AutoSize = true;
            this.lbl_Studie_Blok.Location = new System.Drawing.Point(5, 56);
            this.lbl_Studie_Blok.Name = "lbl_Studie_Blok";
            this.lbl_Studie_Blok.Size = new System.Drawing.Size(79, 16);
            this.lbl_Studie_Blok.TabIndex = 2;
            this.lbl_Studie_Blok.Text = "Studie_Blok";
            // 
            // lbl_Cursus_Status
            // 
            this.lbl_Cursus_Status.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Cursus_Status.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Cursus_Status.Location = new System.Drawing.Point(202, 81);
            this.lbl_Cursus_Status.Name = "lbl_Cursus_Status";
            this.lbl_Cursus_Status.Size = new System.Drawing.Size(199, 16);
            this.lbl_Cursus_Status.TabIndex = 3;
            this.lbl_Cursus_Status.Text = "Cursus_Status";
            this.lbl_Cursus_Status.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label_punten
            // 
            this.label_punten.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label_punten.BackColor = System.Drawing.Color.Transparent;
            this.label_punten.Location = new System.Drawing.Point(202, 65);
            this.label_punten.Name = "label_punten";
            this.label_punten.Size = new System.Drawing.Size(199, 16);
            this.label_punten.TabIndex = 4;
            this.label_punten.Text = "punten";
            this.label_punten.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // cursus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Controls.Add(this.label_punten);
            this.Controls.Add(this.lbl_Cursus_Status);
            this.Controls.Add(this.lbl_Studie_Blok);
            this.Controls.Add(this.lbl_Datum);
            this.Controls.Add(this.lbl_Cursus_Naam);
            this.Name = "cursus";
            this.Size = new System.Drawing.Size(404, 106);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Cursus_Naam;
        private System.Windows.Forms.Label lbl_Datum;
        private System.Windows.Forms.Label lbl_Studie_Blok;
        private System.Windows.Forms.Label lbl_Cursus_Status;
        private System.Windows.Forms.Label label_punten;
    }
}
