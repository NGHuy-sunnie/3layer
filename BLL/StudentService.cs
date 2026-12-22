using DAL;
using DAL.moder;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BLL
{
    public class StudentService
    {
        private readonly StudentRepository _repository;

        public StudentService(StudentRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<List<Students>> LayDanhSachAsync()
        {
            return await _repository.LayDanhSachAsync();
        }

        public async Task ThemSinhVienAsync(string ten, double diem)
        {
            Validate(ten, diem);
            await _repository.ThemAsync(new Students { name = ten.Trim(), diem = diem });
        }

        public async Task SuaSinhVienAsync(int id, string ten, double diem)
        {
            if (id <= 0) throw new ArgumentException("Chưa chọn sinh viên cần sửa!");
            Validate(ten, diem);
            await _repository.SuaAsync(new Students { id = id, name = ten.Trim(), diem = diem });
        }

        public async Task XoaSinhVienAsync(int id)
        {
            if (id <= 0) throw new ArgumentException("Chưa chọn sinh viên cần xóa!");
            await _repository.XoaAsync(id);
        }

        private static void Validate(string ten, double diem)
        {
            if (string.IsNullOrWhiteSpace(ten))
                throw new ArgumentException("Họ và tên không được để trống!");
            if (diem < 0 || diem > 10)
                throw new ArgumentException("Điểm trung bình phải từ 0 đến 10!");
        }
    }
}