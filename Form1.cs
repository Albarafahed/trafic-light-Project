namespace trafic_light_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ctrlTraficLight1.Start();

        }

        private void ctrlTraficLight1_RedLightOn(object sender, trafic_light_Project.ctrlTraficLight.TraficLightEventArgs e)
        {
            MessageBox.Show(e.CurrentLight.ToString());
        }

        private void ctrlTraficLight1_OrangeLightOn(object sender, trafic_light_Project.ctrlTraficLight.TraficLightEventArgs e)
        {
            MessageBox.Show(e.CurrentLight.ToString());
        }

        private void ctrlTraficLight1_GreenLightOn(object sender, trafic_light_Project.ctrlTraficLight.TraficLightEventArgs e)
        {
            MessageBox.Show(e.CurrentLight.ToString());
        }
    }
}
