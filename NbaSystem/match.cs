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
    public partial class match : MaterialForm
    {
        OleDbCommand cmd;
        OleDbConnection con;
        public match()
        {
            InitializeComponent();
        }

        private void match_Load(object sender, EventArgs e)
        {
            getData();
            loadTeam();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            con = Connect.ConnectToDatabase();
            using (con)
            {

                string sql = "insert into Matchinformation ([Name],Team_ID,Category)values(?,?,?)";
                cmd = new OleDbCommand(sql, con);
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Team_ID", cbTeam.SelectedValue);
                cmd.Parameters.AddWithValue("@Category", txtCat.Text);
              
                cmd.ExecuteNonQuery();

                txtName.Text = "";
                MessageBox.Show("Match Added Sucessfully");
                getData();
                con.Close();
            }
        }
        private void getData()
        {
            con = Connect.ConnectToDatabase();
            DataSet ds = new DataSet();

            string strquery = "SELECT * FROM Matchinformation";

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
    }
}
