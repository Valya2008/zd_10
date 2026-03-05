using System;
using System.Windows.Forms;

namespace zd_10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // метод принимает строку 'name' и выводит её в список
        void SayHelloTo(string name)
        {
            // формирование строки: Hello, имя!
            string message = $"Hello, {name}!";

            // добавление результата в ListBox
            listBoxResults.Items.Add(message);
        }

        private void btnGreet_Click(object sender, EventArgs e)
        {
            // берем текст из TextBox
            string userName = txtName.Text;

            //  проверяем, не пустое ли поле 
            if (!string.IsNullOrWhiteSpace(userName))
            {
                // вызываем наш метод и передаем ему имя из поля ввода
                SayHelloTo(userName);

                // очищаем поле ввода для следующего имени
                txtName.Clear();
                // ставим курсор обратно в поле ввода
                txtName.Focus();
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите имя!");
            }
        }
    }
}