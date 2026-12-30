using System.Collections.Generic;
using UnityEngine;

namespace FindTheExit.Game.Services
{
    // User-visible strings from Resources/Localization/strings.{en,es,fr}.txt,
    // one key=value per line. Anything a translation lacks falls back to English.
    public static class GameText
    {
        private const string DefaultLanguage = "en";

        private static Dictionary<string, string> _strings;

        public static string Get(string key)
        {
            _strings ??= Load(Application.systemLanguage);
            return _strings.TryGetValue(key, out var value) ? value : key;
        }

        public static void Use(SystemLanguage language) => _strings = Load(language);

        private static Dictionary<string, string> Load(SystemLanguage language)
        {
            var strings = new Dictionary<string, string>();
            Read(DefaultLanguage, strings);
            if (language == SystemLanguage.Spanish) Read("es", strings);
            if (language == SystemLanguage.French) Read("fr", strings);
            return strings;
        }

        private static void Read(string language, Dictionary<string, string> into)
        {
            var asset = Resources.Load<TextAsset>($"Localization/strings.{language}");
            foreach (var line in asset.text.Split('\n'))
            {
                var split = line.IndexOf('=');
                if (split > 0) into[line[..split]] = line[(split + 1)..].TrimEnd('\r');
            }
        }
    }
}
