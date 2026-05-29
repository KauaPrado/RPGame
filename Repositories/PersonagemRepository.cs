using Microsoft.EntityFrameworkCore;
using RPGame.Data;
using RPGame.Models;

namespace RPGame.Repositories
{
    public class PersonagemRepository
    {
        private readonly AppDbContext _context;

        public PersonagemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Personagem>> ObterTodosAsync()
        {
            return await _context.Personagens
                                 .Include(p => p.Classe)
                                 .Include(p => p.Item)
                                 .ToListAsync();
        }

        public async Task AdicionarAsync(Personagem personagem)
        {
            await _context.Personagens.AddAsync(personagem);
            await _context.SaveChangesAsync();
        }
    }
}