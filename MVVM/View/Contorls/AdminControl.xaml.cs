using MVVM.Models;
using MVVM.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace MVVM.View.Contorls
{
    public partial class AdminControl : UserControl
    {
        public AdminControl(User user)
        {
            InitializeComponent();

            AdminContolVM contolVM = new AdminContolVM(user);
            DataContext = contolVM;
        }
    }
}
