using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ZHLocalizer
{
    // Character sheets can contain a heading missing from the localization table.
    public static class CharacterSheet
    {
        static readonly Dictionary<string, string> Classes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Warrior"] = "戰士", ["Paladin"] = "聖騎士", ["Monk"] = "武僧",
            ["Hunter"] = "獵人", ["Rogue"] = "盜賊", ["Bard"] = "吟遊詩人",
            ["Conjurer"] = "咒術師", ["Magician"] = "幻術師", ["Sorcerer"] = "術士",
            ["Wizard"] = "巫師", ["Archmage"] = "大法師", ["Chronomancer"] = "時空術士",
            ["Geomancer"] = "大地術士"
        };
        static readonly Regex Heading = new Regex(
            @"(?<![\p{L}\p{N}_])([a-z]+)[ \t]+Abilities[ \t]*[:：]",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static string Translate(string text) =>
            text.IndexOf("Abilities", StringComparison.OrdinalIgnoreCase) < 0 ? text :
            Heading.Replace(text, m => Classes.TryGetValue(m.Groups[1].Value, out var name)
                ? name + "能力：" : m.Value);
    }

    public sealed class CombatTranslator
    {
        const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
        // Command previews already have Chinese verbs, but targets are formatted separately.
        static readonly Regex Target = new Regex(
            @"(攻擊|對)[ \t]+(some|an?|the)[ \t]+((?:<[^>\r\n]+>)*)([\u3400-\u9fff]+)(?=[，。！？、< \t]|$)", Options);
        static readonly Regex Person = new Regex(
            @"(?:戰士|士兵|衛兵|守衛|騎士|武僧|法師|術士|巫師|咒術師|幻術師|刺客|盜賊|獵人|忍者|武士|祭司|劍士|強盜|弓箭手|吟遊詩人)$");

        static string FormatTarget(Match match)
        {
            var noun = match.Groups[4].Value;
            var article = match.Groups[2].Value.ToLowerInvariant();
            string quantity = "";
            if (article == "some")
            {
                quantity = "一群";
                if (noun.Length > 1 && (noun.EndsWith("們") || noun.EndsWith("群")))
                    noun = noun.Substring(0, noun.Length - 1);
            }
            else if (article != "the")
                quantity = Person.IsMatch(noun) ? "一名" : "一隻";
            return match.Groups[1].Value + quantity + match.Groups[3].Value + noun;
        }

        static readonly Regex Lines = new Regex(@"[^\r\n]+");
        // TMP also receives menus, dialogue and names. Skip unrelated lines.
        static readonly Regex Cue = new Regex(
            @"\b(casts|repels?|resists?|advances?|out of range|attacks|hits|misses|dodges?|points? of damage|still face|immune to|no effect|is slain|is poisoned|is killed|suffers|breathes|shoots|strikes|bites|stabs|swings|slashes|parries)\b", Options);
        static readonly Regex Remaining = new Regex(
            @"\b(casts?|repels?|resists?|advances?|out of range|immune to|no effect|the party|dodges?|misses|hits|attacks|points? of damage|swings|slashes|parries|is slain|is poisoned|is killed|suffers|breathes|shoots|strikes|bites|stabs)\b", Options);
        readonly List<(Regex pattern, string replacement)> rules = new List<(Regex, string)>();
        readonly List<(Regex pattern, string replacement)> verbs = new List<(Regex, string)>();
        readonly HashSet<string> reported = new HashSet<string>();
        readonly Action<string> log;
        public int Count => rules.Count + verbs.Count;

        public CombatTranslator(IEnumerable<string> dictionary, Action<string> log)
        {
            this.log = log;
            var section = rules;
            foreach (var line in dictionary)
            {
                if (line == "# [verbs]") section = verbs;
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
                var parts = line.Split(new[] { "::ZH::" }, StringSplitOptions.None);
                if (parts.Length != 2) continue;
                try
                {
                    var pattern = new Regex(parts[0], Options, TimeSpan.FromMilliseconds(50));
                    section.Add((pattern, parts[1].Replace(@"\n", "\n")));
                }
                catch (ArgumentException ex) { log("Invalid combat rule: " + ex.Message); }
            }
        }

        public string Translate(string text) => Lines.Replace(text, match =>
        {
            var source = match.Value;
            if (!source.Contains(" ")) return source;
            if (source.Contains("攻擊") || source.Contains("對"))
                source = Target.Replace(source, FormatTarget);
            if (!Cue.IsMatch(source)) return source;
            var result = source;
            try
            {
                foreach (var rule in rules)
                {
                    // Only translate the attack verb, never a player named "Claws".
                    if (rule.replacement.Contains("{verb}"))
                        result = rule.pattern.Replace(result, hit =>
                        {
                            var action = hit.Groups[2].Value;
                            foreach (var verb in verbs) action = verb.pattern.Replace(action, verb.replacement);
                            return hit.Result(rule.replacement.Replace("{verb}", action.Replace("$", "$$")));
                        });
                    else result = rule.pattern.Replace(result, rule.replacement);
                }
            }
            catch (RegexMatchTimeoutException) { Report("Timeout", source); return source; }
            if (Remaining.IsMatch(result)) Report("Untranslated", source);
            return result;
        });

        void Report(string reason, string source)
        {
            if (source.Length > 512) return;
            lock (reported)
                if (reported.Count < 300 && reported.Add(source)) log("[Combat] " + reason + " " + source);
        }
    }
}
