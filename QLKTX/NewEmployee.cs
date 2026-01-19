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
    public partial class NewEmployee : Form
    {
        MyFunction fn = new MyFunction();
        string query;
        public NewEmployee()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void NewEmployee_Load(object sender, EventArgs e)
        {
            this.Location = new Point(700, 161);
        }
        public void clearAll()
        {
            txtMobile.Clear();
            txtName.Clear();
            txtFather.Clear();
            txtMother.Clear();
            txtEmailID.Clear();
            txtPament.Clear();
            txtCv.SelectedIndex = -1;
            txtCCCDidProof.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMobile.Text) &&
                    !string.IsNullOrEmpty(txtName.Text) &&
                    !string.IsNullOrEmpty(txtFather.Text) &&
                    !string.IsNullOrEmpty(txtMother.Text) &&
                    !string.IsNullOrEmpty(txtEmailID.Text) &&
                    !string.IsNullOrEmpty(txtPament.Text) &&
                    !string.IsNullOrEmpty(txtCCCDidProof.Text) &&
                    txtCv.SelectedIndex != -1)
            {
                Int64 mobile = Int64.Parse(txtMobile.Text);
                string name = txtName.Text;
                string father = txtFather.Text;
                string mother = txtMother.Text;
                string email = txtEmailID.Text;
                string address = txtPament.Text;
                string designation = txtCv.Text;
                string id = txtCCCDidProof.Text;


                query = "INSERT INTO newEmployee (emobile, ename, efname, emname, eemail, epaddress, eidproof, edesignation) " +
         "VALUES (" + mobile + ", '" + name + "', '" + father + "', '" + mother + "', '" + email + "', '" + address + "', '" + id + "', '" + designation + "')";
                fn.setData(query, "Đã thêm nhân viên mới thành công");
                clearAll();

            }
            else
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearAll();
        }
    }
}
