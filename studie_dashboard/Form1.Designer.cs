namespace studie_dashboard
{
    partial class Form1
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.flp_for = new System.Windows.Forms.FlowLayoutPanel();
            this.flp_sum = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // flp_for
            // 
            this.flp_for.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.flp_for.AutoScroll = true;
            this.flp_for.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.flp_for.Location = new System.Drawing.Point(13, 81);
            this.flp_for.Name = "flp_for";
            this.flp_for.Size = new System.Drawing.Size(610, 357);
            this.flp_for.TabIndex = 0;
            // 
            // flp_sum
            // 
            this.flp_sum.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flp_sum.AutoScroll = true;
            this.flp_sum.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.flp_sum.Location = new System.Drawing.Point(629, 81);
            this.flp_sum.Name = "flp_sum";
            this.flp_sum.Size = new System.Drawing.Size(634, 357);
            this.flp_sum.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "formatief";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(626, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Summatief";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1275, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.flp_sum);
            this.Controls.Add(this.flp_for);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(982, 497);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flp_for;
        private System.Windows.Forms.FlowLayoutPanel flp_sum;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

