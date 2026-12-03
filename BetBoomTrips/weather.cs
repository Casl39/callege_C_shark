using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Net.Http;

namespace BetBoomTrips
{
    public partial class weather : Form
    {
        private HttpClient client = new HttpClient();
        private const string API_KEY = "2313b087e33421302d01fc7b0c86c4ec";
        public weather() 
        {
            InitializeComponent();
            info.Text = $"Погода в г. :\n" +
                          $"🌡️ Температура: \n" +
                          $"🥶 Ощущается как: \n" +
                          $"💧 Влажность: \n" +
                          $"📊 Давление: \n" +
                          $"💨 Ветер: \n" +
                          "☁️ Погода:";
        }

        private void weather_Load(object sender, EventArgs e)
        {

        }
        private void DisplayWeather(OpenWeatherRespone data)
        {
            string weatherDescription = "неизвестно";
            string mainWeather = "неизвестно";
            string emoji = "🌈";

            if (data.Weather != null && data.Weather.Length > 0)
            {
                weatherDescription = data.Weather[0].Description ?? "неизвестно";
                mainWeather = data.Weather[0].Main ?? "неизвестно";
                // emoji = GetWeatherEmoji(mainWeather);
            }
            info.Text = $"Погода в г. {data.Name}, {data.Sys.Country}:\n" +
                          $"🌡️ Температура: {data.Main.Temp}°C\n" +
                          $"🥶 Ощущается как: {data.Main.Feels_Like}°C\n" +
                          $"💧 Влажность: {data.Main.Humidity}%\n" +
                          $"📊 Давление: {data.Main.Pressure} гПа\n" +
                          $"💨 Ветер: {data.Wind.Speed} м/с\n" +
                          $"{emoji}Погода: {data.Weather[0].Description}\n" +
                          $"🌡️ Максимальная температура: {data.Main.temp_max}°C\n" +
                          $"🌡️ Минимальная температура: {data.Main.temp_min}°C\n" +
                          $"💨 Количество облаков: {data.Clouds.all}\n";
        }

        private async void button1_Click_1(object sender, EventArgs e)
        {
            string cityName = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(cityName))
            {
                MessageBox.Show("Введите название города");
                return;
            }
            try
            {
                // API запрос по названию города
                string url = $"http://api.openweathermap.org/data/2.5/weather?q={cityName}" +
                             $"&units=metric&appid={API_KEY}&lang=ru";

                var response = await client.GetAsync(url);

                // Убедимся, что запрос успешен
                if (response.IsSuccessStatusCode)
                {
                    // Читаем содержимое ответа
                    string json = await response.Content.ReadAsStringAsync();

                    // Выведем сырой JSON для отладки
                    Console.WriteLine("Получен JSON:");
                    Console.WriteLine(json);
                    //MessageBox.Show(json, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    // Десериализуем JSON
                    var weatherData = JsonConvert.DeserializeObject<OpenWeatherRespone>(json);

                    // Проверяем, что данные не null
                    if (weatherData != null)
                    {
                        DisplayWeather(weatherData);
                    }
                    else
                    {
                        MessageBox.Show("Ошибка: не удалось разобрать данные погоды");
                    }
                }
                else
                {
                    MessageBox.Show($"Ошибка сервера: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
