using System;

namespace Petrecord.Definition
{
    /// <summary>Unity非依存の2次元座標</summary>
    public readonly struct PetriaVector2 : IEquatable<PetriaVector2>
    {
        public readonly float X;
        public readonly float Y;

        public PetriaVector2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public bool Equals(PetriaVector2 other) => X.Equals(other.X) && Y.Equals(other.Y);

        public override bool Equals(object obj) => obj is PetriaVector2 other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Y);

        public static bool operator ==(PetriaVector2 left, PetriaVector2 right) => left.Equals(right);

        public static bool operator !=(PetriaVector2 left, PetriaVector2 right) => !left.Equals(right);
    }
}
