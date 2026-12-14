using Microsoft.Win32;
using MVVM.Models;
using System.IO;
using System.Windows;

namespace MVVM.View
{
    public partial class EdithProductWindow : Window
    {
        public Product OldProduct { get; set; }
        public Product? NewProduct { get; set; }
        public EdithProductWindow(Product product)
        {
            InitializeComponent();
            OldProduct = product;
            DataContext = this;
        }

        public RelayCommand AddCommand
        {
            get
            {
                return field ??
                  (field = new RelayCommand(obj =>
                  {
                      if (!string.IsNullOrWhiteSpace(OldProduct.Name) &&
                          !string.IsNullOrWhiteSpace(OldProduct.Description) &&
                          !string.IsNullOrWhiteSpace(OldProduct.ImagePath) &&
                          OldProduct.Count >= 0 &&
                          OldProduct.Price > 0 &&
                          OldProduct.Discont >= 0
                      )
                      {
                          NewProduct = new()
                          {
                              Name = OldProduct.Name,
                              Count = OldProduct.Count,
                              Description = OldProduct.Description,
                              Discont = OldProduct.Discont,
                              ImagePath = OldProduct.ImagePath,
                              Price = OldProduct.Price,
                          };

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

                      if (fileDialog.ShowDialog() == true)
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
