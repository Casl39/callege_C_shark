using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BetBoomTrips
{
    public class OpenWeatherRespone
    {
        public string Name { get; set; }
        public Sys Sys { get; set; }
        public Main Main { get; set; }
        public Wind Wind { get; set; }
        public Weather[] Weather { get; set; }
        public Clouds Clouds { get; set; }
    }
    public class Sys
    {
        public string Country { get; set; }
    }
    public class Main
    {
        public double Temp { get; set; }
        public double Feels_Like { get; set; }
        public int Humidity { get; set; }
        public int Pressure { get; set; }
        public string temp_min { get; set; }
        public string temp_max { get; set; }
    }
    public class Wind
    {
        public double Speed { get; set; }
    }
    public class Weather
    {
        public string Main { get; set; }
        public string Description { get; set; }
    }
    public class Clouds
    {
        public int all { get; set; }
    }
}
