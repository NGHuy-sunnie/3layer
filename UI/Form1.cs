using BLL;
using DAL;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class Form1 : Form
    {
        private readonly StudentService _studentService;
        private int _selectedId;

        public Form1()
        {
            InitializeComponent();
            _studentService = new StudentService(new StudentRepository());

            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await TaiDanhSach();
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            await ExecuteAsync(async () =>
            {
                double diem = ParseDiem();
                await _studentService.ThemSinhVienAsync(txtName.Text, diem);
                await TaiDanhSach();
                ClearInputs();
                MessageBox.Show("Thêm thành công!");
            });
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            await ExecuteAsync(async () =>
            {
                double diem = ParseDiem();
                await _studentService.SuaSinhVienAsync(_selectedId, txtName.Text, diem);
                await TaiDanhSach();
                ClearInputs();
                MessageBox.Show("Sửa thành công!");
            });
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedId <= 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            var confirm = MessageBox.Show("Xóa sinh viên này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            await ExecuteAsync(async () =>
            {
                await _studentService.XoaSinhVienAsync(_selectedId);
                await TaiDanhSach();
                ClearInputs();
                MessageBox.Show("Xóa thành công!");
            });
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvSinhVien.Rows[e.RowIndex];

            _selectedId = Convert.ToInt32(row.Cells["id"].Value);
            txtName.Text = row.Cells["name"].Value?.ToString() ?? "";
            txtDiem.Text = row.Cells["diem"].Value?.ToString() ?? "";
        }

        private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private double ParseDiem()
        {
            string raw = txtDiem.Text.Trim().Replace(',', '.');
            if (!double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out double diem))
                throw new ArgumentException("Điểm trung bình không hợp lệ!");
            return diem;
        }

        private async Task TaiDanhSach()
        {
            var ds = await _studentService.LayDanhSachAsync();
            dgvSinhVien.DataSource = ds.Select(s => new { s.id, s.name, s.diem }).ToList();
        }

        private void ClearInputs()
        {
            _selectedId = 0;
            txtName.Clear();
            txtDiem.Clear();
            txtName.Focus();
        }

        private async Task ExecuteAsync(Func<Task> action)
        {
            SetButtonsEnabled(false);
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                SetButtonsEnabled(true);
            }
        }

        private void SetButtonsEnabled(bool enabled)
        {
            btnThem.Enabled = enabled;
            btnSua.Enabled = enabled;
            btnXoa.Enabled = enabled;
        }
    }
}