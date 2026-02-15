using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgroFarm
{
    public partial class FormAdmin : Form
    {
        private FormLogin fl;
        public FormAdmin()
        {
            InitializeComponent();
        }

        public FormAdmin(string name, FormLogin fl) : this()
        {
            //this.lblInfo.Text += name.ToUpper();
            this.lblWelcome.Text = "Welcome, " + name;
            this.fl = fl;
        }
        public FormAdmin(string name) : this()
        {
            //this.lblInfo.Text += name.ToUpper();
            this.lblWelcome.Text = "Welcome, " + name;
          
        }
        private void FormAdmin_Load(object sender, EventArgs e)
        {

        }

        private void btnAdminLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormLogin login = new FormLogin();
            login.Show();
        }

        private void FormAdmin_FormClosed(object sender, FormClosedEventArgs e)
        {
           // Application.Exit();
        }



        private void btnProduct_Click(object sender, EventArgs e)
        {
            FormProductInfo abc =new FormProductInfo(this);
            abc.Show();
            this.Hide();
        }

        private void btnSellProducts_Click(object sender, EventArgs e)
        {
            FormSellProducts abc = new FormSellProducts(this);
            abc.Show();
            this.Hide();

        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            FormSalesReport abc = new FormSalesReport(this);
            abc.Show();
            this.Hide();
        }

        private void btnManageUser_Click(object sender, EventArgs e)
        {
            FormManageUsers abc = new FormManageUsers(this);
            abc.Show();
            this.Hide();
        }

        private void btnAdminLogout_Click_1(object sender, EventArgs e)
        {
            this.fl.Show(); 
            this.Close();
        }

        private void btnManageUser_Click_1(object sender, EventArgs e)
        {
            FormManageUsers abc = new FormManageUsers(this);
            abc.Show();
            this.Hide();
        }
    }
}
