using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace ContractClaimsPrototype.ViewModels
{
    public class MainViewModel : System.ComponentModel.INotifyPropertyChanged
    {
        public MainViewModel()
        {
            ShowSubmitViewCommand = new RelayCommand(_ => ShowSubmitView());
            ShowMyClaimsCommand = new RelayCommand(_ => ShowMyClaims());
            ShowAdminCommand = new RelayCommand(_ => ShowAdmin());

            CurrentView = new Views.SubmitClaimView { DataContext = new ClaimViewModel() };
            Claims = new ObservableCollection<Models.Claim>();
        }

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(nameof(CurrentView)); }
        }

        public ObservableCollection<Models.Claim> Claims { get; }

        public ICommand ShowSubmitViewCommand { get; }
        public ICommand ShowMyClaimsCommand { get; }
        public ICommand ShowAdminCommand { get; }

        private void ShowSubmitView()
        {
            CurrentView = new Views.SubmitClaimView { DataContext = new ClaimViewModel() };
        }

        private void ShowMyClaims()
        {
            var grid = new DataGrid { IsReadOnly = true, AutoGenerateColumns = false };
            grid.Columns.Add(new DataGridTextColumn { Header = "ClaimId", Binding = new System.Windows.Data.Binding("ClaimId") });
            grid.Columns.Add(new DataGridTextColumn { Header = "Month", Binding = new System.Windows.Data.Binding("Month") });
            grid.Columns.Add(new DataGridTextColumn { Header = "Amount", Binding = new System.Windows.Data.Binding("Amount") });
            grid.Columns.Add(new DataGridTextColumn { Header = "Status", Binding = new System.Windows.Data.Binding("Status") });
            grid.ItemsSource = Claims;
            CurrentView = grid;
        }

        private void ShowAdmin()
        {
            var tb = new TextBlock { Text = "Admin view (prototype): Approve/Reject claims in full app.", TextWrapping = System.Windows.TextWrapping.Wrap };
            CurrentView = tb;
        }

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));
    }
}

