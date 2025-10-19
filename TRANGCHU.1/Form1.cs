using System;
using System.Windows.Forms;

namespace TRANGCHU
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }                                   

      
        private void btnChitieu_Click(object sender, EventArgs e)
        {                  
            MessageBox.Show("Mở trang Quản lý chi tiêu!", "Thông báo");
        }
        private void btnThunhap_Click(object sender, EventArgs e)
        {
              MessageBox.Show("Mở trang Quản lý thu nhập!", "Thông báo");
        }
        private void btnQuanlyvi_Click(object sender, EventArgs e)            
        {
            MessageBox.Show("Mở trang Quản lý ví tiền!", "Thông báo");
        }

        private void btnLichsu_Click_1(object sender, EventArgs e)                     
        {
            MessageBox.Show("Xem lịch sử giao dịch!", "Thông báo");
        }

        private void Form1_Load_1(object sender, EventArgs e)                     
        {
            txtNguoiDung.Text = "Nguyễn Văn A";
            txtSoDu.Text = "10,000,000 VNĐ";
        }

        private void mnBaoCao_Click(object sender, EventArgs e)                 
        {
            MessageBox.Show("Xem báo cáo tài chính!", "Thông báo");
        }

        private void mnCaiDat_Click(object sender, EventArgs e)                    
        {
            MessageBox.Show("Mở phần Cài đặt hệ thống!", "Thông báo");
        }

        private void mnTaiKhoan_Click(object sender, EventArgs e)
        
         
        {
            string nguoiDung = txtNguoiDung.Text;
            string soDu = txtSoDu.Text;

            MessageBox.Show(
                $"👤 Người dùng: {nguoiDung}\n💰 Số dư hiện tại: {soDu}",
                "Thông tin tài khoản",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
       
        private void mnQuanLy_Click(object sender, EventArgs e)          
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            menu.Items.Add("Quản lý chi tiêu", null, (s, ev) =>
            {
                MessageBox.Show("Mở trang Quản lý Chi tiêu!");
            });

            menu.Items.Add("Quản lý thu nhập", null, (s, ev) =>
            {
                MessageBox.Show("Mở trang Quản lý Thu nhập!");
            });

            menu.Items.Add("Quản lý ví", null, (s, ev) =>
            {
                MessageBox.Show("Mở trang Quản lý Ví!");
            });

            // Hiển thị menu ngay tại vị trí con trỏ chuột
            menu.Show(Cursor.Position);
        }
        private void mnDangXuat_Click(object sender, EventArgs e)
        {                 
            DialogResult result = MessageBox.Show("Bạn có chắc muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
    
}
  

 
 

