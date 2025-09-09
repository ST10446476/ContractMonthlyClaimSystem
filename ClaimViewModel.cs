using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ContractClaimsPrototype.Models;

namespace ContractClaimsPrototype.ViewModels
{
    public class ClaimViewModel : INotifyPropertyChanged
    {
        private Claim _claim;

        public ClaimViewModel()
        {
            _claim = new Claim { ClaimId = 1, Month = DateTime.Today, Amount = 0, Status = ClaimStatus.Draft };
        }

        public DateTime Month
        {
            get => _claim.Month;
            set { _claim.Month = value; OnPropertyChanged(); }
        }

        public decimal Amount
        {
            get => _claim.Amount;
            set { _claim.Amount = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get => _claim.Description;
            set { _claim.Description = value; OnPropertyChanged(); }
        }

        public ClaimStatus Status
        {
            get => _claim.Status;
            set { _claim.Status = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
