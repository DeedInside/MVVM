using Microsoft.Win32;
using MVVM.Models;
using System.IO;
using System.Windows;

namespace MVVM.View
{
    public partial class AddProductWindow : Window
    {
        public Product? NewProduct { get; set; } = new();
        public AddProductWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        public RelayCommand AddCommand
        {
            get
            {
                return field ??
                  (field = new RelayCommand(obj =>
                  {
                      if(!string.IsNullOrWhiteSpace(NewProduct.Name) &&
                          !string.IsNullOrWhiteSpace(NewProduct.Description) &&
                          !string.IsNullOrWhiteSpace(NewProduct.ImagePath) &&
                          NewProduct.Count >= 0 &&
                          NewProduct.Price > 0 &&
                          NewProduct.Discont >= 0
                      )
                      {
                          DialogResult = true;
                      }
                      else
                      {
                          MessageBox.Show("Заполните все поля");
                      }
                  }));
            }
        }
        public RelayCommand AddImagePathCommand
        {
            get
            {
                return field ??
                  (field = new RelayCommand(obj =>
                  {
                      OpenFileDialog fileDialog = new();

                      if(fileDialog.ShowDialog() == true)
                      {
                          NewProduct.ImagePath = fileDialog.SafeFileName;
                          File.Copy(fileDialog.FileName, Path.Combine("Source", "Images", "Products", fileDialog.SafeFileName), true);
                      }
                  }));
            }
        }
        public RelayCommand ExitCommand
        {
            get
            {
                return field ??
                  (field = new RelayCommand(obj =>
                  {
                      DialogResult = false;
                  }));
            }
        }
    }
}
