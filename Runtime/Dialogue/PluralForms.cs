namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// How many forms a word has for a whole number in a language, and which one a number takes, by Unicode's plural rules:
    /// the forms in its order — zero, one, two, few, many and the rest — each language having some of them. Left out is
    /// the form French, Spanish, Italian, Portuguese and Catalan give an exact million, which takes the rest's.
    /// </summary>
    internal static class PluralForms
    {
        private const char REGION = '-';

        private const string PORTUGAL = "pt-PT";

        private enum Rule
        {
            Unknown,
            Same,
            One,
            ZeroOrOne,
            EndsInOne,
            Filipino,
            Hebrew,
            Czech,
            Polish,
            Russian,
            Lithuanian,
            Latvian,
            Romanian,
            Slovenian,
            Irish,
            Arabic,
            Welsh
        }

        /// <summary>Which of the language's forms a number takes, counting from 0; a negative one takes its positive's.</summary>
        internal static int FormOf(string language, int number)
        {
            long n        = number < 0 ? -(long)number : number;
            long tens     = n % 10;
            long hundreds = n % 100;
            bool isTeen   = hundreds >= 11 && hundreds <= 19;
            bool isFew    = tens     >= 2  && tens     <= 4 && (hundreds < 12 || hundreds > 14);

            switch (RuleOf(language))
            {
                case Rule.Same:
                    return 0;

                case Rule.ZeroOrOne:
                    return n <= 1 ? 0 : 1;

                case Rule.EndsInOne:
                    return tens == 1 && hundreds != 11 ? 0 : 1;

                case Rule.Filipino:
                    return tens == 4 || tens == 6 || tens == 9 ? 1 : 0;

                case Rule.Hebrew:
                    return n == 1 ? 0 : n == 2 ? 1 : 2;

                case Rule.Czech:
                    return n == 1 ? 0 : n >= 2 && n <= 4 ? 1 : 2;

                case Rule.Polish:
                    return n == 1 ? 0 : isFew ? 1 : 2;

                case Rule.Russian:
                    return tens == 1 && hundreds != 11 ? 0 : isFew ? 1 : 2;

                case Rule.Lithuanian:
                    return isTeen || tens == 0 ? 2 : tens == 1 ? 0 : 1;

                case Rule.Latvian:
                    return isTeen || tens == 0 ? 0 : tens == 1 ? 1 : 2;

                case Rule.Romanian:
                    return n == 1 ? 0 : n == 0 || hundreds >= 1 && hundreds <= 19 ? 1 : 2;

                case Rule.Slovenian:
                    return hundreds == 1 ? 0 : hundreds == 2 ? 1 : hundreds == 3 || hundreds == 4 ? 2 : 3;

                case Rule.Irish:
                    return n == 1 ? 0 : n == 2 ? 1 : n >= 3 && n <= 6 ? 2 : n >= 7 && n <= 10 ? 3 : 4;

                case Rule.Arabic:
                    return n <= 2 ? (int)n : hundreds >= 3 && hundreds <= 10 ? 3 : hundreds >= 11 ? 4 : 5;

                case Rule.Welsh:
                    return n <= 3 ? (int)n : n == 6 ? 4 : 5;

                default:
                    return n == 1 ? 0 : 1;
            }
        }

#if UNITY_EDITOR
        /// <summary>How many forms a writer gives in this language; a language with no rule here has English's two.</summary>
        internal static int CountIn(string language)
        {
            switch (RuleOf(language))
            {
                case Rule.Same:
                    return 1;

                case Rule.Hebrew:
                case Rule.Czech:
                case Rule.Polish:
                case Rule.Russian:
                case Rule.Lithuanian:
                case Rule.Latvian:
                case Rule.Romanian:
                    return 3;

                case Rule.Slovenian:
                    return 4;

                case Rule.Irish:
                    return 5;

                case Rule.Arabic:
                case Rule.Welsh:
                    return 6;

                default:
                    return 2;
            }
        }

        /// <summary>Whether the language's own rule is here, rather than English's standing in for it.</summary>
        internal static bool Knows(string language)
        {
            return RuleOf(language) != Rule.Unknown;
        }
#endif

        private static Rule RuleOf(string language)
        {
            int    region  = language.IndexOf(REGION);
            string neutral = region < 0 ? language : language.Substring(0, region);

            switch (neutral)
            {
                case "id":
                case "ja":
                case "km":
                case "ko":
                case "lo":
                case "ms":
                case "my":
                case "th":
                case "vi":
                case "zh":
                    return Rule.Same;

                case "af":
                case "az":
                case "bg":
                case "ca":
                case "da":
                case "de":
                case "el":
                case "en":
                case "es":
                case "et":
                case "eu":
                case "fi":
                case "gl":
                case "hu":
                case "it":
                case "ka":
                case "kk":
                case "ml":
                case "mn":
                case "mr":
                case "nb":
                case "nl":
                case "nn":
                case "no":
                case "sq":
                case "sv":
                case "sw":
                case "ta":
                case "te":
                case "tr":
                case "ur":
                case "uz":
                    return Rule.One;

                case "pt":
                    return language == PORTUGAL ? Rule.One : Rule.ZeroOrOne;

                case "am":
                case "bn":
                case "fa":
                case "fr":
                case "gu":
                case "hi":
                case "hy":
                case "kn":
                case "pa":
                case "zu":
                    return Rule.ZeroOrOne;

                case "is":
                case "mk":
                    return Rule.EndsInOne;

                case "fil":
                case "tl":
                    return Rule.Filipino;

                case "he":
                    return Rule.Hebrew;

                case "cs":
                case "sk":
                    return Rule.Czech;

                case "pl":
                    return Rule.Polish;

                case "be":
                case "bs":
                case "hr":
                case "ru":
                case "sr":
                case "uk":
                    return Rule.Russian;

                case "lt":
                    return Rule.Lithuanian;

                case "lv":
                    return Rule.Latvian;

                case "ro":
                    return Rule.Romanian;

                case "sl":
                    return Rule.Slovenian;

                case "ga":
                    return Rule.Irish;

                case "ar":
                    return Rule.Arabic;

                case "cy":
                    return Rule.Welsh;

                default:
                    return Rule.Unknown;
            }
        }
    }
}
