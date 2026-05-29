using Microsoft.EntityFrameworkCore;
using RPGame.Data;
using RPGame.Models;

namespace RPGame.Repositories
{
    public class ClasseRepository
    {

        private readonly AppDbContext _context;

        public ClasseRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<List<Classe>> ObterTodasAsync()
        {
            return await _context.Classes.ToListAsync();
        }

       
        public async Task AdicionarAsync(Classe classe)
        {
            await _context.Classes.AddAsync(classe);
            await _context.SaveChangesAsync(); 
        }
    }
}