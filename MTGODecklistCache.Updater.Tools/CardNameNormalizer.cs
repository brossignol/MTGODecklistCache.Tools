using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.IO;

namespace MTGODecklistCache.Updater.Tools
{
    public static class CardNameNormalizer
    {
        // Card names table (split/dfc/adventure/flip cards, flavor and printed names), generated from Scryfall
        // by MTGODecklistCachePipeline/update_card_names.py. Set this environment variable to use another file
        // than the copy shipped next to the assemblies.
        public static readonly string CardNamesFileVariable = "CARD_NAMES_FILE";
        static readonly string _defaultCardNamesFile = "card_names.json";
        static readonly string _alchemyPrefix = "A-";
        static Dictionary<string, string> _normalization = new Dictionary<string, string>(StringComparer.InvariantCulture);

        static CardNameNormalizer()
        {
            LoadCardNames();

            // Manual fixes take precedence over the generated table

            // ManaTraders normalization errors
            _normalization["Full Art Plains"] = "Plains";
            _normalization["Full Art Island"] = "Island";
            _normalization["Full Art Swamp"] = "Swamp";
            _normalization["Full Art Mountain"] = "Mountain";
            _normalization["Full Art Forest"] = "Forest";

            // MTGO normalization errors
            _normalization["Altar Of Dementia"] = "Altar of Dementia";
            _normalization["Rain Of Tears"] = "Rain of Tears";
            _normalization["\"Name Sticker\" Goblin"] = "_____ Goblin";
            _normalization["Jotun Grunt"] = "Jötun Grunt";
            _normalization["Sol'kanar the Tainted"] = "Sol'Kanar the Tainted";
            _normalization["Furnace Of Rath"] = "Furnace of Rath";

            // Melee.gg normalization errors
            _normalization["\"Magnifying Glass Enthusiast\""] = "Jacob Hauken, Inspector";
            _normalization["\"Voltaic Visionary\""] = "Voltaic Visionary";
            _normalization["Goblin"] = "_____ Goblin";
        }

        private static void LoadCardNames()
        {
            string file = Environment.GetEnvironmentVariable(CardNamesFileVariable);
            if (string.IsNullOrWhiteSpace(file)) file = Path.Combine(AppContext.BaseDirectory, _defaultCardNamesFile);

            // Without this table split/dfc names would be silently left unnormalized: better fail loudly
            if (!File.Exists(file)) throw new FileNotFoundException($"Card names file not found (set {CardNamesFileVariable} or run update_card_names.py)", file);

            var names = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file));
            if (names == null || names.Count == 0) throw new InvalidDataException($"Card names file {file} is empty");

            foreach (var name in names) _normalization[name.Key] = name.Value;
        }

        public static string Normalize(string card)
        {
            card = card.Trim();
            if (card.StartsWith(_alchemyPrefix)) card = card.Substring(_alchemyPrefix.Length);
            if (_normalization.ContainsKey(card)) card = _normalization[card];
            return card;
        }
    }
}
