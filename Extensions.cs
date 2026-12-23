using System.Text;

namespace Monkeymoto.SafeFunctionPointers.Generator
{
    internal static class Extensions
    {
        private const int DefaultCharsPerIndentLevel = 4;
        private const char DefaultIndentChar = ' ';

        public static StringBuilder AppendIfNotEmpty(this StringBuilder sb, char c)
        {
            if (sb.Length != 0)
            {
                _ = sb.Append(c);
            }
            return sb;
        }

        public static StringBuilder AppendIfNotEmpty(this StringBuilder sb, string str)
        {
            if (sb.Length != 0)
            {
                _ = sb.Append(str);
            }
            return sb;
        }

        public static StringBuilder AppendIndent
        (
            this StringBuilder sb,
            int indentLevel,
            int charsPerIndentLevel = DefaultCharsPerIndentLevel,
            char indentChar = DefaultIndentChar
        )
        {
            return sb.Append(indentChar, indentLevel * charsPerIndentLevel);
        }

        public static StringBuilder AppendIndented
        (
            this StringBuilder sb,
            string value,
            int indentLevel,
            int charsPerIndentLevel = DefaultCharsPerIndentLevel,
            char indentChar = DefaultIndentChar
        )
        {
            return sb.AppendIndent(indentLevel, charsPerIndentLevel, indentChar).Append(value);
        }

        public static StringBuilder AppendLineIndented
        (
            this StringBuilder sb,
            string value,
            int indentLevel,
            int charsPerIndentLevel = DefaultCharsPerIndentLevel,
            char indentChar = DefaultIndentChar
        )
        {
            return sb.AppendIndent(indentLevel, charsPerIndentLevel, indentChar).AppendLine(value);
        }
    }
}
