using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace IpInfoAnalyzer
{
    public class IpData
    {
        public string Ip { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string Country { get; set; }
        public string Loc { get; set; }
        public string Org { get; set; }
        public string Postal { get; set; }
        public string Timezone { get; set; }
    }

    class Program
    {
        private static readonly HttpClient client = new HttpClient();
        private static readonly string baseUrl = "https://ipinfo.io/";

        static async Task Main(string[] args)
        {
            try
            {
                // 1. Загрузка IP адресов из файла (в данном случае из строки)
                string[] ips = {
                    "5.18.233.41", "46.147.120.9", "91.203.56.188",
                    "89.163.214.77", "138.201.95.12", "54.182.91.203",
                    "51.158.102.66", "133.242.187.19", "3.120.54.98",
                    "177.72.34.90", "203.12.89.45"
                };

                Console.WriteLine($"Загружено {ips.Length} IP-адресов\n");

                // 2. Получение данных по каждому IP
                var ipDataList = new List<IpData>();
                foreach (var ip in ips)
                {
                    Console.Write($"Обрабатываю {ip}... ");
                    var data = await GetIpDataAsync(ip);
                    if (data != null)
                    {
                        ipDataList.Add(data);
                        Console.WriteLine($"OK ({data.Country}, {data.City})");
                    }
                }

                Console.WriteLine("\n" + new string('-', 50));

                // 3. Определение стран и их количества
                var countryGroups = ipDataList
                    .GroupBy(d => d.Country)
                    .OrderByDescending(g => g.Count())
                    .ToList();

                Console.WriteLine("Страны и количество IP-адресов:");
                foreach (var group in countryGroups)
                {
                    Console.WriteLine($"{group.Key} - {group.Count()}");
                }

                // 4. Города для страны с наибольшим количеством IP
                if (countryGroups.Any())
                {
                    var topCountry = countryGroups.First();
                    Console.WriteLine($"\nСтрана с наибольшим количеством IP: {topCountry.Key}");
                    Console.WriteLine("Города:");

                    var cities = topCountry
                        .Where(d => !string.IsNullOrEmpty(d.City))
                        .Select(d => d.City)
                        .Distinct()
                        .ToList();

                    foreach (var city in cities)
                    {
                        Console.WriteLine($"  {city}");
                    }
                }

                Console.WriteLine("\nОбработка завершена!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        // 2. Функция для получения данных IP
        static async Task<IpData> GetIpDataAsync(string ip)
        {
            try
            {
                string url = $"{baseUrl}{ip}/json";
                var response = await client.GetStringAsync(url);
                var data = JsonConvert.DeserializeObject<IpData>(response);
                data.Ip = ip; // Сохраняем исходный IP
                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обработке {ip}: {ex.Message}");
                return null;
            }
        }
    }
}