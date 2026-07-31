using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;

namespace MyUI.Services
{
    /// <summary>
    /// Bir sayfa icin yardim icerigi (wwwroot/help/help-tablet.json'dan yuklenir).
    /// </summary>
    public class HelpItem
    {
        public string Baslik { get; set; }
        public string Amac { get; set; }
        public string Onkosul { get; set; }
        public string Sonra { get; set; }
        public string[] Butonlar { get; set; }
        public string Istasyon { get; set; }
        public string Notlar { get; set; }
    }

    /// <summary>
    /// Sayfa-ici yardim icerigini route bazinda saglar.
    /// Program.cs'te singleton kaydedilir; PageHelp bileseni tarafindan kullanilir.
    /// </summary>
    public class HelpService
    {
        private readonly Dictionary<string, HelpItem> _data =
            new Dictionary<string, HelpItem>(StringComparer.OrdinalIgnoreCase);

        public HelpService(IWebHostEnvironment env)
        {
            try
            {
                var root = env != null ? env.WebRootPath : null;
                if (string.IsNullOrEmpty(root)) return;
                var path = Path.Combine(root, "help", "help-tablet.json");
                if (!File.Exists(path)) return;

                var json = File.ReadAllText(path);
                var opt = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var d = JsonSerializer.Deserialize<Dictionary<string, HelpItem>>(json, opt);
                if (d != null)
                {
                    foreach (var kv in d) _data[kv.Key] = kv.Value;
                }
            }
            catch
            {
                // Yardim icerigi yuklenemezse uygulama calismaya devam etsin.
            }
        }

        /// <summary>Route'a karsilik gelen yardim icerigini doner (yoksa null).</summary>
        public HelpItem Get(string route)
        {
            if (string.IsNullOrEmpty(route)) return null;
            HelpItem item;
            if (_data.TryGetValue(route, out item)) return item;
            if (route.Length > 1 && route.EndsWith("/"))
            {
                var trimmed = route.TrimEnd('/');
                if (_data.TryGetValue(trimmed, out item)) return item;
            }
            return null;
        }
    }
}
