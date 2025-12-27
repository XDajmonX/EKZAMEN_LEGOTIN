using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace EKZAMEN_LEGOTIN
{
    public partial class Form1 : Form
    {
        DataSet ds;
        SqlDataAdapter adapter;
        SqlCommandBuilder commandBuilder;
        string connectionString = @"Data Source=sbd\mssql;Initial Catalog=EKZ_Legotin;Integrated Security=True";
        

        public Form1()
        {
            InitializeComponent();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AllowUserToAddRows = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT Distinct Brand FROM Buses order by Brand";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                adapter = new SqlDataAdapter(sql, connection);

                ds = new DataSet();
                adapter.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string sql = "select Trips.Date_of_trip,SUM(Trips.Sell_tickets * Routes.cost) as Profit from drivers\r\n\r\ninner join Trips on drivers.ID_Driver = Trips.Driver_ID\r\ninner join Routes on Trips.Route_ID = Routes.ID_Route\r\n\r\nGroup by Trips.Date_of_trip\r\n\r\n\r\n";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                adapter = new SqlDataAdapter(sql, connection);

                ds = new DataSet();
                adapter.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string sql = "select top 3 drivers.Name,SUM(Routes.cost*Trips.Sell_tickets) as Profit_from_driver from drivers\r\n\r\ninner join Trips on drivers.ID_Driver = Trips.Driver_ID\r\ninner join Routes on Trips.Route_ID = Routes.ID_Route\r\n\r\ngroup by Drivers.Name\r\norder by Profit_from_driver\r\n\r\ndesc\r\n";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                adapter = new SqlDataAdapter(sql, connection);

                ds = new DataSet();
                adapter.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
            }
        }
    }
}
