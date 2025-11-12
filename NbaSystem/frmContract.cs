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
using MaterialSkin.Controls;

namespace NbaSystem
{
    public partial class frmContract : MaterialForm
    {
        OleDbCommand cmd;
        OleDbConnection con;
        public frmContract()
        {
            InitializeComponent();
        }

        private void frmContract_Load(object sender, EventArgs e)
        {
            getData();
            loadPlayer();
            loadTeam();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            con = Connect.ConnectToDatabase();
            using (con)
            {

                string sql = "insert into Contract (Player_ID,Team_ID,Contract_StartDate,Contract_EndDate,Salary)values(?,?,?,?,?)";
                cmd = new OleDbCommand(sql, con);
                cmd.Parameters.AddWithValue("@Player_ID", cbPlayer.SelectedValue);
                cmd.Parameters.AddWithValue("@Team_ID", cbTeam.SelectedValue);
                cmd.Parameters.AddWithValue("@Contract_StartDate", dtStartDate.Value.Date);
                cmd.Parameters.AddWithValue("@Contract_EndDate", dtEndDate.Value.Date);
                cmd.Parameters.AddWithValue("@Salary", Convert.ToInt32(txtSalary.Text));
                cmd.ExecuteNonQuery();
                              
                txtSalary.Text = "";
                MessageBox.Show("Contract Added Sucessfully");
                getData();
                con.Close();
            }
        }
        private void getData()
        {
            con = Connect.ConnectToDatabase();
            DataSet ds = new DataSet();

            string strquery = "SELECT * FROM Contract";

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

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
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
        private void loadTeam()
        {
            try
            {
                cbTeam.Items.Clear();
                con = Connect.ConnectToDatabase();

                using (con)
                {

                    string query = "SELECT Team_ID,[Name] from  Team";
                    OleDbDataAdapter da = new OleDbDataAdapter(query, con);

                    DataSet ds = new DataSet();
                    da.Fill(ds, "team");

                    cbTeam.DisplayMember = "Name";
                    cbTeam.ValueMember = "Team_ID";
                    cbTeam.DataSource = ds.Tables["team"];
                    con.Close();
                }
            }



            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
