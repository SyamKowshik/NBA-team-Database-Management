using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NbaSystem
{
    public partial class frmmain : MaterialForm
    {
        public frmmain()
        {
            InitializeComponent();
        }

        private void frmmain_Load(object sender, EventArgs e)
        {

        }

        private void employerToolStripMenuItem_Click(object sender, EventArgs e)
        {
           employer employer = new employer();
            employer.ShowDialog();

        }

        private void teamToolStripMenuItem_Click(object sender, EventArgs e)
        {
           Team team = new Team();
           team.ShowDialog();
        }

        private void playerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPlayer frmPlayer = new frmPlayer();
            frmPlayer.ShowDialog();
        }

        private void contractToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmContract frmContract = new frmContract();
            frmContract.ShowDialog();
        }

        private void frmmain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void seasonToolStripMenuItem_Click(object sender, EventArgs e)
        {
           frmSeason frmSeason = new frmSeason();
            frmSeason.ShowDialog();
        }

        private void matchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            match match  = new match();
            match.ShowDialog();
        }

        private void awardsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            award award = new award();
            award.ShowDialog();
        }

        private void invoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInvoice frmInvoice = new frmInvoice();
            frmInvoice.ShowDialog();
        }

        private void transactionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTransaction frmTransaction = new frmTransaction();
            frmTransaction.ShowDialog();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
