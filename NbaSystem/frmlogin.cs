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
using MaterialSkin;
using MaterialSkin.Controls;
namespace NbaSystem
{
    public partial class frmlogin : MaterialForm
    {
        OleDbConnection con;
        OleDbCommand cmd;
        public frmlogin()
        {
            InitializeComponent();
            MaterialSkinManager materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;

            // Configure color schema
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Blue400, Primary.Blue500,
                Primary.Blue500, Accent.LightBlue200,
                TextShade.WHITE
            );


        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            

            con = Connect.ConnectToDatabase();
            OleDbDataReader dr = null;

            OleDbCommand command = new OleDbCommand("SELECT * from  Login where Username='" + txtusername.Text + "' and Password='"+ txtpassword.Text +"' ", con);
            dr = command.ExecuteReader();
            if (dr.Read())
            {                
                frmmain fr = new frmmain();
                fr.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Wrong Login details");
                return ;
            }
            con.Close();
           
       
            
          
        }

        private void frmlogin_Load(object sender, EventArgs e)
        {
            txtusername.Text = "Admin";
            txtpassword.Text = "1234";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
