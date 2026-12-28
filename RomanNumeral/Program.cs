using System;

class Program
{
    class RomanNumeral
    {
        public int Value { get; }
        public string Symbol { get; }

        private RomanNumeral(int value, string symbol)
        {
            Value = value;
            Symbol = symbol;
        }

        // Must stay sorted in descending order (required by ToRoman and RomanToNum).
        private static readonly RomanNumeral[] numerals = new RomanNumeral[]
        {
            new RomanNumeral(1000, "M"),
            new RomanNumeral(900,  "CM"),
            new RomanNumeral(500,  "D"),
            new RomanNumeral(400,  "CD"),
            new RomanNumeral(100,  "C"),
            new RomanNumeral(90,   "XC"),
            new RomanNumeral(50,   "L"),
            new RomanNumeral(40,   "XL"),
            new RomanNumeral(10,   "X"),
            new RomanNumeral(9,    "IX"),
            new RomanNumeral(5,    "V"),
            new RomanNumeral(4,    "IV"),
            new RomanNumeral(1,    "I")
        };

        public static string ToRoman(int val)
        {
            string result = "";
            foreach (RomanNumeral numeral in numerals)
            {
                while (val >= numeral.Value)
                {
                    result += numeral.Symbol;
                    val -= numeral.Value;
                }
            }
            return result;
        }

        public static int RomanToNum(string rval)
        {
            int result = 0;
            int position = 0;
            foreach (RomanNumeral numeral in numerals)
            {
                while (position + numeral.Symbol.Length <= rval.Length &&
                       rval.Substring(position, numeral.Symbol.Length) == numeral.Symbol)
                {
                    result += numeral.Value;
                    position += numeral.Symbol.Length;
                }
            }
            return result;
        }
    }

static void Main()
{
    var lp=Console.ReadLine().Split(' ');
    int num=int.Parse(lp[0]);
    string romNum=lp[1].Trim();
    Console.WriteLine(RomanNumeral.ToRoman(num)+" "+RomanNumeral.RomanToNum(romNum));
}

}
