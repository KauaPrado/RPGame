using RPGame.Models;
using RPGame.Repositories;

namespace RPGame.Services
{
    public class PersonagemService
    {
        private readonly PersonagemRepository _repository;

        public PersonagemService(PersonagemRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Personagem>> ObterTodosAsync()
        {
            return await _repository.ObterTodosAsync();
        }

        public async Task<string> AdicionarAsync(Personagem personagem)
        {
            if (string.IsNullOrWhiteSpace(personagem.Nome))
                return "O nome do personagem é obrigatório.";

            var equipeAtual = await _repository.ObterTodosAsync();
            if (equipeAtual.Count >= 6)
            {
                return "A equipe já está cheia! O limite máximo é de 6 personagens.";
            }

            personagem.Nivel = 1;

            await _repository.AdicionarAsync(personagem);
            return "Sucesso";
        }
    }
}