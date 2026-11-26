using Hangman.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;

namespace Hangman.Service
{
    public class StatMethods
    {
        private readonly JsonSerializerOptions jsonOptions = new() 
        { WriteIndented = true, Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic) };
        private string filePath = "Stat.json";

        public Statistics Load()
        {

            if (!File.Exists(filePath))
                return new Statistics();

            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<Statistics>(json, jsonOptions)
                   ?? new Statistics();
        }

        public void Save(Statistics stats)
        {
            if (stats == null) return;
            string json = JsonSerializer.Serialize(stats, jsonOptions);
            File.WriteAllText(filePath, json);
        }
    }
}
