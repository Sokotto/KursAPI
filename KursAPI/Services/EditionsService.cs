using KursAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace KursAPI.Services
{
    public class EditionsService : IService<Editions>
    {
        private readonly Kursdb15Context db;
        public EditionsService(Kursdb15Context _db)=>this.db = _db;
        public async Task<IEnumerable<Editions>> GetAll()
        {
            return await db.Editions.ToListAsync();
        }
        public async Task<Editions> GetById(int id)
        {
            return await db.Editions.FindAsync(id);
        }
        public async Task Create(Editions entity)
        {
            db.Editions.Add(entity);
            await db.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            var edition = await db.Editions.FindAsync(id);
            if (edition != null)
            {
                db.Editions.Remove(edition);
                await db.SaveChangesAsync();
            }
        }
        public async Task Update(Editions entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.Editions.Update(entity);
            await db.SaveChangesAsync();
        }
    }
}
