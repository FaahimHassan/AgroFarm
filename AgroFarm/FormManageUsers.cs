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
    public partial class FormManageUsers : Form
    {
        private FormAdmin fa;
        private DataAccess Da { get; set; } 
        public FormManageUsers()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
            this.AutoIdGenerate();
        }
        public FormManageUsers(FormAdmin fa)
        {
            InitializeComponent();
            this.fa = fa;
            this.Da = new DataAccess();
            this.PopulateGridView();
            this.AutoIdGenerate();
        }

        private void PopulateGridView(string sql = "select * from UserLoginInfo;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvManageUsers.AutoGenerateColumns = false;
            this.dgvManageUsers.DataSource = ds.Tables[0];
        }

        private void AutoIdGenerate()
        {
            try
            {
                var query = "select max(Id) from UserLoginInfo;";
                var dt = this.Da.ExecuteQueryTable(query);

                int newId = 101;

                if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    int oldId = Convert.ToInt32(dt.Rows[0][0]);
                    newId = oldId + 1;
                }

                this.txtId.Text = newId.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating ID: " + ex.Message);
            }
        }

      
       


      

       
        private void dgvManageUsers_DoubleClick(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(this.dgvManageUsers.CurrentRow.Cells["Id"].Value);
            this.txtId.Text = id.ToString();
            this.txtName.Text = this.dgvManageUsers.CurrentRow.Cells["Username"].Value.ToString();
            this.txtEmail.Text = this.dgvManageUsers.CurrentRow.Cells["Email"].Value.ToString();
            this.txtPassword.Text = this.dgvManageUsers.CurrentRow.Cells["Password"].Value.ToString();
            this.cmbRole.Text = this.dgvManageUsers.CurrentRow.Cells["Role"].Value.ToString();
           
        }

        private bool isValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtId.Text) || string.IsNullOrEmpty(this.txtName.Text) || string.IsNullOrEmpty(this.txtPassword.Text) || string.IsNullOrEmpty(this.txtEmail.Text) || string.IsNullOrEmpty(this.cmbRole.Text))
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
                    return;
                }

                var query = "select * from UserLoginInfo where Id = " + this.txtId.Text + ";";
                var dt = this.Da.ExecuteQueryTable(query);
                if (dt.Rows.Count == 1)
                {
                    var sql = "update UserLoginInfo set Username = '" + this.txtName.Text + "',Role='" + this.cmbRole.Text + "',Password= '" + this.txtPassword.Text + "',Email='" + this.txtEmail.Text + "' where Id =" + this.txtId.Text + ";";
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
                    var sql = "insert into UserLoginInfo values (" + this.txtId.Text + ",'" + this.cmbRole.Text + "','" + this.txtEmail.Text + "','" + this.txtName.Text+ "','" + this.txtPassword.Text + "');";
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
            this.txtPassword.Clear();
            this.cmbRole.SelectedIndex = -1;
            this.txtEmail.Clear();
            this.PopulateGridView();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.fa.Show();
            this.Close();
        }
        bool f = false;
        bool flag4 = false;
        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            string email = this.txtEmail.Text;



            for (int i = 0; i < email.Length; i++)
            {

                if (email[i] == '@')
                {
                    for (int j = 0; j < email.Length; j++)
                    {
                        if (email[j] == '.')
                        {
                            f = true;
                            break;
                        }
                    }
                    if (f == true) { break; }



                }
                else f = false;


            }
            if (f == false)
            {
                this.txtEmail.ForeColor = Color.Red;
              
                flag4 = false;
            }
            else
            {
                this.txtEmail.ForeColor = Color.Green;
               
                flag4 = true;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
            this.AutoIdGenerate();
            this.txtName.Clear();
            this.txtPassword.Clear();
            this.txtEmail.Clear();
            this.cmbRole.SelectedIndex = -1;

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvManageUsers.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }

                var id = this.dgvManageUsers.CurrentRow.Cells["Id"].Value.ToString();
                var name = this.dgvManageUsers.CurrentRow.Cells["Username"].Value.ToString();

                DialogResult dr = MessageBox.Show("Are you sure to delete " + name + "?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.No)
                    return;

                var sql = "delete from UserLoginInfo where Id = " + id + ";";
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
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);

            }
        }

        private void FormManageUsers_FormClosed(object sender, FormClosedEventArgs e)
        {
            //Application.Exit();

        }

     
      

    
    }
    }
