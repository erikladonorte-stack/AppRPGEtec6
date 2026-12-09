using AppRpgEtec.Models;
using System.Collections.ObjectModel;

namespace AppRpgEtec.Services.PersonagemHabilidades
{
    public class PersonagemHabilidadeService
    {
        private readonly Request _request;
        private string _token;
        private const string apiUrlBase = "https://rpgapi3ds2026-2-fsf6e4d0b2hjh7bc.mexicocentral-01.azurewebsites.net/PersonagemHabilidades/";

        public PersonagemHabilidadeService(string token)
        {
            _request = new Request();
            _token = token;
        }

        public async Task<ObservableCollection<PersonagemHabilidade>> GetPersonagemHabilidadesAsync(int personagemId)
        {
            string urlComplementar = string.Format("{0}", personagemId);
            ObservableCollection<PersonagemHabilidade> listaPH = await
                _request.GetAsync<ObservableCollection<PersonagemHabilidade>>(apiUrlBase + urlComplementar, _token);
            return listaPH;
        }

        public async Task<ObservableCollection<Habilidade>> GetHabilidadesAsync()
        {
            string urlComplementar = string.Format("{0}", "GetHabilidades");
            ObservableCollection<Habilidade> listaHabilidades = await
                _request.GetAsync<ObservableCollection<Habilidade>>(apiUrlBase + urlComplementar, _token);
            return listaHabilidades;
        }
    }
}
