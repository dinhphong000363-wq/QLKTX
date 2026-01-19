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
    public partial class AddNewRoom : Form
    {
        MyFunction fn = new MyFunction();
        string query;
        public AddNewRoom()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddNewRoom_Load(object sender, EventArgs e)
        {
            this.Location = new Point(700, 161);
            lbRoom.Visible = false;
            lbRoomExit.Visible = false;

            query = "SELECT * FROM rooms";
            DataSet ds = fn.GetData(query);
            //dataGridView1 DataSource = ds.Tables[0];
            dataGridView1.DataSource = ds.Tables[0];

        }

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            query = "SELECT * FROM rooms WHERE roomNo=" + txtRoomNo1.Text + "";
            DataSet ds = fn.GetData(query);
            if (ds.Tables[0].Rows.Count == 0)
            {
                string status;
                if (checkBox1.Checked)
                {
                    status = "Yes";
                }
                else
                {
                    status = "No";
                }
                lbRoomExit.Visible = false;
                query = "INSERT INTO rooms (roomNo, roomStatus) VALUES (" + txtRoomNo1.Text + ", '" + status + "')";
                fn.setData(query, "Đã thêm phòng");
                AddNewRoom_Load(this, null);
            }
            else
            {
                lbRoomExit.Text = "Phòng đã có";
                lbRoomExit.Visible = true;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSeach_Click(object sender, EventArgs e)
        {
            query = "SELECT * FROM rooms WHERE roomNo=" + txtRoomNo2.Text;
            DataSet ds = fn.GetData(query);

            if (ds.Tables[0].Rows.Count == 0)
            {
                lbRoom.Text = "Phòng này không tồn tại";
                lbRoom.Visible = true;  // Đảm bảo lbRoom luôn hiển thị
                checkBox2.Checked = false; // Đặt checkbox là false khi phòng không tồn tại
            }
            else
            {
                lbRoom.Text = "Phòng này đã tìm thấy";
                lbRoom.Visible = true;  // Đảm bảo lbRoom luôn hiển thị
                                        // Kiểm tra trạng thái của phòng (Yes/No)
                if (ds.Tables[0].Rows[0]["roomStatus"].ToString().ToLower() == "yes")
                {
                    checkBox2.Checked = true;
                }
                else
                {
                    checkBox2.Checked = false;
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string status;
            if (checkBox2.Checked)
            {
                status = "Yes";

            }
            else
            {
                status = "No";
            }
            query = "UPDATE rooms SET roomStatus = '" + status + "' WHERE roomNo = " + txtRoomNo2.Text + "";

            fn.setData(query, "Cập nhật chi tiết thành công");
            AddNewRoom_Load(this, null);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(lbRoom.Text == "Phòng này đã tìm thấy")
            {
                query = "delete from rooms where roomNo=" + txtRoomNo2.Text + "";
                fn.setData(query, "Đã xóa chi tiết phòng!");
                AddNewRoom_Load(this, null);
            }
            else
            {
                MessageBox.Show("Thử xóa lại không thấy phòng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
