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

    public partial class NewStudent : Form
    {
        MyFunction fn = new MyFunction();
        string query;
        public NewStudent()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void NewStudent_Load(object sender, EventArgs e)
        {
            this.Location = new Point(700, 161);
            query = "SELECT roomNo from rooms WHERE roomStatus='Yes' AND Booked ='No'";

            DataSet ds = fn.GetData(query);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                Int64 room = Int64.Parse(ds.Tables[0].Rows[i][0].ToString());
                CBRoomNo.Items.Add(room);

            }
        }
        private void clearAll()
        {
            txtMobile.Clear();
            txtName.Clear();
            txtFather.Clear();
            txtMother.Clear();
            txtEmail.Clear();
            txtPament.Clear();
            txtColecct.Clear();
            txtCCCDIDpru.Clear();
            CBRoomNo.SelectedIndex = -1;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMobile.Text) &&
                    !string.IsNullOrEmpty(txtName.Text) &&
                    !string.IsNullOrEmpty(txtFather.Text) &&
                    !string.IsNullOrEmpty(txtMother.Text) &&
                    !string.IsNullOrEmpty(txtEmail.Text) &&
                    !string.IsNullOrEmpty(txtPament.Text) &&
                    !string.IsNullOrEmpty(txtColecct.Text) &&
                    !string.IsNullOrEmpty(txtCCCDIDpru.Text) &&
                    CBRoomNo.SelectedIndex != -1)
            {
                Int64 mobile = Int64.Parse(txtMobile.Text);
                string name = txtName.Text;
                string fname = txtFather.Text;
                string mname = txtMother.Text;
                string email = txtEmail.Text;
                string paddress = txtPament.Text;
                string college = txtColecct.Text;
                string idproof = txtCCCDIDpru.Text;
                Int64 roomNo = Int64.Parse(CBRoomNo.Text);
                query = "INSERT INTO newStudent (mobile, name, fname, mname, email, paddress, college, idproof, roomNo) " +
                        "VALUES ('" + mobile + "', '" + name + "', '" + fname + "', '" + mname + "', '" + email + "', '" +
                        paddress + "', '" + college + "', '" + idproof + "', " + roomNo + "); " +
                        "UPDATE rooms SET Booked = 'Yes' WHERE roomNo = " + roomNo;
                fn.setData(query, "Sinh viên đăng ký và trạng thái phòng được cập nhật thành công");

                clearAll();
            }
            else
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearAll();
        }
    }
}
