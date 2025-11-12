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
    public partial class frmSeason : MaterialForm
    {
        OleDbCommand cmd;
        OleDbConnection con;
        public frmSeason()
        {
            InitializeComponent();
        }

        private void frmSeason_Load(object sender, EventArgs e)
        {
            getData();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            con = Connect.ConnectToDatabase();
            using (con)
            {

                string sql = "insert into Season ([Year],Start_Date,End_Date,ReqularSeasonStandings,PlayOffBracket)values(?,?,?,?,?)";
                cmd = new OleDbCommand(sql, con);
                cmd.Parameters.AddWithValue("@Year", Convert.ToInt32(txtYear.Text));
                cmd.Parameters.AddWithValue("@Start_Date", dtStartDate.Value.Date);
                cmd.Parameters.AddWithValue("@End_Date", dtEndDate.Value.Date);
                cmd.Parameters.AddWithValue("@ReqularSeasonStandings", txtRgs.Text);
                cmd.Parameters.AddWithValue("@PlayOffBracket", txtPls.Text);
                cmd.ExecuteNonQuery();

                txtRgs.Text = "";
                txtRgs.Text = "";
                MessageBox.Show("Season Added Sucessfully");
                getData();
                con.Close();
            }
        }
        private void getData()
        {
            con = Connect.ConnectToDatabase();
            DataSet ds = new DataSet();

            string strquery = "SELECT * FROM Season";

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
        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
