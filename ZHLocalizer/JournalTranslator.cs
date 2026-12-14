using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ZHLocalizer
{
    // Existing saves hold rendered English journal entries rather than localization keys.
    public sealed class JournalTranslator
    {
        readonly Dictionary<string, string> entries = new Dictionary<string, string>();
        readonly Dictionary<string, string> monsters = new Dictionary<string, string>();
        static readonly Regex Spaces = new Regex(@"\s+");
        static readonly Regex Encounter = new Regex(@"^(\d+) (.+?)( \(\d+'\))?$");
        static readonly Regex English = new Regex("[A-Za-z]{2,} ");
        static string Normalize(string s) => Spaces.Replace(s.Trim(), " ");

        public JournalTranslator(string table)
        {
            // In the bundled ZH table EN contains Chinese, FR retains the English source.
            var row = new Regex(@"(?m)^KEY: ([^\r\n]+)\r?\n(?:\r?\n)*  EN: ([^\r\n]+)\r?\n  FR: ([^\r\n]+)");
            foreach (Match m in row.Matches(table))
            {
                var key = m.Groups[1].Value;
                var zh = m.Groups[2].Value.Replace(@"\n", "\n").Trim();
                var en = Normalize(m.Groups[3].Value.Replace(@"\n", "\n"));
                if (zh.Length == 0 || en.Length == 0 || zh == en || zh.Contains("{")) continue;
                if (key.EndsWith("_SINGULAR") || key.EndsWith("_PLURAL"))
                    monsters.TryAdd(en, zh);
                if (key.StartsWith("ROOMHINT_") || key == "NOTE_READS" || key == "FOUND_HANDBOOK" ||
                    (key.StartsWith("SCRIPTSTRING_") && en.Contains(" ")))
                    entries.TryAdd(en, zh);
            }
            // Earlier saves use different wording for these entries.
            entries["Usually the highest dexterity character attacks first. For particularly nasty monsters, attack with your highest dexterity character first. Your less dexterous characters may not survive long enough to get in a first strike."] =
                "通常敏捷最高的角色會最先出手。遇上特別棘手的怪物，讓敏捷最高的角色先攻，因為動作較慢的同伴可能還沒出手就已倒下。";
            entries["You'll have to find the Review Board (where levels are awarded and magic is taught) on your own."] =
                "你得自己找到仲裁委員會。那裡能讓你提升等級、學習法術。";
            entries["On defeating the warriors, we took their robes."] = "擊敗戰士後，我們拿走了他們的長袍。";
        }

        string Lookup(string source)
        {
            var key = Normalize(source).Replace("sorceror", "sorcerer").Replace("Sorceror", "Sorcerer")
                .Replace("spellpoints", "spell points");
            if (entries.TryGetValue(key, out var translated)) return translated;
            if (key.StartsWith("\"") && entries.TryGetValue(key + "\"", out translated)) return translated;
            const string prefix = "We encountered ";
            if (!key.StartsWith(prefix, StringComparison.Ordinal)) return null;
            var groups = Regex.Split(key.Substring(prefix.Length), @", (?:and )?| and ");
            for (int i = 0; i < groups.Length; ++i)
            {
                var hit = Encounter.Match(groups[i]);
                if (!hit.Success || !monsters.TryGetValue(hit.Groups[2].Value, out var monster)) return null;
                groups[i] = $"{hit.Groups[1].Value} {monster}{hit.Groups[3].Value}";
            }
            return "我們遭遇了 " + string.Join("、", groups);
        }

        public string Translate(string text)
        {
            if (!English.IsMatch(text)) return text;
            if (text.IndexOf('\n') < 0 && text.IndexOf('<') < 0 && text == text.Trim())
                return Lookup(text) ?? text;
            // Keep coordinate lines, spacing and surrounding TMP tags intact.
            var parts = Regex.Split(text, @"(\r?\n|<[^>\r\n]+>)");
            bool changed = false;
            for (int i = 0; i < parts.Length; i += 2)
            {
                if (!English.IsMatch(parts[i])) continue;
                var candidate = parts[i];
                for (int j = i; j < parts.Length && j <= i + 14; j += 2)
                {
                    if (j > i)
                    {
                        if (parts[j - 1].StartsWith("<")) break;
                        candidate += parts[j - 1] + parts[j];
                    }
                    var zh = Lookup(candidate);
                    if (zh == null) continue;
                    parts[i] = candidate.Substring(0, candidate.Length - candidate.TrimStart().Length)
                        + zh + candidate.Substring(candidate.TrimEnd().Length);
                    Array.Clear(parts, i + 1, j - i);
                    i = j;
                    changed = true;
                    break;
                }
            }
            return changed ? string.Concat(parts) : text;
        }
    }
}
