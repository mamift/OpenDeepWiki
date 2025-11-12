using Wpf.Ui.Abstractions.Controls;

namespace KWikiDesktop.Views
{
    public partial class DataPage : INavigableView<DataPageVm>
    {
        public DataPageVm ViewModel { get; }

        public DataPage(DataPageVm pageVm)
        {
            ViewModel = pageVm;
            DataContext = this;

            InitializeComponent();
        }
    }
}
