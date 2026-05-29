using RPGame.Models;
using RPGame.Repositories;

namespace RPGame.Services
{
    public class ClasseService
    {
        private readonly ClasseRepository _repository;

        public ClasseService(ClasseRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Classe>> ObterTodasAsync()
        {
            return await _repository.ObterTodasAsync();
        }

        public async Task<string> AdicionarAsync(Classe classe)
        {
            if (string.IsNullOrWhiteSpace(classe.Nome))
            {
                return "O nome da classe é obrigatório.";
            }

            await _repository.AdicionarAsync(classe);
            return "Sucesso";
        }
    }
}