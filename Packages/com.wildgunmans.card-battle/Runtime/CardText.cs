using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace WildGunmans.CardBattle
{
    public static class CardText
    {
        private static readonly Regex Token = new Regex(@"\{([a-zA-Z_][a-zA-Z0-9_]*)\}",
            RegexOptions.Compiled);

        // Cache fields per concrete card type. Unknown names remain visible in the template.
        private static class Fields<T>
        {
            internal static readonly Dictionary<string, FieldInfo> Map = Build();

            private static Dictionary<string, FieldInfo> Build()
            {
                var fields = new Dictionary<string, FieldInfo>(StringComparer.Ordinal);
                foreach (var field in typeof(T).GetFields(BindingFlags.Instance | BindingFlags.Public))
                    fields[field.Name] = field;
                return fields;
            }
        }

        public static string Resolve<T>(string template, T card, string target, int delta,
            Func<T, int, string> formatDamage) where T : class
        {
            if (string.IsNullOrEmpty(template)) return string.Empty;
            if (card == null) return template;
            return Token.Replace(template.Replace("\\n", "\n").Replace("\\t", "\t"), match =>
            {
                string name = match.Groups[1].Value;
                if (!Fields<T>.Map.TryGetValue(name, out var field)) return match.Value;
                object value = field.GetValue(card);
                if (name == target)
                {
                    if (value is int n)
                    {
                        if (name == "damage" && formatDamage != null)
                            return formatDamage(card, n + delta);
                        value = n + delta;
                    }
                    else if (value is float f) value = f + delta;
                    else if (value is double d) value = d + delta;
                }
                return Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
            });
        }

        // A shorter cast is beneficial, whereas other values improve when larger.
        public static string Color(BattleStats baseline, string field, int value)
        {
            int original;
            switch (field)
            {
                case "actionClock": original = baseline.Clock; break;
                case "defense": original = baseline.Defense; break;
                case "damage": original = baseline.Damage; break;
                case "rumblePoint": original = baseline.Rumble; break;
                default: return value.ToString();
            }

            bool improved = field == "actionClock" ? value < original : value > original;
            string color = value == original ? "#FFFFFF" : improved ? "#FFE880" : "#FF5A5A";
            return $"<color={color}>{value}</color>";
        }
    }
}
