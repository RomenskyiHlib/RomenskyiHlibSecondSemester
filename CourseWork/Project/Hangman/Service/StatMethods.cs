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
    public static class StatMethods
    {
        private static readonly JsonSerializerOptions jsonOptions = new() 
        { WriteIndented = true, Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic) };
        private static string filePath = "Stat.json";

        public static bool Exists()
        {
            return File.Exists(filePath);
        }

        public static async Task<Statistics> LoadAsync()
        {
            using FileStream stream = new FileStream(filePath, FileMode.Open);
            return await JsonSerializer.DeserializeAsync<Statistics>(stream, jsonOptions)
                   ?? new Statistics();
        }

        public static async Task SaveAsync(Statistics stats)
        {
            using FileStream stream = new FileStream(filePath, FileMode.Create);
            await JsonSerializer.SerializeAsync(stream, stats, jsonOptions);
        }

        public static void Delete()
        {
            File.Delete(filePath);
        }
    }
}
