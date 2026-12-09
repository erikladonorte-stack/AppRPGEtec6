using AppRpgEtec.Services.Usuarios;
using Azure.Storage.Blobs;
using System;
using System.IO;

namespace AppRpgEtec.ViewModels
{
    public class AppShellViewModel : BaseViewModel
    {
        private UsuarioService uService;


        private static string conexaoAzureStorage = "DefaultEndpointsProtocol=https;AccountName=etecstorageluiz;AccountKey=DG56I9Z2zW4urg4lRXVqns6uutYv6q0Q5pDrcP1Yn36WGYtjEXKovu1f3VV6hbtAFhq9dVXjesVd+AStoMbrAA==;EndpointSuffix=core.windows.net";
      
        private static string container = "arquivos"; 

        public AppShellViewModel()
        {
            string token = Preferences.Get("UsuarioToken", string.Empty);
            uService = new UsuarioService(token);

            CarregarUsuarioAzure();
        }

        private byte[] foto;
        public byte[] Foto
        {
            get => foto;
            set
            {
                foto = value;
                OnPropertyChanged();
            }
        }

        public async void CarregarUsuarioAzure()
        {
            try
            {
                int usuarioId = Preferences.Get("UsuarioId", 0);
                string filename = $"{usuarioId}.jpg";
                var blobClient = new BlobClient(conexaoAzureStorage, container, filename);

                if (blobClient.Exists())
                {
                    Byte[] fileBytes;

                    using (MemoryStream ms = new MemoryStream())
                    {
                        blobClient.OpenRead().CopyTo(ms);
                        fileBytes = ms.ToArray();
                    }
                    Foto = fileBytes;
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage
                    .DisplayAlert("Ops", ex.Message + " Detalhes: " + ex.InnerException, "Ok");
            }
        }
    }
}