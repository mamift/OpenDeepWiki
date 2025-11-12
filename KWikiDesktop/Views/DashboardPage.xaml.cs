using Wpf.Ui.Abstractions.Controls;

namespace KWikiDesktop.Views
{
    public partial class DashboardPage : INavigableView<DashboardPageVm>
    {
        public DashboardPageVm ViewModel { get; }

        public DashboardPage(DashboardPageVm pageVm)
        {
            ViewModel = pageVm;
            DataContext = this;

            InitializeComponent();
        }
    }
}
