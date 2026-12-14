namespace trafic_light_Project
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
            ctrlTraficLight1 = new ctrlTraficLight();
            SuspendLayout();
            // 
            // ctrlTraficLight1
            // 
            ctrlTraficLight1.BackColor = Color.White;
            ctrlTraficLight1.Location = new Point(87, 29);
            ctrlTraficLight1.Margin = new Padding(4, 5, 4, 5);
            ctrlTraficLight1.Name = "ctrlTraficLight1";
            ctrlTraficLight1.Size = new Size(94, 282);
            ctrlTraficLight1.TabIndex = 0;
            ctrlTraficLight1.RedLightOn += ctrlTraficLight1_RedLightOn;
            ctrlTraficLight1.OrangeLightOn += ctrlTraficLight1_OrangeLightOn;
            ctrlTraficLight1.GreenLightOn += ctrlTraficLight1_GreenLightOn;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ctrlTraficLight1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ctrlTraficLight ctrlTraficLight1;
    }
}
