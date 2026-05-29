using Microsoft.EntityFrameworkCore;
using RPGame.Data;
using RPGame.Models;

namespace RPGame.Repositories
{
    public class ItemRepository
    {
        private readonly AppDbContext _context;

        public ItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Item>> ObterTodosAsync() => await _context.Itens.ToListAsync();

        public async Task AdicionarAsync(Item item)
        {
            await _context.Itens.AddAsync(item);
            await _context.SaveChangesAsync();
        }
    }
}