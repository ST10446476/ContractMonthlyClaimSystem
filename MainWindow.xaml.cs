using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;

namespace ContractClaimsPrototype.Views
{
    public partial class SubmitClaimView : UserControl
    {
        public SubmitClaimView()
        {
            InitializeComponent();
        }

        private void Attach_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "All files (*.*)|*.*"
            };
            if (dlg.ShowDialog() == true)
            {
                foreach (var f in dlg.FileNames)
                {
                    AttachmentsList.Items.Add(System.IO.Path.GetFileName(f));
                }
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            StatusText.Text = "Claim marked as Submitted (prototype).";

            if (DataContext is ViewModels.ClaimViewModel vm)
            {
                vm.Status = Models.ClaimStatus.Submitted;
            }
        }
    }
}

