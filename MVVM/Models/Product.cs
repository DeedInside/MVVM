using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MVVM.Models
{
    public class Product: INotifyPropertyChanged
    {
        public int Id { get; set { field = value; OnPropertyChanged("Id"); } }
        public string Name { get; set { field = value; OnPropertyChanged("Name"); } }
        public string Description { get; set { field = value; OnPropertyChanged("Description"); } }
        public double Price { get; set { field = value; OnPropertyChanged("Price"); } }
        public string ImagePath { get; set { field = value; OnPropertyChanged("ImagePath"); } }
        public int Discont { get; set { field = value; OnPropertyChanged("Discont"); } }
        public int Count { get; set { field = value; OnPropertyChanged("Count"); } }

        public Product() { }

        public override string ToString()
        {
            return $"{Id}: {Name} - {Description}";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
