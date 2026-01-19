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
    public partial class EmployeePayment : Form
    {
        MyFunction fn = new MyFunction();
        string query;
        public EmployeePayment()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void EmployeePayment_Load(object sender, EventArgs e)
        {
            this.Location = new Point(700, 161);
            monthDateTime.Format = DateTimePickerFormat.Custom;
            monthDateTime.CustomFormat = "MMMM yyyy";

        }
        public void setDataGrid(Int64 mobile)
        {
            query = "SELECT*FROM employeeSalary WHERE mobileNo = " + mobile + "";
            DataSet ds = fn.GetData(query);
            guna2DataGridView1.DataSource = ds.Tables[0];
        }

        private void btnSeach_Click(object sender, EventArgs e)
        {
            if (txtMobile.Text != "")
            {
                query = "select ename, eemail, edesignation from newEmployee where emobile=" + txtMobile.Text + "";
                DataSet ds = fn.GetData(query);
                if (ds.Tables[0].Rows.Count != 0)
                {
                    txtName.Text = ds.Tables[0].Rows[0][0].ToString();
                    txtEmailID.Text = ds.Tables[0].Rows[0][1].ToString();
                    txtCv.Text = ds.Tables[0].Rows[0][2].ToString();

                    setDataGrid(Int64.Parse(txtMobile.Text));
                }
                else
                {
                    MessageBox.Show("Hồ sơ này không tồn tại", "Thông Tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clearAll();
                }
            }
            else
            {
                MessageBox.Show("Vui Lòng Nhập Số Điện Thoại", "Thông Tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSalary_Click(object sender, EventArgs e)
        {
            if (txtMobile.Text != " ")
            {
                query = "SELECT * FROM employeeSalary WHERE mobileNo = " + txtMobile.Text + " AND fmonth = '" + monthDateTime.Text + "'";
                DataSet ds = fn.GetData(query);

                if (ds.Tables[0].Rows.Count == 0)
                {
                    Int64 mobile = Int64.Parse(txtMobile.Text);
                    string month = monthDateTime.Text;
                    Int64 amount = Int64.Parse(txtPay.Text);
                    query = "INSERT INTO employeeSalary (mobileNo, fmonth, amount) VALUES (" + mobile + ", '" + month + "', " + amount + ")";
                    fn.setData(query, "Lương tháng" + monthDateTime.Text + "Phải trả là " + amount);

                    setDataGrid(mobile);
                }
                else
                {
                    MessageBox.Show("Khoản thanh toán này" + monthDateTime.Text + "Đã thanh toán" , "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);


                }

            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearAll();
        }
        public void clearAll()
        {
            txtMobile.Clear();
            txtName.Clear();
            txtPay.Clear();
            txtEmailID.Clear();
            txtCv.Clear();
            guna2DataGridView1.DataSource = 0;
            monthDateTime.ResetText();

        }
    }
}
