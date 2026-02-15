using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgroFarm
{
    public partial class FormSellProducts : Form
    {

        private FormAdmin admin;
        private FormManager manager;
        private DataAccess Da { get; set; }
        private string customerId = " ";
        private int countCustomerIdGenarate = 0;
        private double quantity;
        private double availableUnit;
        private string mobile = "0000";
        private double price;
        private double soldQuantity;
        private string soldProductName;
        private double originalAmount = 0;
        private double totalAmount = 0;
        int numberOfAddingItems = 0;
        public FormSellProducts()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridViewProductInfo();

        }
        public FormSellProducts(FormAdmin fa)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridViewProductInfo();
            this.admin = fa;
            // this.AutoCustomerIdGenerate();
        }

        public FormSellProducts(FormManager fm)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridViewProductInfo();
            this.manager = fm;
            // this.AutoCustomerIdGenerate();
        }
        public FormSellProducts(FormAdmin fa, FormManager fm)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridViewProductInfo();
            this.admin = fa;
            this.manager = fm;
            // this.AutoCustomerIdGenerate();
        }

        private void PopulateGridViewProductInfo(string sql = "select * from ProductInfo;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvProductInfo.AutoGenerateColumns = false;
            this.dgvProductInfo.DataSource = ds.Tables[0];

            this.dgvProductInfo.ClearSelection();

        }
        private void PopulateGridViewSoldProduct(string sql)
        {

            var ds = this.Da.ExecuteQuery(sql);
            this.dgvSoldProduct.AutoGenerateColumns = false;
            this.dgvSoldProduct.DataSource = ds.Tables[0];

            this.dgvProductInfo.ClearSelection();

        }
        private void AutoCustomerIdGenerate()
        {

            var query = "select max(CustomerId) from Customer;";
            var dt = this.Da.ExecuteQueryTable(query);


            var oldId = dt.Rows[0][0].ToString();
            if (!string.IsNullOrEmpty(oldId))
            {
                var s = oldId.Split('-');
                var temp = Convert.ToInt32(s[1]);
                var newId = "cust-" + (++temp).ToString("d3");
                customerId = newId;

                //this.txtCustomerId.Text = newId; 
            }
            else
            {
                // If there are no records, start from "cust-001"
                // this.txtCustomerId.Text = "cust-001";
                customerId = "cust-001";
            }

            var insertCustomer = "INSERT INTO Customer(CustomerId, CustomerName, Mobile, Date, TotalAmount) VALUES ('" + customerId + "', '', '', '" + DateTime.Now.ToString("yyyy-MM-dd") + "', 0);";

            try
            {
                this.Da.ExecuteDMLQuery(insertCustomer);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating new customer: " + ex.Message);
            }
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM ProductInfo WHERE P_NAME LIKE '%" + this.txtSearch.Text + "%'   OR CATEGORY LIKE '%" + this.txtSearch.Text + "%';";
            this.PopulateGridViewProductInfo(sql);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM ProductInfo WHERE P_NAME LIKE '%" + this.txtSearch.Text + "%'   OR CATEGORY LIKE '%" + this.txtSearch.Text + "%';";
            this.PopulateGridViewProductInfo(sql);
        }



        private void dgvProductInfo_DoubleClick(object sender, EventArgs e)
        {
            this.txtName.Text = this.dgvProductInfo.CurrentRow.Cells["P_NAME"].Value.ToString();
            this.txtPrice.Text = this.dgvProductInfo.CurrentRow.Cells["Price_Per_Unit"].Value.ToString();
            this.txtAvailableUnit.Text = this.dgvProductInfo.CurrentRow.Cells["QUANTITY"].Value.ToString();
            availableUnit = Convert.ToDouble(this.txtAvailableUnit.Text);
            //this.txtQuantity.Text = "1";
            quantity = Convert.ToDouble(this.dgvProductInfo.CurrentRow.Cells["QUANTITY"].Value.ToString());


        }

        private void btnAdd_Click(object sender, EventArgs e)
        {


            if (countCustomerIdGenarate < 1)
            {
                this.AutoCustomerIdGenerate();
                countCustomerIdGenarate++;
            }

            // Parse quantity and price
            if (string.IsNullOrEmpty(this.txtQuantity.Text) || !double.TryParse(this.txtQuantity.Text, out double soldQuantity))
            {
                MessageBox.Show("Invalid quantity!");
                this.txtQuantity.Clear();
                return;
            }
            else if (Convert.ToDouble(this.txtQuantity.Text) > availableUnit)
            {
                MessageBox.Show("Not enough stock available!");
                this.txtQuantity.Text = "";
                return;
            }

            // Calculate line amount
            //price = soldQuantity * Convert.ToDouble(this.txtPrice.Text);

            var productName = this.txtName.Text;

            try
            {

                var checkExistSql = "select count(*) from SoldProduct where ProductName = '" + this.txtName.Text + "' AND CustomerId = '" + customerId + "';";

                var dt = Da.ExecuteQueryTable(checkExistSql);
                int exists = Convert.ToInt32(dt.Rows[0][0]);

                if (exists > 0)
                {

                    var getPreviousQtySql = "select Quantity from SoldProduct where ProductName = '" + productName + "' AND CustomerId = '" + customerId + "';";
                    var prevQtyDt = Da.ExecuteQueryTable(getPreviousQtySql);
                    decimal prevQty = Convert.ToDecimal(prevQtyDt.Rows[0][0]);

                    var getPreviousQtyFromProductInfo = "select Quantity from ProductInfo where P_Name = '" + productName + "';";
                    var prevQtyData = Da.ExecuteQueryTable(getPreviousQtyFromProductInfo);
                    decimal prevQtyProductinfo = Convert.ToDecimal(prevQtyData.Rows[0][0]);

                    decimal newQtyInProductInfo = prevQtyProductinfo + prevQty;

                    //var deleteSql = "DELETE FROM SoldProduct WHERE ProductName = '" + this.txtName.Text + "' AND CustomerId = '" + customerId + "';";
                    // Da.ExecuteDMLQuery(deleteSql);
                    var updateSoldProductSql = "update SoldProduct SET Quantity = " + this.txtQuantity.Text + ", Price = " + (soldQuantity * Convert.ToDouble(this.txtPrice.Text)) + " WHERE ProductName = '" + this.txtName.Text + "' AND CustomerId = '" + customerId + "';";
                    Da.ExecuteDMLQuery(updateSoldProductSql);
                    decimal newQuantityAfterSelling = newQtyInProductInfo - Convert.ToDecimal(this.txtQuantity.Text);
                    var updateProductInfoUndoSql = "update ProductInfo SET Quantity = " + newQuantityAfterSelling + " WHERE P_NAME = '" + this.txtName.Text + "';";
                    Da.ExecuteDMLQuery(updateProductInfoUndoSql);


                    




                }
                else
                {
                    quantity = quantity - Convert.ToDouble(this.txtQuantity.Text);
                    price = soldQuantity * Convert.ToDouble(this.txtPrice.Text);

                    var sql = "update ProductInfo SET Quantity = " + this.quantity + " WHERE P_NAME = '" + this.txtName.Text + "';";
                    Da.ExecuteDMLQuery(sql);
                    var increaseId = "select max(Id) FROM SoldProduct;";
                    var dttt = this.Da.ExecuteQueryTable(increaseId);

                    int maxId = Convert.ToInt32(dttt.Rows[0][0]);

                    int newId = maxId + 1;

                    var insertSoldProduct = "insert into SoldProduct (Id, ProductName, Quantity, Price, CustomerId, Mobile, Date) " + "VALUES (" + newId + ", '" + this.txtName.Text + "', " + this.txtQuantity.Text + ", " + this.price + ", '" + this.customerId + "', '" + this.mobile + "', '" + DateTime.Now.ToString("yyyy-MM-dd") + "');";
                    Da.ExecuteDMLQuery(insertSoldProduct);
                    numberOfAddingItems++;

                }


                this.PopulateGridViewProductInfo();
                this.PopulateGridViewSoldProduct("select * from SoldProduct where CustomerId = '" + this.customerId + "';");

                this.txtName.Clear();
                this.txtPrice.Clear();
                this.txtAvailableUnit.Clear();
                this.txtQuantity.Clear();


                CalculateTotal();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }





            

        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (numberOfAddingItems > 0)
            {


                if (dgvSoldProduct.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }

                DialogResult dr = MessageBox.Show("Are you sure you want to delete this sale?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.No)
                    return;

                try
                {

                    var getStockSql = "select quantity FROM ProductInfo WHERE P_NAME = '" + this.soldProductName + "';";
                    var dtStock = this.Da.ExecuteQueryTable(getStockSql);

                    double currentStock = Convert.ToDouble(dtStock.Rows[0]["QUANTITY"]);

                    double restoredStock = currentStock + this.soldQuantity;

                    var updateStockSql = "update ProductInfo SET Quantity = " +
                                         restoredStock.ToString(System.Globalization.CultureInfo.InvariantCulture) +
                                         " where P_NAME = '" + this.soldProductName + "';";
                    this.Da.ExecuteDMLQuery(updateStockSql);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating stock: " + ex.Message);
                    return;
                }

                try
                {

                    var deleteSql = "Delete from SoldProduct where CustomerId = '" + this.customerId +
                                    "' and ProductName = '" + this.soldProductName + "';";
                    this.Da.ExecuteDMLQuery(deleteSql);

                    MessageBox.Show("Sale deleted and stock restored successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    this.PopulateGridViewProductInfo();
                    this.PopulateGridViewSoldProduct("select * from SoldProduct where CustomerId = '" + this.customerId + "';");
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting sale: " + ex.Message);
                }
                
                numberOfAddingItems--;
                CalculateTotal();
            }
            else
            {
                var deleteCustomerSql = "Delete from Customer WHERE CustomerId = '" + customerId + "';";
                Da.ExecuteDMLQuery(deleteCustomerSql);

                var deleteSoldProductsSql = "Delete FROM SoldProduct WHERE CustomerId = '" + customerId + "';";
                Da.ExecuteDMLQuery(deleteSoldProductsSql);
                countCustomerIdGenarate = 0;

                MessageBox.Show("No items to delete!", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                customerId = " ";

            }
        }

        private void dgvSoldProduct_DoubleClick(object sender, EventArgs e)
        {
            //i_dSoldProduct = Convert.ToInt32(this.dgvSoldProduct.CurrentRow.Cells["Id"].Value);

            soldQuantity = Convert.ToDouble(this.dgvSoldProduct.CurrentRow.Cells["Quantity_"].Value);

            soldProductName = this.dgvSoldProduct.CurrentRow.Cells["ProductName"].Value.ToString();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

           
            if (numberOfAddingItems > 0)
            {
               
                DialogResult dr = MessageBox.Show("Are you sure that you want to cancel this selling?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.No)
                    return;

                
                try
                {
                    var deleteCustomerSql = "Delete from Customer where CustomerId = '" + customerId + "';";
                    Da.ExecuteDMLQuery(deleteCustomerSql);

                    var deleteSoldProductsSql = "Delete from SoldProduct where CustomerId = '" + customerId + "';";
                    Da.ExecuteDMLQuery(deleteSoldProductsSql);

                  
                    customerId = " ";

                  
                    if (this.admin != null)
                    {
                        this.admin.Show();
                        this.Close();  
                    }
                    else if (this.manager != null)
                    {
                        this.manager.Show();
                        this.Close();  // Close current form
                    }
                   
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while canceling the sale: " + ex.Message);
                }
            }
            else
            {
               
                if (this.admin != null)
                {
                    this.admin.Show();
                    this.Close(); 
                }
                else if (this.manager != null)
                {
                    this.manager.Show();
                    this.Close(); 
                }
                
            }
        }



        private void btnAddDiscount_Click(object sender, EventArgs e)
        {
            ApplyDiscount();
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            if (numberOfAddingItems == 0)
            {
                MessageBox.Show("No products added for billing!");

                return;
            }
            else
            {
                FormCustomer customer = new FormCustomer(customerId, totalAmount, this, admin, manager);
                customer.Show();
                this.Hide();
                countCustomerIdGenarate = 0;
            }
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            string amount = this.txtQuantity.Text;
            // Remove invalid characters
            this.txtQuantity.Text = new string(amount.Where(ch => ch >= '0' && ch <= '9').ToArray());
            this.txtQuantity.SelectionStart = this.txtQuantity.Text.Length;
            return;
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            ApplyDiscount();
        }

        private void ApplyDiscount()
        {
            double discountPercent = 0;

            if (!double.TryParse(txtDiscount.Text, out discountPercent))
            {
                lblPayable.Text = "Invalid discount!";
                return;
            }
            if (discountPercent < 1 || discountPercent > 100)
            {
                lblPayable.Text = "Discount must be between 1% and 100%!";
                return;
            }

            double payableAmount = originalAmount * (1 - discountPercent / 100);
            totalAmount = payableAmount;

            this.lblPayable.Text = "Payable Amount : " + payableAmount.ToString("0.00");
        }

        private void CalculateTotal()
        {
            if (numberOfAddingItems > 0)
            {
                var addsql = "Select sum(Price) as TotalAmount from SoldProduct where CustomerId = '" + customerId + "';";
                var dataOfAdd = this.Da.ExecuteQuery(addsql);
                originalAmount = Convert.ToDouble(dataOfAdd.Tables[0].Rows[0]["TotalAmount"]);
                totalAmount = originalAmount;
                this.lblTotalAmount.Text = totalAmount.ToString() + " Tk";
            }
            }

        private void FormSellProducts_FormClosed(object sender, FormClosedEventArgs e)
        {
           // Application.Exit();

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FormSellProducts_Load(object sender, EventArgs e)
        {

        }
    }
}
