namespace CountryApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            StateCombo = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            CountryCombo = new ComboBox();
            SuspendLayout();
            // 
            // StateCombo
            // 
            StateCombo.FormattingEnabled = true;
            StateCombo.Location = new Point(153, 121);
            StateCombo.Name = "StateCombo";
            StateCombo.Size = new Size(259, 28);
            StateCombo.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 55);
            label1.Name = "label1";
            label1.Size = new Size(60, 20);
            label1.TabIndex = 2;
            label1.Text = "Country";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 129);
            label2.Name = "label2";
            label2.Size = new Size(43, 20);
            label2.TabIndex = 3;
            label2.Text = "State";
            // 
            // CountryCombo
            // 
            CountryCombo.FormattingEnabled = true;
            CountryCombo.Location = new Point(153, 47);
            CountryCombo.Name = "CountryCombo";
            CountryCombo.Size = new Size(259, 28);
            CountryCombo.TabIndex = 4;
            CountryCombo.SelectedIndexChanged += CountryCombo_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(CountryCombo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(StateCombo);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox StateCombo;
        private Label label1;
        private Label label2;
        private ComboBox CountryCombo;
    }
}
