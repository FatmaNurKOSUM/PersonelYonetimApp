using Microsoft.EntityFrameworkCore;
using PersonelYonetim.Data;
using PersonelYonetim.Models;

namespace PersonelYonetim.Services;

public class PersonelService : IPersonelService
{
    private readonly AppDbContext _context;

    public PersonelService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(List<Personel> Items, int TotalCount)> GetPagedAsync(string? search, int page, int pageSize)
    {
        try
        {
            var query = _context.Personeller.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();

                query = query.Where(x =>
                    x.Ad.ToLower().Contains(s) ||
                    x.Soyad.ToLower().Contains(s));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
        catch (Exception)
        {
            throw new Exception("Personel listesi alınırken hata oluştu.");
        }
    }

    public async Task<Personel> GetByIdOrThrowAsync(int id)
    {
        try
        {
            var personel = await _context.Personeller.FindAsync(id);

            if (personel == null)
                throw new Exception("Personel bulunamadı.");

            return personel;
        }
        catch (Exception ex)
        {
            if (ex.Message == "Personel bulunamadı.") throw;
            throw new Exception("Personel bilgisi alınırken hata oluştu.");
        }
    }

    public async Task AddAsync(Personel personel)
    {
        try
        {
            personel.OlusturulmaTarihi = DateTime.Now;
            _context.Personeller.Add(personel);
            await _context.SaveChangesAsync();
        }
        catch (Exception)
        {
            throw new Exception("Personel eklenirken hata oluştu.");
        }
    }

    public async Task UpdateAsync(Personel personel)
    {
        try
        {
            var existing = await _context.Personeller.FindAsync(personel.Id);
            if (existing == null)
                throw new Exception("Personel bulunamadı.");

            existing.Ad = personel.Ad;
            existing.Soyad = personel.Soyad;
            existing.Email = personel.Email;
            existing.Departman = personel.Departman;
            existing.Maas = personel.Maas;

            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            if (ex.Message == "Personel bulunamadı.") throw;
            throw new Exception("Personel güncellenirken hata oluştu.");
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var existing = await _context.Personeller.FindAsync(id);
            if (existing == null)
                throw new Exception("Personel bulunamadı.");

            _context.Personeller.Remove(existing);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            if (ex.Message == "Personel bulunamadı.") throw;
            throw new Exception("Personel silinirken hata oluştu.");
        }
    }
}