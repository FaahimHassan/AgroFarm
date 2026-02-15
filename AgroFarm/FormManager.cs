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
    public partial class FormManager : Form
    {
       private FormLogin fl;
        public FormManager()
        {
            InitializeComponent();
        }
        public FormManager(string name, FormLogin fl) : this()
        {
            // this.lblInfo.Text += name.ToUpper();
            this.lblWelcome.Text = "Welcome, " + name;
            this.fl = fl;
        }
        public FormManager(string name) : this()
        {
            // this.lblInfo.Text += name.ToUpper();
            this.lblWelcome.Text = "Welcome, " + name;
           
        }

        private void FormManager_Load(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.fl.Show();
            

            this.Hide();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormManager_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.fl.Close();
        }

        private void btnSellProducts_Click(object sender, EventArgs e)
        {
            FormSellProducts abc = new FormSellProducts(this);
            abc.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
