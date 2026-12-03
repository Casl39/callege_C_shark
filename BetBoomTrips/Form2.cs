using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BetBoomTrips
{
    public partial class regist : Form
    {
        public regist()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void signIn_Click(object sender, EventArgs e)
        {
            DateTime d = DateTime.Today.AddYears(-14);
            if (fullName.Text == "")
            {
                MessageBox.Show("Заполните своё ФИО", "Пустые поля", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!male.Checked && !female.Checked)
            {
                MessageBox.Show("Выберете пол", "Пустые поля", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (born.Value.Date > d)
            {
                MessageBox.Show("Вам должно быть больше 14 лет", "Вы маленький", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Regex.IsMatch(email.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Email введен неправильно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!number.MaskCompleted)
            {
                MessageBox.Show("Напишите номер телефона", "Пустые поля", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
<<<<<<< Updated upstream
            if(!Regex.IsMatch(password1.Text, @"^(?=.*[A-Z])(?=.*\d).{6,}$")) //ASDFGHJNBVVCDDFk
=======
            if(!Regex.IsMatch(password1.Text, @"^(?=.*[A-Z])(?=.*\d).{6,}$"))
>>>>>>> Stashed changes
            {
                MessageBox.Show("Ваш пароль слишком простой", "Пароль", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(password1.Text != password2.Text)
            {
                MessageBox.Show("Пароли не совпадают", "Пароли", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!checkBox1.Checked)
            {
                MessageBox.Show("Нужно согласиться с соглашением", "Соглашение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectingString = @"Data Source=(localdb)\mssqllocaldb;Initial Catalog=TourismDB;Integrated Security=True";


            string query = @"INSERT INTO dbo.Trips (title, description, price, destination, duration,image_filename, start_date, end_date, created_at) 
                     VALUES (@title, @description, @price, @destination, @duration, @img_filename, @start_date, @end_date, @created_at)";

            using (SqlConnection connection = new SqlConnection(connectingString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@FULLname", fullName.Text);
                        if (male.Checked)
                        {
                            command.Parameters.AddWithValue("@gender", true);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@gender", false);
                        }

                        command.Parameters.AddWithValue("@date", born.Value.Date);
                        command.Parameters.AddWithValue("@email", email.Text);
                        command.Parameters.AddWithValue("@login", loginSign.Text);
                        command.Parameters.AddWithValue("@password", password1.Text);
                        command.Parameters.AddWithValue("@question", comboBox1.Text);
                        command.Parameters.AddWithValue("@answer", textQueson.Text);
                        command.Parameters.AddWithValue("@number", number.Text);
                        command.Parameters.AddWithValue("@created_at", DateTime.Today);
                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Поездка добавлена", "Успех");
                        }
                        else
                        {
                            MessageBox.Show("Поездка не добавлена ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Неправильная БД: " + ex.Message, "Ошибка соединения", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void back_Click(object sender, EventArgs e)
        {
            Afto betBoomTrips = new Afto();
            betBoomTrips.Show();
            this.Hide();
        }
    }
}
