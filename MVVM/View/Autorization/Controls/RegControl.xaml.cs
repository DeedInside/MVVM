using MVVM.Data;
using MVVM.Models;
using System.Printing;
using System.Windows;
using System.Windows.Controls;

namespace MVVM.View.Controls
{
    public partial class RegControl : UserControl
    {
        private ApplicationContext _context;
        public RegControl()
        {
            InitializeComponent();
            DataContext = this;
            _context = new ApplicationContext();
        }
        public event EventHandler? ButtonClicAuth;
        public string Login { get; set; } = "";
        public string OnePassword { get; set; } = "";
        public string TwoPassword { get; set; } = "";

        public RelayCommand RegCommand
        {
            get
            {
                return field ??
                  (field = new RelayCommand(obj =>
                  {
                      if(!string.IsNullOrWhiteSpace(Login) && !string.IsNullOrWhiteSpace(OnePassword) 
                      &&!string.IsNullOrWhiteSpace(TwoPassword))
                      {
                          if(OnePassword == TwoPassword)
                          {
                              User? user = _context.Users.FirstOrDefault(q => q.Login == Login);
                              if(user == null)
                              {
                                  User regUser = new User()
                                  {
                                      Login = Login,
                                      Password = OnePassword, 
                                      Role = _context.Roles.FirstOrDefault(q => q.Name == "user") //
                                  };

                                  _context.Users.Add(regUser);
                                  _context.SaveChanges();
                                  ButtonClicAuth?.Invoke(this, EventArgs.Empty);
                              }
                              else
                              {
                                  MessageBox.Show("Логин занят");
                              }
                          }
                          else
                          {
                              MessageBox.Show("Пароли не совпадают");
                          }
                      }
                      else
                      {
                          MessageBox.Show("Заполните все поля");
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
                      ButtonClicAuth?.Invoke(this, EventArgs.Empty);
                  }));
            }
        }
    }
}
