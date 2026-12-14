using Microsoft.EntityFrameworkCore;
using MVVM.Data;
using MVVM.Models;
using MVVM.View;
using MVVM.View.Contorls.ListItems;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace MVVM.ViewModels
{
    public class AdminContolVM: INotifyPropertyChanged
    {
        public ItemProductControl selectedProduct { get; set; }
        private ApplicationContext _context;
        public User User { get; set; }
        public ObservableCollection<UserControl> ListItemProduct 
        { 
            get; 
            set
            { 
                field = value; 
                OnPropertyChanged("ListItemProduct");
            } 
        }
        public ObservableCollection<Product> Products 
        { 
            get
            {
                return field;
            }
            set
            {
                field = value;
            } 
        }
        public AdminContolVM(User user)
        {
            _context = new ApplicationContext();
            this.User = user;
            Products = _context.Products.Local.ToObservableCollection();
            ListItemProduct = InitItemProduct(Products);
        }

        private ObservableCollection<UserControl> InitItemProduct(ObservableCollection<Product> products)
        {
            ObservableCollection<UserControl> result = new ();

            foreach (var product in products)
            {
                result.Add(new ItemProductControl(product));
            }

            return result;
        }
        public RelayCommand ExitAuthCommand
        {
            get
            {
                return field ??
                  (field = new RelayCommand(obj =>
                  {
                      var currentWindow = Application.Current.Windows
                        .OfType<Window>()
                        .FirstOrDefault(w => w.IsActive)
                        ?? Application.Current.MainWindow;
                      try
                      {

                          currentWindow.Visibility = Visibility.Hidden;
                          var newWindow = (Window)Activator.CreateInstance(currentWindow.GetType());

                          newWindow.Show();
                          currentWindow.Close();
                      }
                      catch
                      {
                          currentWindow.Close();
                      }
                  }));
            }
        }
        public RelayCommand AddCommand
        {
            get
            {
                return field ??
                  (field = new RelayCommand(obj =>
                  {
                      AddProductWindow addProduct = new();
                      if(addProduct.ShowDialog() == true)
                      {
                          _context.Products.Add(addProduct.NewProduct);
                          _context.SaveChanges();

                          ListItemProduct = InitItemProduct(Products);
                      }
                  }));
            }
        }

        public RelayCommand RemoveCommand
        {
            get
            {
                return field ??
                  (field = new RelayCommand(obj =>
                  {
                      if(selectedProduct != null)
                      {
                          if(selectedProduct.DataContext is Product product)
                          {
                              _context.Products.Remove(product);
                              _context.SaveChanges();

                              ListItemProduct = InitItemProduct(Products);
                          }
                          
                      }
                  }));
            }
        }
        public RelayCommand EdithCommand
        {
            get
            {
                return field ??
                  (field = new RelayCommand(obj =>
                  {
                      Product product = (Product)selectedProduct.DataContext;
                      EdithProductWindow edithProduct = new(product);

                      if(edithProduct.ShowDialog() == true)
                      {
                          product.Count = edithProduct.NewProduct.Count;
                          product.Name = edithProduct.NewProduct.Name;
                          product.Discont = edithProduct.NewProduct.Discont;
                          product.Description = edithProduct.NewProduct.Description;
                          product.Price = edithProduct.NewProduct.Price;
                          product.ImagePath = edithProduct.NewProduct.ImagePath;

                          _context.Entry(product).State = EntityState.Modified;
                          _context.SaveChanges();
                      }
                  }));
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
