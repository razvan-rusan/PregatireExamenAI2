using System;
using System.Collections.Generic;
using System.Text;

namespace PregatireExamenAI2
{
    public static class Util
    {
        public static float Dist(PointF a, PointF b) => MathF.Sqrt(MathF.Pow(a.X - b.X, 2f) + MathF.Pow(a.Y - b.Y, 2f));
        public static int Gcd(int a, int b)
        {
            if (a == 0 || b == 0) return 0;
            if (a == 1 || b == 1) return 1;
            if (a > b) (a, b) = (b, a);
            while (b != 0) (a, b) = (b, a % b);
            return a;
        }

        static public float Remap(float value, float inpLo, float inpHi, float outLo, float outHi)
        {
            return (value - inpLo) / (inpHi - inpLo) * (outHi - outLo) + outLo;
        }
    }
}
