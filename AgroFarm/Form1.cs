using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace AgroFarm
{
    public partial class FormLogin : Form
    {
        private DataAccess Da { get; set; }
        public FormLogin()
        {
            InitializeComponent();
        }

        
       

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string sql = "select * from UserLoginInfo where Username = '" + this.txtUserName.Text + "' and Password = '" + this.txtPassword.Text + "';";
            /*SqlConnection sqlcon = new SqlConnection("Data Source=FAM\\FAHIM;Initial Catalog=Aiub;Persist Security Info=True;User ID=sa;Password=553253;Encrypt=False");
            sqlcon.Open();

            SqlCommand sqlcom = new SqlCommand(sql, sqlcon);
            SqlDataAdapter sda = new SqlDataAdapter(sqlcom);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            */
            this.Da = new DataAccess();
            var ds = this.Da.ExecuteQuery(sql);


            if (ds.Tables[0].Rows.Count == 1)
            {
                var name = ds.Tables[0].Rows[0][3].ToString();
                MessageBox.Show("Valid User");
                this.Hide();
              

                if (ds.Tables[0].Rows[0][1].ToString().Equals("admin"))
                {
                    try
                    {
                        new FormAdmin(name,this).Show();
                        
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error opening Admin form: " + ex.Message);
                    }
                }
                else if (ds.Tables[0].Rows[0][1].ToString().Equals("Manager"))
                {
                    new FormManager(name,this).Show();
                    
                }

            }
            else
            {
                MessageBox.Show("Invalid User");
            }

            this.txtUserName.Text = ""; 
            this.txtPassword.Text = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtUserName.Text = "";
            this.txtPassword.Text = "";
        }

        private void FormLogin_FormClosed(object sender, FormClosedEventArgs e)
        {

        }
    }
}
