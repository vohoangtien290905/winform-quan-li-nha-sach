//using DataBase.DAL;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using DataBase;
//using Guna.Charts.WinForms;

//namespace QuanLyNhaSach.UC
//{
//    public partial class UC_Home : UserControl
//    {
//        private readonly QLNhaSachContext context;
//        private SachDAL sachDAL;
//        private HoaDonDAL hoaDonDAL;
//        private KhachHangDAL khachHangDAL;

//        public UC_Home()
//        {
//            InitializeComponent();
//            sachDAL = new SachDAL();
//            hoaDonDAL = new HoaDonDAL();
//            khachHangDAL = new KhachHangDAL();
//            context = new QLNhaSachContext();
//            LoadData();
//            LoadChart();
//        }

//        private void LoadData()
//        {
//            try
//            {
//                // Tính tổng doanh thu
//                var tongDoanhThu = context.HoaDons.Sum(hd => (decimal?)hd.TongTien) ?? 0;
//                guna2TextBox1.Text = $"{tongDoanhThu:N0} VNĐ";

//                // Tính tổng sản phẩm
//                var tongSach = context.Sachs.Count();
//                guna2TextBox2.Text = $"{tongSach:N0} sản phẩm";

//                // Tính tổng đơn hàng
//                var tongDonHang = context.HoaDons.Count();
//                guna2TextBox3.Text = $"{tongDonHang:N0} đơn hàng";

//                // Đếm sách sắp hết hàng (số lượng < 10)
//                var sapHetHang = context.Sachs.Count(s => s.SoLuongTon < 10);
//                guna2TextBox4.Text = $"{sapHetHang:N0} sản phẩm";
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void LoadChart()
//        {
//            try
//            {
//                // Xóa datasets cũ
//                gunaChart1.Datasets.Clear();

//                // Lấy doanh thu theo tháng
//                var doanhThuTheoThang = context.HoaDons
//                    .Where(hd => hd.NgayLap.Year == DateTime.Now.Year)
//                    .GroupBy(hd => hd.NgayLap.Month)
//                    .Select(g => new { Thang = g.Key, DoanhThu = g.Sum(hd => (decimal?)hd.TongTien) ?? 0 })
//                    .OrderBy(x => x.Thang)
//                    .ToList();

//                // Tạo dataset cho biểu đồ
//                var dataset = new GunaHorizontalBarDataset();
//                dataset.Label = "Doanh thu theo tháng";

//                // Thêm dữ liệu vào dataset
//                for (int i = 1; i <= 12; i++)
//                {
//                    var thangData = doanhThuTheoThang.FirstOrDefault(x => x.Thang == i);
//                    var doanhThu = thangData != null ? (float)thangData.DoanhThu : 0;
//                    dataset.DataPoints.Add($"Tháng {i}", doanhThu);
//                }

//                // Thêm dataset vào biểu đồ
//                gunaChart1.Datasets.Add(dataset);

//                // Thiết lập biểu đồ
//                gunaChart1.Legend.Position = Guna.Charts.WinForms.LegendPosition.Right;
//                gunaChart1.XAxes.GridLines.Display = false;
//                gunaChart1.YAxes.GridLines.Display = false;

//                // Cập nhật biểu đồ
//                gunaChart1.Update();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Lỗi khi tải biểu đồ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                // Ẩn biểu đồ nếu có lỗi
//                gunaChart1.Visible = false;
//            }
//        }



//    }
//}


using System;
using System.Linq;
using System.Windows.Forms;
using DataBase.DAL;
using DataBase.Entyties;

namespace QuanLyNhaSach.UC
{
    public partial class UC_Home : UserControl
    {
        private HoaDonDAL _hoaDonDAL;
        private SachDAL _sachDAL;
        private KhachHangDAL _khachHangDAL;
        private NhanVienDAL _nhanVienDAL;

        public UC_Home()
        {
            InitializeComponent();
            _hoaDonDAL = new HoaDonDAL();
            _sachDAL = new SachDAL();
            _khachHangDAL = new KhachHangDAL();
            _nhanVienDAL = new NhanVienDAL();
        }

        private void UC_Home_Load(object sender, EventArgs e)
        {
            LoadThongKeData();
        }

        private void LoadThongKeData()
        {
            try
            {
                // Lấy ngày hiện tại
                DateTime today = DateTime.Today;
                DateTime firstDayOfMonth = new DateTime(today.Year, today.Month, 1);

                // 1. Doanh thu tháng này
                var doanhThu = _hoaDonDAL.GetAll();
                decimal tongDoanhThu = doanhThu.Sum(x => x.TongTien);
                lblDoanhThu.Text = $"{tongDoanhThu:N0}";

                // 2. Tổng số sản phẩm
                var tongSach = _sachDAL.GetAll();
                lblTongSanPham.Text = tongSach.Count.ToString();

                // 3. Tổng đơn hàng tháng này
                var hoaDon = _hoaDonDAL.GetAll();
                lblTongDonHang.Text = hoaDon.Count.ToString();

                // 4. Số sản phẩm sắp hết hàng (dưới 10)
                var sachSapHet = _sachDAL.GetAll()
                    .Where(s => s.SoLuongTon < 10)
                    .ToList();
                lblSapHetHang.Text = sachSapHet.Count.ToString();

                // Cập nhật màu sắc cảnh báo cho sản phẩm sắp hết hàng
                if (sachSapHet.Count > 0)
                {
                    guna2Panel4.FillColor = System.Drawing.Color.FromArgb(255, 107, 107); // Màu đỏ cảnh báo
                }

                // Hiển thị thông tin thêm
                DisplayAdditionalInfo();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu thống kê: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayAdditionalInfo()
        {
            try
            {
                // Lấy thông tin tổng quan
                var tongKhachHang = _khachHangDAL.GetAll().Count;
                var tongNhanVien = _nhanVienDAL.GetAll().Count;
                var sachBanChay = _hoaDonDAL.ThongKeSanPhamBanChay(DateTime.Today.AddDays(-30), DateTime.Today)
                    .FirstOrDefault();

                // Có thể thêm các label hoặc control khác để hiển thị thông tin này
                // trong các panel trống (guna2Panel5, guna2Panel6, guna2Panel7, guna2Panel12)

                // Ví dụ: Hiển thị trong console (trong thực tế sẽ hiển thị lên UI)
                Console.WriteLine($"Tổng khách hàng: {tongKhachHang}");
                Console.WriteLine($"Tổng nhân viên: {tongNhanVien}");
                Console.WriteLine($"Sách bán chạy: {sachBanChay?.TenSach}");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi hiển thị thông tin bổ sung: {ex.Message}");
            }
        }

        // Các method hỗ trợ format số
        private string FormatCurrency(decimal value)
        {
            return value.ToString("N0") + " VNĐ";
        }

        private string FormatNumber(int value)
        {
            return value.ToString("N0");
        }

        // Method refresh dữ liệu (có thể gọi từ nút refresh nếu cần)
        public void RefreshData()
        {
            LoadThongKeData();
        }

        // Có thể thêm các sự kiện click cho các panel để xem chi tiết
        private void guna2Panel1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Nhấp vào Doanh Thu để xem chi tiết báo cáo doanh thu", "Thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void guna2Panel2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Nhấp vào Tổng Sản Phẩm để xem danh sách sản phẩm", "Thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void guna2Panel3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Nhấp vào Tổng Đơn Hàng để xem lịch sử đơn hàng", "Thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void guna2Panel4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Nhấp vào Sắp Hết Hàng để xem danh sách cần nhập thêm", "Thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}