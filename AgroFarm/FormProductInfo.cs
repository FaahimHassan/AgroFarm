using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgroFarm
{

    public partial class FormProductInfo : Form
    {
        private FormAdmin fa;
        private DataAccess Da { get; set; }
        public FormProductInfo()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
            this.AutoIdGenerate();

        }
        public FormProductInfo(FormAdmin fa)
        {
            this.fa = fa;
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
            this.AutoIdGenerate();
        }
        private void PopulateGridView(string sql = "select * from ProductInfo;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvProductInfo.AutoGenerateColumns = false;
            this.dgvProductInfo.DataSource = ds.Tables[0];
        }
        private void AutoIdGenerate()
        {
            try
            {
                var query = "select max(ITEM_ID) from ProductInfo;";
                var dt = this.Da.ExecuteQueryTable(query);

                int newId = 101;

                if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    int oldId = Convert.ToInt32(dt.Rows[0][0]);
                    newId = oldId + 1;
                }

                txtId.Text = newId.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating ID: " + ex.Message);
            }
        }

        

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM ProductInfo WHERE P_NAME LIKE '%" + this.txtSearch.Text + "%'   OR CATEGORY LIKE '%" + this.txtSearch.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM ProductInfo WHERE P_NAME LIKE '%" + this.txtSearch.Text + "%'   OR CATEGORY LIKE '%" + this.txtSearch.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void dgvProductInfo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private bool isValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtId.Text) || string.IsNullOrEmpty(this.txtName.Text) || string.IsNullOrEmpty(this.rbCategory.Text) || string.IsNullOrEmpty(this.txtPrice.Text) || string.IsNullOrEmpty(this.txtQuantity.Text) || string.IsNullOrEmpty(this.rbAvailable.Text) || string.IsNullOrEmpty(this.dtpDate.Text) || string.IsNullOrEmpty(this.rbUnit.Text))
            {
                return false;
            }
            else
                return true;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.isValidToSave())
                {
                    MessageBox.Show("Please fill all the fields ");
                }

                var query = "select * from ProductInfo where ITEM_ID = '" + this.txtId.Text + "';";
                var dt = this.Da.ExecuteQueryTable(query);
                if (dt.Rows.Count == 1)
                {
                    var sql = "update ProductInfo set P_NAME = '" + this.txtName.Text + "',CATEGORY='" + this.rbCategory.Text + "',QUANTITY=" + this.txtQuantity.Text + ",UNIT='" + this.rbUnit.Text + "',Price_Per_Unit=" + this.txtPrice.Text + ",ENTRY_DATE='" + this.dtpDate.Value.ToString("yyyy-MM-dd") + "',AVAILABLE='" + this.rbAvailable.Text + "' where ITEM_ID ='" + this.txtId.Text + "';";
                    var count = this.Da.ExecuteDMLQuery(sql);
                    if (count == 1)
                    {
                        MessageBox.Show("Data Updated");
                        this.PopulateGridView();
                    }
                    else
                    {
                        MessageBox.Show("Data has not been Updated !");
                    }

                }
                else
                {
                    var sql = "insert into ProductInfo values ('" + this.txtId.Text + "','" + this.txtName.Text + "','" + this.rbCategory.Text + "','" + this.txtQuantity.Text + "','" + this.rbUnit.Text + "','" + this.txtPrice.Text + "','" + this.dtpDate.Value.ToString("yyyy-MM-dd") + "','" + this.rbAvailable.Text + "');";
                    var count = this.Da.ExecuteDMLQuery(sql);
                    if (count == 1)
                    {
                        MessageBox.Show("Data Inserted");
                        this.PopulateGridView();
                    }
                    else
                    {
                        MessageBox.Show("Data has not been inserted !");
                    }
                }
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }
        private void ClearAll()
        {
            this.txtId.Clear();
            this.txtName.Clear();
            this.rbCategory.SelectedIndex = -1;
            this.txtQuantity.Clear();
            this.rbUnit.SelectedIndex = -1;
            this.txtPrice.Clear();
            this.dtpDate.Value = DateTime.Now;
            this.rbAvailable.SelectedIndex = -1;
        }

        private void FormProductInfo_Load(object sender, EventArgs e)
        {
            this.dgvProductInfo.ClearSelection();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProductInfo.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }

                var id = this.dgvProductInfo.CurrentRow.Cells["ITEM_ID"].Value.ToString();
                var name = this.dgvProductInfo.CurrentRow.Cells["P_NAME"].Value.ToString();

                DialogResult dr = MessageBox.Show("Are you sure to delete " + name + "?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.No)
                    return;
                var sql = "delete from ProductInfo where ITEM_ID ='" + this.txtId.Text + "';";
                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Data Deleted");
                    this.PopulateGridView();
                    this.ClearAll();
                }
                else
                {
                    MessageBox.Show("Data has not been Deleted !");
                }

            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        private void dgvProductInfo_DoubleClick(object sender, EventArgs e)
        {
            this.txtId.Text = this.dgvProductInfo.CurrentRow.Cells["ITEM_ID"].Value.ToString();
            this.txtName.Text = this.dgvProductInfo.CurrentRow.Cells["P_NAME"].Value.ToString();
            this.rbCategory.Text = this.dgvProductInfo.CurrentRow.Cells["CATEGORY"].Value.ToString();
            this.txtQuantity.Text = this.dgvProductInfo.CurrentRow.Cells["QUANTITY"].Value.ToString();
            this.rbUnit.Text = this.dgvProductInfo.CurrentRow.Cells["UNIT"].Value.ToString();
            this.txtPrice.Text = this.dgvProductInfo.CurrentRow.Cells["Price_Per_Unit"].Value.ToString();
            this.dtpDate.Text = this.dgvProductInfo.CurrentRow.Cells["ENTRY_DATE"].Value.ToString();
            this.rbAvailable.Text = this.dgvProductInfo.CurrentRow.Cells["AVAILABLE"].Value.ToString();
           
        }

        private void dgvProductInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.fa.Show();
            this.Close();
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
            /*string amount = this.txtPrice.Text;
            // Remove invalid characters
            this.txtPrice.Text = new string(amount.Where(ch => ch >= '0' && ch <= '9').ToArray());
            this.txtPrice.SelectionStart = this.txtPrice.Text.Length;
            return;
            */
            string amount = this.txtPrice.Text;

           
            string filtered = "";
            bool hasDecimal = false;

            foreach (char ch in amount)
            {
                if (ch >= '0' && ch <= '9')
                {
                    filtered += ch;
                }
                else if (ch == '.' && !hasDecimal)
                {
                    filtered += ch;
                    hasDecimal = true;
                }
            }

           
            this.txtPrice.Text = filtered;
            this.txtPrice.SelectionStart = this.txtPrice.Text.Length;

        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            /* string amount = this.txtQuantity.Text;
             // Remove invalid characters
             this.txtQuantity.Text = new string(amount.Where(ch => ch >= '0' && ch <= '9').ToArray());
             this.txtQuantity.SelectionStart = this.txtQuantity.Text.Length;
             return;
            */
            string amount = this.txtQuantity.Text;

            // Allow digits and only one decimal point
            string filtered = "";
            bool hasDecimal = false;

            foreach (char ch in amount)
            {
                if (ch >= '0' && ch <= '9')
                {
                    filtered += ch;
                }
                else if (ch == '.' && !hasDecimal)
                {
                    filtered += ch;
                    hasDecimal = true;
                }
            }

            
            this.txtQuantity.Text = filtered;
            this.txtQuantity.SelectionStart = this.txtQuantity.Text.Length;

        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {
           // this.AutoIdGenerate();
        }

        private void FormProductInfo_FormClosed(object sender, FormClosedEventArgs e)
        {
           // Application.Exit();
        }
    }
    }

