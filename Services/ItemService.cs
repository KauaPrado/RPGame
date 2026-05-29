using RPGame.Models;
using RPGame.Repositories;

namespace RPGame.Services
{
    public class ItemService
    {
        private readonly ItemRepository _repository;

        public ItemService(ItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Item>> ObterTodosAsync()
        {
            return await _repository.ObterTodosAsync();
        }

        public async Task<string> AdicionarAsync(Item item)
        {
            if (string.IsNullOrWhiteSpace(item.Nome))
                return "O nome do item é obrigatório.";

            if (item.Poder <= 0)
                return "O poder do item deve ser maior que zero.";

            await _repository.AdicionarAsync(item);
            return "Sucesso";
        }
    }
}