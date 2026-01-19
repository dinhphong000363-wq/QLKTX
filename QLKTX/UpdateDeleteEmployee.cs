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
    public partial class UpdateDeleteEmployee : Form
    {
        MyFunction fn = new MyFunction();
        string query;
        public UpdateDeleteEmployee()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UpdateDeleteEmployee_Load(object sender, EventArgs e)
        {
            this.Location = new Point(700, 161);
        }

        private void btnSeach_Click(object sender, EventArgs e)
        {
            query = "SELECT*FROM newEmployee WHERE emobile=" + txtMobile.Text + "";
            DataSet ds = fn.GetData(query);

            if (ds.Tables[0].Rows.Count != 0)
            {
                txtName.Text = ds.Tables[0].Rows[0][2].ToString();
                txtFather.Text = ds.Tables[0].Rows[0][3].ToString();
                txtMother.Text = ds.Tables[0].Rows[0][4].ToString();
                txtEmailID.Text = ds.Tables[0].Rows[0][5].ToString();
                txtPament.Text = ds.Tables[0].Rows[0][6].ToString();
                txtCCCDidProof.Text = ds.Tables[0].Rows[0][7].ToString();
                txtCv.Text = ds.Tables[0].Rows[0][8].ToString();
                txtWorking.Text = ds.Tables[0].Rows[0][9].ToString();

            }
            else
            {
                MessageBox.Show("Hồ sơ này không tồn tại", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                clearAll();
            }
        }
        private void clearAll()
        {
            txtMobile.Clear();
            txtName.Clear();
            txtFather.Clear();
            txtMother.Clear();
            txtEmailID.Clear();
            txtPament.Clear();
            txtCCCDidProof.Clear();
            txtCv.SelectedIndex = -1;
            txtWorking.SelectedIndex = -1;

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Int64 mobile = Int64.Parse(txtMobile.Text);
            string name = txtName.Text;
            string fname = txtFather.Text;
            string mname = txtMother.Text;
            string email = txtEmailID.Text;
            string paddress = txtPament.Text;
            string designation = txtCv.Text;
            string working = txtWorking.Text;
            string id = txtCCCDidProof.Text;


            query = "UPDATE newEmployee SET " +
         "ename = '" + name + "', " +
         "efname = '" + fname + "', " +
         "emname = '" + mname + "', " +
         "eemail = '" + email + "', " +
         "epaddress = '" + paddress + "', " +
         "edesignation = '" + designation + "', " +
         "working = '" + working + "', " +
         "eidproof = '" + id + "' " +
         "WHERE emobile = " + mobile + "";

            fn.setData(query, "Cập nhật dữ liệu thành công ");
            clearAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Bạn có chắc muốn xóa không! ","Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                query = "DELETE FROM newEmployee WHERE emobile=" + txtMobile.Text + "";
                fn.setData(query, "Đã xóa hồ sơ nhân viên");
                clearAll() ;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearAll();
        }
    }
}
