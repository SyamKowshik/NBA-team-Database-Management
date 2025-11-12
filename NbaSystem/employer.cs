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
    public partial class employer : MaterialForm
    {
        OleDbCommand cmd;
        OleDbConnection con;
        public employer()
        {
            InitializeComponent();
        }

        private void employee_Load(object sender, EventArgs e)
        {
            getData();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            con = Connect.ConnectToDatabase();
            using (con)
            {

                string sql = "insert into Employer ([Name],Email,Phone_number,Rank,Shift,Payrate)values(?,?,?,?,?,?)";
                cmd = new OleDbCommand(sql, con);
                cmd.Parameters.AddWithValue("@Name", txtFname.Text);
                cmd.Parameters.AddWithValue("@Email", txtemail.Text );
                cmd.Parameters.AddWithValue("@Phone_number", txtPhone.Text);
                cmd.Parameters.AddWithValue("@Rank", txtRank.Text);
                cmd.Parameters.AddWithValue("@Shift", txtShift.Text);
                cmd.Parameters.AddWithValue("@Payrate", Convert.ToInt32(txtPayrate.Text));
                cmd.ExecuteNonQuery();

                txtFname.Text = "";
                txtPhone.Text = "";
                txtRank.Text = "";
                txtShift.Text = "";
                MessageBox.Show("Employer Added Sucessfully");
                getData();
                con.Close();
            }
        }
        private void getData()
        {
            con = Connect.ConnectToDatabase();
            DataSet ds = new DataSet();

            string strquery = "SELECT * FROM Employer";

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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
         }
}
