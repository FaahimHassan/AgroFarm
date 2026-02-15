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
    public partial class FormCustomer : Form
    {
        private FormAdmin admin;
        private FormManager manager;
        private DataAccess Da { set; get; }
        private FormSellProducts fl;
        private string customerId;
        private double amount;
        private string ID;

        public FormCustomer()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }
        public FormCustomer(string id,double amount,FormSellProducts fl,FormAdmin admin,FormManager manager)
        {
            InitializeComponent();
            this.customerId = id;
            this.amount = amount;
            this.fl = fl;
            this.admin = admin;
            this.manager = manager;
            this.Da = new DataAccess();

            ID = id;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the customer's name!");
                txtName.Focus();
                return;
            }

          
            if (string.IsNullOrWhiteSpace(txtMobile.Text))
            {
                MessageBox.Show("Please enter the mobile number!");
                txtMobile.Focus();
                return;
            }
            string name = this.txtName.Text;
            try
            {
                var sql1 = "UPDATE Customer SET CustomerName = '" + this.txtName.Text +
                           "', Mobile = '" + this.txtMobile.Text +
                           "', Date = '" + DateTime.Now.ToString("yyyy-MM-dd") +
                           "', TotalAmount = " + this.amount +
                           " WHERE CustomerId = '" + this.customerId + "';";
                this.Da.ExecuteDMLQuery(sql1);

                var sqlDate = "SELECT Date FROM Customer WHERE CustomerId = '" + this.customerId + "';";
                var dtDate = this.Da.ExecuteQueryTable(sqlDate);
                string customerDate = dtDate.Rows[0]["Date"].ToString();

                var sql = "SELECT ProductName, Quantity, Price FROM SoldProduct WHERE CustomerId = '" + this.customerId + "';";
                var dt = this.Da.ExecuteQueryTable(sql);

                StringBuilder sb = new StringBuilder();

                sb.AppendLine("Purchased by : " + name);
                sb.AppendLine("Date         : " + customerDate);
                sb.AppendLine();

                double totalPrice = 0;

                foreach (DataColumn col in dt.Columns)
                {
                    sb.Append(col.ColumnName + "\t");
                }
                sb.AppendLine();

                foreach (DataRow row in dt.Rows)
                {
                    foreach (var item in row.ItemArray)
                    {
                        sb.Append(item.ToString() + "\t");
                    }
                    sb.AppendLine();

                    totalPrice += Convert.ToDouble(row["Quantity"]) * Convert.ToDouble(row["Price"]);
                }

                sb.AppendLine();
                sb.AppendLine("Total Price: " + amount);

                MessageBox.Show(sb.ToString(), "Customer Invoice");
                this.Hide();
                FormSellProducts sellProducts = new FormSellProducts(admin,manager);
                 sellProducts.Show();
                //this.fl.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            
        }


        
        bool flag = false;

        private void txtMobile_TextChanged(object sender, EventArgs e)
        {
            string phone = this.txtMobile.Text;

            // Check each character: Must be >= '0' and <= '9'
            foreach (char c in phone)
            {
                if (c < '0' || c > '9')
                {
                    this.txtMobile.ForeColor = Color.Red;
                    this.lblInvalidPhone.Visible = true;
                    this.lblInvalidPhone.Text = "Only numbers are allowed.";
                    tickPicture2.Visible = false;
                    crossPicture2.Visible = true;
                    flag = false;

                    // Remove invalid characters
                    this.txtMobile.Text = new string(phone.Where(ch => ch >= '0' && ch <= '9').ToArray());
                    this.txtMobile.SelectionStart = this.txtMobile.Text.Length;
                    return;
                }
            }

            // Check if phone number is exactly 11 characters
            if (phone.Length != 11)
            {
                this.txtMobile.ForeColor = Color.Red;
                this.lblInvalidPhone.Visible = true;
                this.lblInvalidPhone.Text = "Phone number must be exactly 11 digits.";
                tickPicture2.Visible = false;
                crossPicture2.Visible = true;
                flag = false;
                return;
            }

            // Check if phone number starts with '01'
            if (phone[0] != '0' || phone[1] != '1')
            {
                this.txtMobile.ForeColor = Color.Red;
                this.lblInvalidPhone.Visible = true;
                this.lblInvalidPhone.Text = "Phone number must start with '01'.";
                tickPicture2.Visible = false;
                crossPicture2.Visible = true;
                flag = false;
                return;
            }

            // If valid
            this.txtMobile.ForeColor = Color.Green;
            this.lblInvalidPhone.Visible = false;
            tickPicture2.Visible = true;
            crossPicture2.Visible = false;
            flag = true;
        }

        
        private void FormCustomer_FormClosed(object sender, FormClosedEventArgs e)
        {
           // Application.Exit();
        }
    }
}
