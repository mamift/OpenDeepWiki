using Wpf.Ui.Abstractions.Controls;

namespace KWikiDesktop.Views
{
    public partial class SettingsPage : INavigableView<SettingsPageVm>
    {
        public SettingsPageVm ViewModel { get; }

        public SettingsPage(SettingsPageVm pageVm)
        {
            ViewModel = pageVm;
            DataContext = this;

            InitializeComponent();
        }
    }
}
