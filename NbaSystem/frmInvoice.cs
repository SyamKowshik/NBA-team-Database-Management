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
    public partial class frmInvoice : MaterialForm
    {
        OleDbCommand cmd;
        OleDbConnection con;
        public frmInvoice()
        {
            InitializeComponent();
        }

        private void frmInvoice_Load(object sender, EventArgs e)
        {
            getData();
            loadEmployer();
            loadPlayer();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            con = Connect.ConnectToDatabase();
            using (con)
            {

                string sql = "insert into Invoice (Employer_ID,Player_ID,[Date],Total_Amount)values(?,?,?,?)";
                cmd = new OleDbCommand(sql, con);
                cmd.Parameters.AddWithValue("@Employer_ID", cbEmployer.SelectedValue);
                cmd.Parameters.AddWithValue("@Player_ID", cbPlayer.SelectedValue);               
                cmd.Parameters.AddWithValue("@Date", dtStartDate.Value.Date);                
                cmd.Parameters.AddWithValue("@Total_Amount", Convert.ToInt32(txtAmt.Text));
                cmd.ExecuteNonQuery();

                txtAmt.Text = "";
                MessageBox.Show("Invoice Created Sucessfully");
                getData();
                con.Close();
            }
        }
        private void getData()
        {
            con = Connect.ConnectToDatabase();
            DataSet ds = new DataSet();

            string strquery = "SELECT * FROM Invoice";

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
        private void loadEmployer()
        {
            try
            {
                cbEmployer.Items.Clear();
                con = Connect.ConnectToDatabase();

                using (con)
                {

                    string query = "SELECT Employer_ID,[Name] from  Employer";
                    OleDbDataAdapter da = new OleDbDataAdapter(query, con);

                    DataSet ds = new DataSet();
                    da.Fill(ds, "emp");

                    cbEmployer.DisplayMember = "Name";
                    cbEmployer.ValueMember = "Employer_ID";
                    cbEmployer.DataSource = ds.Tables["emp"];
                    con.Close();
                }
            }



            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
