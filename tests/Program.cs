using System;
using System.Collections.Generic;
using System.IO;
using ZHLocalizer;

var logs = new List<string>();
var translator = new CombatTranslator(File.ReadLines("ZHLocalizer/combat_translations.txt"), logs.Add);
void Check(string source, string expected)
{
    var actual = translator.Translate(source);
    if (actual != expected || translator.Translate(actual) != expected)
        throw new Exception(source + " -> " + actual);
}

Check("Conjurer repels it!\r\n\r\nHunter slashes at Bard, and hits for 8 points of damage.\nA 術士 casts 幽靈之觸 at Bard, but it has no effect!\nA 術士 casts 詛咒 on the party... the party resists!",
      "Conjurer 抵擋了法術！\r\n\r\nHunter 對 Bard 劈砍，造成 8 點傷害。\n術士 對 Bard 施放了 幽靈之觸，但毫無效果！\n術士 對隊伍施放了 詛咒，但隊伍抵抗了法術！");
Check("Claws bites at Claws, but misses!", "Claws 對 Claws 咬噬，但是未命中！");
Check("A Mage casts a spell on the party...", "Mage 對隊伍施放了法術……");
Check("Mage casts Heal on himself.", "Mage 對自己施放了 Heal。");
Check("Mage casts Fire at a Wolf and burns it for 1 point of damage.", "Mage 對 Wolf 施放了 Fire，造成 1 點傷害。");
Check("Mage casts Fire at Bard, but Bard is immune!", "Mage 對 Bard 施放了 Fire，但 Bard 免疫！");
Check("Mage casts Fire at Bard, but Bard dodges!", "Mage 對 Bard 施放了 Fire，但 Bard 閃開了！");
Check("A Wolf attacks Bard, but he dodges!", "Wolf 攻擊 Bard，但被閃開了！");
Check("Mage casts Curse on the party.", "Mage 對隊伍施放了 Curse。");
Check("Claws and Bard", "Claws and Bard");
Check("The 石巨人們 advance!", "石巨人們逼近了！");
Check("The 石巨人 advances!", "石巨人逼近了！");
Check("Conjurer casts 弧火 at a 咒術師, but is out of range!", "Conjurer 對 咒術師 施放了 弧火，但目標超出射程！");
Check("Hunter swings at a 變形怪, and critically hits for 6 points of damage, killing it!", "Hunter 對 變形怪 揮砍，造成 6 點暴擊傷害，並將其擊殺！");
Check("Monk punches at an 食人魔, and critically hits 4 times for 81 points of damage.", "Monk 對 食人魔 揮拳，命中 4 次，共造成 81 點暴擊傷害。");
var chest = File.ReadAllText("ZHLocalizer/btr_localization_zh.txt").Replace("\r", "").Split("KEY: CHEST_ROGUE_AUTO_DISARM")[1].Split("  EN: ")[1].Split('\n')[0];
foreach (var pronoun in new[] { "his", "her", "their" })
    if (string.Format(chest, "Rogue", pronoun) != "Rogue 的解除陷阱成功率為 100%，已識破並解除寶箱上的陷阱。") throw new Exception("Chest template");
Check("Hunter swings at a 殭屍, and critically hits for 31 points of damage, killing it!", "Hunter 對 殭屍 揮砍，造成 31 點暴擊傷害，並將其擊殺！");
Check("A 魔像 slams Bard, and hits for 25 points of damage.", "魔像 對 Bard 猛砸，造成 25 點傷害。");
Check("Bard swings at a 殭屍, and hits for 7 points of damage, poisoning it!", "Bard 對 殭屍 揮砍，造成 7 點傷害，並使其中毒！");
Check("Hunter swings at a 狗頭人, and critically hits for 15 points of damage, killing it!", "Hunter 對 狗頭人 揮砍，造成 15 點暴擊傷害，並將其擊殺！");
Check("Paladin 攻擊 some 大地精們。\r\nMonk 攻擊 some 大地精們。\nRogue 進行防禦。",
      "Paladin 攻擊一群大地精。\r\nMonk 攻擊一群大地精。\nRogue 進行防禦。");
Check("Hunter 攻擊 a 狗頭人。", "Hunter 攻擊一隻狗頭人。");
Check("Bard 攻擊 an 食人魔。", "Bard 攻擊一隻食人魔。");
Check("Some 攻擊 a 咒術師。", "Some 攻擊一名咒術師。");
Check("Magician 對 some 黑龍群 施放了：", "Magician 對一群黑龍 施放了：");
Check("Hunter 攻擊 some <color=red>大地精們</color>。", "Hunter 攻擊一群<color=red>大地精</color>。");
Check("A 攻擊 Some。", "A 攻擊 Some。");
if (logs.Count != 0) throw new Exception(string.Join("\n", logs));
Check("Mage casts Mystery!", "Mage casts Mystery!");
if (logs.Count != 1 || !logs[0].Contains("Mage casts Mystery!")) throw new Exception("Logging failed");
Console.WriteLine($"Combat tests passed ({translator.Count} rules)");

var sheet = "女性 半獸人 獵人\r\n\r\nHunter Abilities:\r\n暴擊: 67\nHunter 對 Bard 揮砍";
if (CharacterSheet.Translate(sheet) != sheet.Replace("Hunter Abilities:", "獵人能力："))
    throw new Exception("Hunter heading or player name");
var table = File.ReadAllText("ZHLocalizer/btr_localization_zh.txt").Replace("\r", "");
foreach (var job in "Warrior Paladin Monk Hunter Rogue Bard Conjurer Magician Sorcerer Wizard Archmage Chronomancer Geomancer".Split(' '))
{
    var name = table.Split("KEY: " + job + "\n")[1].Split("  EN: ")[1].Split('\n')[0];
    if (CharacterSheet.Translate($"<b>{job} Abilities:</b>") != $"<b>{name}能力：</b>")
        throw new Exception(job);
}
Console.WriteLine("Character sheet tests passed (13 classes)");

var journal = new JournalTranslator(args.Length > 0 ? File.ReadAllText(args[0]) : table);
void JournalCheck(string input, string expected)
{
    if (journal.Translate(input) != expected || journal.Translate(expected) != expected)
        throw new Exception("Journal: " + journal.Translate(input));
}
JournalCheck("北 26 東 12\r\n<b>A note here reads:</b>\n", "北 26 東 12\r\n<b>這裡有一張便條，上面寫著：</b>\n");
JournalCheck("We encountered 1 Stone Giant", "我們遭遇了 1 石巨人");
JournalCheck("We encountered 3 Berserkers, and 3 Berserkers", "我們遭遇了 3 狂戰士群、3 狂戰士群");
JournalCheck("北 26 東 12\nA note here reads:\nYou'll have to find the Review Board (where levels are awarded and magic is taught) on your own.", "北 26 東 12\n這裡有一張便條，上面寫著：\n你得自己找到仲裁委員會。那裡能讓你提升等級、學習法術。");
JournalCheck("Hunter wrote a note", "Hunter wrote a note");
for (int i = 0; i < 39; ++i)
{
    var hint = table.Split($"KEY: ROOMHINT_{i}\n")[1].Split('\n');
    JournalCheck("A note here reads:\n" + hint[2].Substring(6).Replace(@"\n", "\n"),
        "這裡有一張便條，上面寫著：\n" + hint[1].Substring(6).Replace(@"\n", "\n").Trim());
}
Console.WriteLine("39 room hints passed");
if (args.Length > 1)
{
    var samples = System.Text.Json.JsonSerializer.Deserialize<string[]>(File.ReadAllText(args[1]));
    int missed = 0;
    foreach (var sample in samples)
    {
        var translated = journal.Translate(sample);
        if (translated == sample || translated.Contains("：\n") && System.Text.RegularExpressions.Regex.IsMatch(translated, @"[a-z]{5} "))
        {
            Console.WriteLine("Miss: " + translated);
            missed++;
        }
    }
    Console.WriteLine($"{samples.Length} samples, {missed} to review");
    if (missed != 0) throw new Exception("Untranslated journal records");
}
