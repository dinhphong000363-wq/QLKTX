using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;  // Sử dụng Microsoft.Data.SqlClient

namespace QLKTX
{
    internal class MyFunction
    {
        // Hàm lấy kết nối SQL
        protected SqlConnection getConnection()
        {
            // Khởi tạo đối tượng SqlConnection
            SqlConnection con = new SqlConnection();

            // Thiết lập chuỗi kết nối đúng
            con.ConnectionString = "Data Source=LAPTOP-7GU1364K;Initial Catalog=hostel1;Integrated Security=True;TrustServerCertificate=True";


            // Trả về kết nối
            return con;
        }

        // Hàm lấy dữ liệu từ SQL
        public DataSet GetData(string query)
        {
            SqlConnection con = getConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = query;

            SqlDataAdapter da = new SqlDataAdapter(cmd);  // Gắn SqlCommand vào SqlDataAdapter
            DataSet ds = new DataSet();

            try
            {
                con.Open(); // Mở kết nối trước khi thực hiện thao tác
                da.Fill(ds); // Điền dữ liệu vào DataSet
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy dữ liệu: " + ex.Message);
            }
            finally
            {
                con.Close(); // Đảm bảo đóng kết nối sau khi thực hiện xong
            }

            return ds;
        }

        // Hàm thêm, sửa, xóa dữ liệu
        public void setData(string query, string msg)
        {
            SqlConnection con = getConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = query;

            try
            {
                con.Open(); // Mở kết nối
                cmd.ExecuteNonQuery(); // Sử dụng ExecuteNonQuery cho các câu lệnh không trả về dữ liệu
                MessageBox.Show(msg, "Thông Tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực thi câu lệnh: " + ex.Message);
            }
            finally
            {
                con.Close(); // Đảm bảo đóng kết nối sau khi thực hiện xong
            }
        }
    }
}
