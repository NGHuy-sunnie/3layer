using DAL.models;
using DAL.moder;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL
{
    public class StudentRepository
    {
        public async Task<List<Students>> LayDanhSachAsync()
        {
            using var context = new AppDBContext();
            return await context.Student.AsNoTracking().ToListAsync();
        }

        public async Task ThemAsync(Students sv)
        {
            using var context = new AppDBContext();
            context.Student.Add(sv);
            await context.SaveChangesAsync();
        }

        public async Task SuaAsync(Students sv)
        {
            using var context = new AppDBContext();
            var existing = await context.Student.FindAsync(sv.id);
            if (existing == null) return;

            existing.name = sv.name;
            existing.diem = sv.diem;
            await context.SaveChangesAsync();
        }

        public async Task XoaAsync(int id)
        {
            using var context = new AppDBContext();
            var existing = await context.Student.FindAsync(id);
            if (existing == null) return;

            context.Student.Remove(existing);
            await context.SaveChangesAsync();
        }
    }
}