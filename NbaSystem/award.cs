using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NbaSystem
{
    public partial class award : MaterialForm
    {
        OleDbCommand cmd;
        OleDbConnection con;
        public award()
        {
            InitializeComponent();
        }

        private void award_Load(object sender, EventArgs e)
        {
            getData();
            loadPlayer();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            con = Connect.ConnectToDatabase();
            using (con)
            {

                string sql = "insert into Awards (Player_ID,Award_Name,Award_Year)values(?,?,?)";
                cmd = new OleDbCommand(sql, con);
                cmd.Parameters.AddWithValue("@Team_ID", cbPlayer.SelectedValue);
                cmd.Parameters.AddWithValue("@Award_Name", txtName);          
                cmd.Parameters.AddWithValue("@Award_Year", txtYr.Text);

                cmd.ExecuteNonQuery();

                txtName.Text = "";
                MessageBox.Show("Award Added Sucessfully");
                getData();
                con.Close();
            }
        }
        private void getData()
        {
            con = Connect.ConnectToDatabase();
            DataSet ds = new DataSet();

            string strquery = "SELECT * FROM Awards";

            using (con)
            {
                using (cmd = new OleDbCommand(strquery, con))
                {
                    OleDbDataAdapter Da = new OleDbDataAdapter(cmd);
                    Da.Fill(ds, "Table1");
                }
            }


            dataGridView1.DataSource = ds.Tables["Table1"].DefaultView;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void loadPlayer()
        {
            try
            {
                cbPlayer.Items.Clear();
                con = Connect.ConnectToDatabase();

                using (con)
                {

                    string query = "SELECT Player_ID,[Name] from  Player";
                    OleDbDataAdapter da = new OleDbDataAdapter(query, con);

                    DataSet ds = new DataSet();
                    da.Fill(ds, "p");

                    cbPlayer.DisplayMember = "Name";
                    cbPlayer.ValueMember = "Player_ID";
                    cbPlayer.DataSource = ds.Tables["p"];
                    con.Close();
                }
            }



            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
