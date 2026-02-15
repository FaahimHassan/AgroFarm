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
    public partial class FormSalesReport : Form
    {
        private FormAdmin fa;
        private DataAccess Da { get; set; }
        public FormSalesReport()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridViewCustomer();
            this.PopulateGridViewSoldProduct();
            
        }
        public FormSalesReport(FormAdmin fa)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridViewCustomer();
            this.PopulateGridViewSoldProduct(); 
            this.fa = fa;
        }

        private void PopulateGridViewCustomer(string sql = "select * from Customer;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvCustomer.AutoGenerateColumns = false;
            this.dgvCustomer.DataSource = ds.Tables[0];
        }

        private void PopulateGridViewSoldProduct(string sql = "select * from SoldProduct;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvSoldProduct.AutoGenerateColumns = false;
            this.dgvSoldProduct.DataSource = ds.Tables[0];
        }


        

        private void button3_Click(object sender, EventArgs e)
        {
            this.fa.Show();
            this.Close();
        }

        private void txtSearchByName_TextChanged(object sender, EventArgs e)
        {
            string sql = "select * from Customer where CustomerName LIKE '%" + this.txtSearchByName.Text + "%' OR Mobile LIKE '%" + this.txtSearchByName.Text + "%' OR CustomerId LIKE '%" + this.txtSearchByName.Text + "%';";

            this.PopulateGridViewCustomer(sql);

        }

        private void btnSearchName_Click(object sender, EventArgs e)
        {
            string sql = "select * from Customer where CustomerName LIKE '%" + this.txtSearchByName.Text + "%' OR Mobile LIKE '%" + this.txtSearchByName.Text + "%' OR CustomerId LIKE '%" + this.txtSearchByName.Text + "%';";

            this.PopulateGridViewCustomer(sql);
        }

        private void txtSearchByMobile_TextChanged(object sender, EventArgs e)
        {
            string sql = "select * from Customer where Mobile LIKE '%" + this.txtSearchByMobile + "%';";
            this.PopulateGridViewCustomer(sql);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sql = "select * from Customer where Mobile LIKE '%" + this.txtSearchByMobile + "%';";
            this.PopulateGridViewCustomer(sql);
        }

       
        private void dgvCustomer_DoubleClick(object sender, EventArgs e)
        {
            this.txtCustomerId.Text = this.dgvCustomer.CurrentRow.Cells["CustomerID"].Value.ToString();
        }

        private void txtCustomerId_TextChanged(object sender, EventArgs e)
        {
            string sql = "select * from SoldProduct where CustomerID = '" + this.txtCustomerId.Text + "';";
            this.PopulateGridViewSoldProduct(sql);
        }

        //private void button2_Click(object sender, EventArgs e)
        //{
        //    string sql = "select * from SoldProduct where CustomerID = '" + this.txtCustomerId.Text + "';";
        //    this.PopulateGridViewSoldProduct(sql);
        //}

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.PopulateGridViewCustomer();
            this.PopulateGridViewSoldProduct();
        }

        private void FormSalesReport_FormClosed(object sender, FormClosedEventArgs e)
        {
           // Application.Exit();
        }
    }
}
