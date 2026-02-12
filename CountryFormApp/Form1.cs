namespace CountryFormApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CountryCombo.Items.Insert(0, "--- Select an item ---");
            CountryCombo.SelectedIndex = 0;
            CountryCombo.Items.Add("India");
            CountryCombo.Items.Add("Nepal");
            CountryCombo.Items.Add("Bhutan");
        }

        private void CountryCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            StateCombo.Items.Clear();
            StateCombo.Items.Insert(0, "--- Select an item ---");
            StateCombo.SelectedIndex = 0;
            if (CountryCombo.Text == "India")
            {
                StateCombo.Items.Add("Tamil Nadu");
                StateCombo.Items.Add("Karnataka");
                StateCombo.Items.Add("Kerala");
            }
            else if (CountryCombo.Text == "Nepal")
            {
                StateCombo.Items.Add("Bagmati");
                StateCombo.Items.Add("Madhesh");
                StateCombo.Items.Add("Gandaki");
            }
            else if (CountryCombo.Text == "Bhutan")
            {
                StateCombo.Items.Add("Chhukha");
                StateCombo.Items.Add("Gasa");
                StateCombo.Items.Add("Mongar ");
            }
        }
   }
}
