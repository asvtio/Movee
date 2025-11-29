using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MovieOption
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Console.WriteLine("Начало");

                string username = txtUsername.Text;
                string password = txtPassword.Password;
                string confirmPassword = txtConfirmPassword.Password;

                Console.WriteLine($"Введенные данные: {username}, пароль: {password.Length} символов");

                if (string.IsNullOrWhiteSpace(username))
                {
                    txtMessage.Text = "Введите имя пользователя";
                    Console.WriteLine("Ошибка: пустое имя пользователя");
                    return;
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    txtMessage.Text = "Введите пароль";
                    Console.WriteLine("Ошибка: пустой пароль");
                    return;
                }

                if (password != confirmPassword)
                {
                    txtMessage.Text = "Пароли не совпадают";
                    Console.WriteLine("Ошибка: пароли не совпадают");
                    return;
                }

                if (password.Length < 6)
                {
                    txtMessage.Text = "Пароль должен быть не менее 6 символов";
                    Console.WriteLine("Ошибка: короткий пароль");
                    return;
                }

                Console.WriteLine("Валидация пройдена, вызываем DatabaseHelper.RegisterUser");

                bool success = DatabaseHelper.RegisterUser(username, password);

                Console.WriteLine($"Результат регистрации: {success}");

                if (success)
                {
                    MessageBox.Show("Регистрация успешна!", "Успех");
                    this.Close();
                }
                else
                {
                    txtMessage.Text = "Пользователь с таким именем уже существует";
                    Console.WriteLine("Регистрация не удалась - пользователь существует");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ИСКЛЮЧЕНИЕ: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }

            Console.WriteLine("конец регистрации");
        }
    }
}