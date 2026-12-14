namespace trafic_light_Project
{
   partial class ctrlTraficLight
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
            components = new System.ComponentModel.Container();
            splitContainer1 = new SplitContainer();
            pbLight = new PictureBox();
            lblCountDown = new Label();
            LightTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLight).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.CausesValidation = false;
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.IsSplitterFixed = true;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Margin = new Padding(4, 5, 4, 5);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(pbLight);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(lblCountDown);
            splitContainer1.Size = new Size(75, 226);
            splitContainer1.SplitterDistance = 181;
            splitContainer1.SplitterWidth = 2;
            splitContainer1.TabIndex = 1;
            // 
            // pbLight
            // 
            pbLight.Dock = DockStyle.Fill;
            pbLight.Image = Properties.Resources.Red;
            pbLight.Location = new Point(0, 0);
            pbLight.Margin = new Padding(4, 5, 4, 5);
            pbLight.Name = "pbLight";
            pbLight.Size = new Size(75, 181);
            pbLight.SizeMode = PictureBoxSizeMode.Zoom;
            pbLight.TabIndex = 1;
            pbLight.TabStop = false;
            // 
            // lblCountDown
            // 
            lblCountDown.Dock = DockStyle.Fill;
            lblCountDown.Font = new Font("Gill Sans MT", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCountDown.ForeColor = Color.Red;
            lblCountDown.Location = new Point(0, 0);
            lblCountDown.Margin = new Padding(4, 0, 4, 0);
            lblCountDown.Name = "lblCountDown";
            lblCountDown.Size = new Size(75, 43);
            lblCountDown.TabIndex = 0;
            lblCountDown.Text = "??";
            lblCountDown.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LightTimer
            // 
            LightTimer.Interval = 1000;
            LightTimer.Tick += LightTimer_Tick;
            // 
            // ctrlTraficLight
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(splitContainer1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "ctrlTraficLight";
            Size = new Size(75, 226);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbLight).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.PictureBox pbLight;
        private System.Windows.Forms.Label lblCountDown;
        private System.Windows.Forms.Timer LightTimer;
    }
}
