using PersonelYonetim.Models;

namespace PersonelYonetim.Services;

public interface IPersonelService
{
    Task<(List<Personel> Items, int TotalCount)> GetPagedAsync(string? search, int page, int pageSize);
    Task<Personel> GetByIdOrThrowAsync(int id);

    Task AddAsync(Personel personel);
    Task UpdateAsync(Personel personel);
    Task DeleteAsync(int id);
}