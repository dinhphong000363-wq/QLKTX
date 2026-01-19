using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLKTX
{
    public partial class StudentFees : Form
    {
        MyFunction fn = new MyFunction();
        string query;
        public StudentFees()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void StudentFees_Load(object sender, EventArgs e)
        {
            this.Location = new Point(700, 161);
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "MMMM yyyy";


        }

        public void setDataGrid(Int64 mobile)
        {
            query = "SELECT*FROM fees WHERE mobileNo=" + mobile + "";
            DataSet ds = fn.GetData(query);
            guna2DataGridView1.DataSource = ds.Tables[0];
        }
        private void clearAll()
        {
            txtMobile.Clear();
            txtName.Clear();
            txtEmail.Clear();
            txtAmount.Clear();
            txtRoomNo.Clear();
            guna2DataGridView1.DataSource = 0;

        }

        private void btnSeach_Click(object sender, EventArgs e)
        {
            if (txtMobile.Text != "")
            {
                query = "SELECT name, email, roomNo FROM newStudent WHERE mobile = " + txtMobile.Text;

                DataSet ds = fn.GetData(query);
                if (ds.Tables[0].Rows.Count != 0)
                {
                    txtName.Text = ds.Tables[0].Rows[0][0].ToString();
                    txtEmail.Text = ds.Tables[0].Rows[0][1].ToString();
                    txtRoomNo.Text = ds.Tables[0].Rows[0][2].ToString();
                    setDataGrid(Int64.Parse(txtMobile.Text));
                    

                }
                else
                {
                    MessageBox.Show("Hồ sơ này không tồn tại", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (txtMobile.Text != "")
            {
                query = "SELECT*FROM fees WHERE mobileNo=" + Int64.Parse(txtMobile.Text) + "and fmonth='" + dateTimePicker1 + "'    ";
                DataSet ds = fn.GetData(query);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    Int64 mobile = Int64.Parse(txtMobile.Text);
                    string month = dateTimePicker1.Text;
                    Int64 amount = Int64.Parse(txtAmount.Text);

                    query = "INSERT INTO fees VALUES (" + mobile + ", '" + month + "', " + amount + ")";
                    fn.setData(query, "Phí đã trả");
                    clearAll();

                }
                else
                {
                    MessageBox.Show("Không có lệ phí của" + dateTimePicker1.Text + "còn lại.", "thông tin ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearAll();
        }
    }
}
