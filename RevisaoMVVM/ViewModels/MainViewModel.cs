using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace RevisaoMVVM.ViewModels
{
    public partial class MainViewModel : INotifyPropertyChanged
    {
        private string usuario;
        private string senha;
        private string mensagem;
        private string mensagemCor;
        private string horaLogin;

        public string Usuario
        {
            get => usuario;
            set
            {
                usuario = value;
                OnPropertyChanged();
            }
        }

        public string Senha
        {
            get => senha;
            set
            {
                senha = value;
                OnPropertyChanged();
            }
        }
        public string MensagemCor
        {
            get => mensagemCor;
            set
            {
                mensagemCor = value;
                OnPropertyChanged();
            }
        }

        public string Mensagem
        {
            get => mensagem;
            set
            {
                mensagem = value;
                OnPropertyChanged();
            }
        }

        public ICommand EntrarCommand { get; }

        public MainViewModel()
        {
            EntrarCommand = new Command(ExecutarLogin);
        }

        public void ExecutarLogin()
        {
            if (Usuario == "Admin" && Senha == "123")
            {
                mensagemCor = Colors.Green.ToHex();
                string horaLogin = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                Mensagem = $"Login realizado com sucesso em {horaLogin}.";


            }
            else
            {
                Mensagem = "Usuário ou Senha Inválido";
                MensagemCor = Colors.Red.ToHex();
            }
                
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
