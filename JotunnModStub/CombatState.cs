using System.Collections.Generic;

namespace JotunnModStub
{
    public enum Prediction
    {
        Cyan,
        CyanYellow,

        Yellow,
        YellowMagenta,

        Magenta
    }

    public static class CombatState
    {
        public static readonly Dictionary<Character, Prediction>
            Predictions =
                new Dictionary<Character, Prediction>();
    }
}