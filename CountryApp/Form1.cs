using Microsoft.Data.SqlClient;
using System.Data;
using System.Net.NetworkInformation;
namespace CountryApp
{
    public partial class Form1 : Form
    {
        string connectionString = "Server=DESKTOP-GRHJ9MG\\SQLEXPRESS;Database=CountryApp;Integrated Security=SSPI;TrustServerCertificate=True;";
        public Form1()
        {
            InitializeComponent();
        }
        private void CountryCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string countryID = Convert.ToString(StateCombo.SelectedIndex);
            if (CountryCombo.SelectedValue != null)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT StateID, StateName FROM State WHERE CountryID = @CountryID";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@CountryID", countryID);

                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    StateCombo.DataSource = dt;
                    StateCombo.DisplayMember = "StateName";
                    StateCombo.ValueMember = "StateID";
                }
            }
        }
        private void FillCountries()
        {
            // using SqlConnection con = System.Configuration.ConfigurationManager.ConnectionStrings("DBCS").ConnectionString;
            // using (SqlConnection con = new SqlConnection("CountryDBCS"))
            string connectionString = "Server=DESKTOP-GRHJ9MG\\SQLEXPRESS;Database=CountryApp;Integrated Security=SSPI;TrustServerCertificate=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataAdapter sda = new SqlDataAdapter("SELECT CountryID, CountryName FROM Country", connectionString);
                DataTable dt = new DataTable();
                sda.Fill(dt);
               
                CountryCombo.DataSource = dt;
                CountryCombo.DisplayMember = "CountryName";
                CountryCombo.ValueMember = "CountryID";
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            FillCountries();
        }
    }
}
