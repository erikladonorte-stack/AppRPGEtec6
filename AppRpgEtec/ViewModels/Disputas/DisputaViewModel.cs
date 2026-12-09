using AppRpgEtec.Models;
using AppRpgEtec.Services.Disputas;
using AppRpgEtec.Services.PersonagemHabilidades;
using AppRpgEtec.Services.Personagens;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace AppRpgEtec.ViewModels.Disputas
{
    public class DisputaViewModel : BaseViewModel
    {
        private PersonagemService pService;
        private DisputaService dService;
        private PersonagemHabilidadeService phService;

        public ObservableCollection<Personagem> PersonagensEncontrados { get; set; }
        public ObservableCollection<PersonagemHabilidade> Habilidades { get; set; }
        public Personagem Atacante { get; set; }
        public Personagem Oponente { get; set; }
        public Disputa DisputaPersonagens { get; set; }

        public DisputaViewModel()
        {
            string token = Preferences.Get("UsuarioToken", string.Empty);
            pService = new PersonagemService(token);
            dService = new DisputaService(token);
            phService = new PersonagemHabilidadeService(token);

            Atacante = new Personagem();
            Oponente = new Personagem();
            DisputaPersonagens = new Disputa();

            PersonagensEncontrados = new ObservableCollection<Personagem>();
            Habilidades = new ObservableCollection<PersonagemHabilidade>();

            PesquisarPersonagensCommand =
                new Command<string>(async (string pesquisa) => { await PesquisarPersonagens(pesquisa); });

            DisputaComArmaCommand =
                new Command(async () => { await ExecutarDisputaArmada(); });

            DisputaComHabilidadeCommand =
                new Command(async () => { await ExecutarDisputaHabilidades(); });

            DisputaGeralCommand =
                new Command(async () => { await ExecutarDisputaGeral(); });
        }

        public ICommand PesquisarPersonagensCommand { get; set; }
        public ICommand DisputaComArmaCommand { get; set; }
        public ICommand DisputaComHabilidadeCommand { get; set; }
        public ICommand DisputaGeralCommand { get; set; }

        public string DescricaoPersonagemAtacante
        {
            get => Atacante?.Nome ?? string.Empty;
        }

        public string DescricaoPersonagemOponente
        {
            get => Oponente?.Nome ?? string.Empty;
        }

        // ---------- Pesquisa ----------
        public async Task PesquisarPersonagens(string textoPesquisaPersonagem)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textoPesquisaPersonagem))
                    return;

                PersonagensEncontrados = await pService.GetByNomeAproximadoAsync(textoPesquisaPersonagem)
                                         ?? new ObservableCollection<Personagem>();
                OnPropertyChanged(nameof(PersonagensEncontrados));
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage
                    .DisplayAlertAsync("Ops", ex.Message + " Detalhes: " + ex.InnerException, "Ok");
            }
        }

        private string textoBuscaDigitado = string.Empty;
        public string TextoBuscaDigitado
        {
            get { return textoBuscaDigitado; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    textoBuscaDigitado = value;
                    _ = PesquisarPersonagens(textoBuscaDigitado);
                }
                else
                {
                    textoBuscaDigitado = string.Empty;
                    PersonagensEncontrados?.Clear();
                }
            }
        }

        // ---------- Seleção de Atacante / Oponente ----------
        public async void SelecionarPersonagem(Personagem p)
        {
            try
            {
                string tipoCombatente = await Application.Current.MainPage
                    .DisplayActionSheetAsync("Atacante ou Oponente?", "Cancelar", null, "Atacante", "Oponente");

                if (tipoCombatente == "Atacante")
                {
                    habilidadeSelecionada = null; //Limpa a habilidade do atacante anterior
                    OnPropertyChanged(nameof(HabilidadeSelecionada));

                    await this.ObterHabilidadesAsync(p.Id);
                    Atacante = p;
                    OnPropertyChanged(nameof(DescricaoPersonagemAtacante));
                }
                else if (tipoCombatente == "Oponente")
                {
                    Oponente = p;
                    OnPropertyChanged(nameof(DescricaoPersonagemOponente));
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage
                    .DisplayAlertAsync("Ops", ex.Message + " Detalhes: " + ex.InnerException, "Ok");
            }
        }

        private Personagem personagemSelecionado;
        public Personagem PersonagemSelecionado
        {
            get { return personagemSelecionado; }
            set
            {
                if (value != null)
                {
                    personagemSelecionado = value;
                    SelecionarPersonagem(personagemSelecionado);
                    OnPropertyChanged();
                    PersonagensEncontrados?.Clear();
                }
            }
        }

        // ---------- Habilidades ----------
        public async Task ObterHabilidadesAsync(int personagemId)
        {
            try
            {
                Habilidades = await phService.GetPersonagemHabilidadesAsync(personagemId)
                              ?? new ObservableCollection<PersonagemHabilidade>();
                OnPropertyChanged(nameof(Habilidades));

                if (Habilidades.Count == 0)
                {
                    await Application.Current.MainPage
                        .DisplayAlertAsync("Atenção", "Este personagem não possui habilidades cadastradas.", "Ok");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage
                    .DisplayAlertAsync("Ops", ex.Message + " Detalhes: " + ex.InnerException, "Ok");
            }
        }

        private PersonagemHabilidade habilidadeSelecionada;
        public PersonagemHabilidade HabilidadeSelecionada
        {
            get { return habilidadeSelecionada; }
            set
            {
                if (value != null)
                {
                    habilidadeSelecionada = value;
                    OnPropertyChanged();
                }
            }
        }

        // ---------- Verificação antes das disputas ----------
        private async Task<bool> CombatentesSelecionados()
        {
            if (Atacante == null || Atacante.Id == 0 || Oponente == null || Oponente.Id == 0)
            {
                await Application.Current.MainPage
                    .DisplayAlertAsync("Atenção", "Selecione o atacante e o oponente.", "Ok");
                return false;
            }
            return true;
        }

        // ---------- Disputas ----------
        private async Task ExecutarDisputaArmada()
        {
            try
            {
                if (!await CombatentesSelecionados())
                    return;

                DisputaPersonagens = new Disputa();
                DisputaPersonagens.AtacanteId = Atacante.Id;
                DisputaPersonagens.OponenteId = Oponente.Id;
                DisputaPersonagens = await dService.PostDisputaComArmaAsync(DisputaPersonagens);

                await Application.Current.MainPage
                    .DisplayAlertAsync("Resultado", DisputaPersonagens?.Narracao ?? "Sem narração.", "Ok");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage
                    .DisplayAlertAsync("Ops", ex.Message + " Detalhes: " + ex.InnerException, "Ok");
            }
        }

        private async Task ExecutarDisputaHabilidades()
        {
            try
            {
                if (!await CombatentesSelecionados())
                    return;

                if (habilidadeSelecionada == null)
                {
                    await Application.Current.MainPage
                        .DisplayAlertAsync("Atenção", "Selecione uma habilidade do atacante.", "Ok");
                    return;
                }

                DisputaPersonagens = new Disputa();
                DisputaPersonagens.AtacanteId = Atacante.Id;
                DisputaPersonagens.OponenteId = Oponente.Id;
                DisputaPersonagens.HabilidadeId = habilidadeSelecionada.HabilidadeId;
                DisputaPersonagens = await dService.PostDisputaComHabilidadesAsync(DisputaPersonagens);

                await Application.Current.MainPage
                    .DisplayAlertAsync("Resultado", DisputaPersonagens?.Narracao ?? "Sem narração.", "Ok");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage
                    .DisplayAlertAsync("Ops", ex.Message + " Detalhes: " + ex.InnerException, "Ok");
            }
        }

        private async Task ExecutarDisputaGeral()
        {
            try
            {
                ObservableCollection<Personagem> lista = await pService.GetPersonagensAsync();

                DisputaPersonagens = new Disputa();
                DisputaPersonagens.ListaIdPersonagens = lista.Select(x => x.Id).ToList();

                DisputaPersonagens = await dService.PostDisputaGeralAsync(DisputaPersonagens);

                string resultados = DisputaPersonagens?.Resultados != null
                    ? string.Join(" | ", DisputaPersonagens.Resultados)
                    : "Sem resultados.";

                await Application.Current.MainPage
                    .DisplayAlertAsync("Resultado", resultados, "Ok");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage
                    .DisplayAlertAsync("Ops", ex.Message + " Detalhes: " + ex.InnerException, "Ok");
            }
        }
    }
}