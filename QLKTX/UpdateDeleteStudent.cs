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
    public partial class UpdateDeleteStudent : Form
    {
        MyFunction fn = new MyFunction();
        string query;
        public UpdateDeleteStudent()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UpdateDeleteStudent_Load(object sender, EventArgs e)
        {
            this.Location = new Point(700, 161);
        }
        public void clearAll()
        {
            txtMobile.Clear();
            txtName.Clear();
            txtFather.Clear();
            txtMother.Clear();
            txtEmail.Clear();
            txtPament.Clear();
            txtColecct.Clear();
            txtCCCDIDpru.Clear();
            txtRoomNo.Clear();
            CBliving.SelectedIndex = -1;
        }

        private void btnSeach_Click(object sender, EventArgs e)
        {
            query = "SELECT*FROM newStudent WHERE mobile=" + txtMobile.Text + "";


            DataSet ds = fn.GetData(query);

            if (ds.Tables[0].Rows.Count != 0)
            {
                txtName.Text = ds.Tables[0].Rows[0][2].ToString();
                txtFather.Text = ds.Tables[0].Rows[0][3].ToString();
                txtMother.Text = ds.Tables[0].Rows[0][4].ToString();
                txtEmail.Text = ds.Tables[0].Rows[0][5].ToString();
                txtPament.Text = ds.Tables[0].Rows[0][6].ToString();
                txtColecct.Text = ds.Tables[0].Rows[0][7].ToString();
                txtCCCDIDpru.Text = ds.Tables[0].Rows[0][8].ToString();
                txtRoomNo.Text = ds.Tables[0].Rows[0][9].ToString();
                CBliving.Text = ds.Tables[0].Rows[0][10].ToString();




            }
            else
            {
                clearAll();
                MessageBox.Show("Số điện thoại này không tồn tại", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearAll();
        }

        private void txtMobile_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Int64 mobile = Int64.Parse(txtMobile.Text);
            string name = txtName.Text;
            string fname = txtFather.Text;
            string mname = txtMother.Text;
            string email = txtEmail.Text;
            string paddress = txtPament.Text;
            string college = txtColecct.Text;
            string idproof = txtCCCDIDpru.Text;
            Int64 roomNo = Int64.Parse(txtRoomNo.Text);
            string livingStatus = CBliving.Text;


            //    query = "UPDATE newStudent " +
            //"SET name = '" + name + "', " +
            //"fname = '" + fname + "', " +
            //"mname = '" + mname + "', " +
            //"email = '" + email + "', " +
            //"paddress = '" + paddress + "', " +
            //"college = '" + college + "', " +
            //"idproof = '" + idproof + "', " +
            //"roomNo = " + roomNo + ", " +
            //"living = '" + livingStatus + "' " +
            //"WHERE mobile = " + mobile + "update rooms set Booked='" + livingStatus + "'where roomNo=" + roomNo + "";

            query = "UPDATE newStudent " +
            "SET name = '" + name + "', " +
            "fname = '" + fname + "', " +
            "mname = '" + mname + "', " +
            "email = '" + email + "', " +
            "paddress = '" + paddress + "', " +
            "college = '" + college + "', " +
            "idproof = '" + idproof + "', " +
            "roomNo = " + roomNo + ", " +
            "living = '" + livingStatus + "' " +
            "WHERE mobile = '" + mobile + "'; " +  // Phải có dấu chấm phẩy kết thúc câu truy vấn đầu tiên
            "UPDATE rooms " +
            "SET Booked = '" + livingStatus + "' " +
            "WHERE roomNo = " + roomNo;
            fn.setData(query, "Cập nhật dữ liệu thành công!");


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Bạn có chắc chắn không?","xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                query = "DELETE FROM newStudent WHERE mobile = "+txtMobile.Text+ "";
                fn.setData(query, "Đã xóa hồ sơ sinh viên");
                clearAll();

            }
        }
    }
}
