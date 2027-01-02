using System;

namespace Petrecord.Definition
{
    /// <summary>ゲーム内リソース「Petrin」の残高または数量</summary>
    public readonly struct Petrin : IEquatable<Petrin>
    {
        public readonly uint Value;

        public Petrin(uint value)
        {
            Value = value;
        }

        public bool Equals(Petrin other) => Value == other.Value;

        public override bool Equals(object obj) => obj is Petrin other && Equals(other);

        public override int GetHashCode() => Value.GetHashCode();

        public static Petrin operator +(Petrin left, Petrin right) => new Petrin(checked(left.Value + right.Value));

        public static Petrin operator -(Petrin left, Petrin right) => new Petrin(checked(left.Value - right.Value));

        public static Petrin operator *(Petrin left, Petrin right) => new Petrin(checked(left.Value * right.Value));

        public static Petrin operator /(Petrin left, Petrin right) => new Petrin(left.Value / right.Value);

        public static Petrin operator %(Petrin left, Petrin right) => new Petrin(left.Value % right.Value);

        public static bool operator ==(Petrin left, Petrin right) => left.Equals(right);

        public static bool operator !=(Petrin left, Petrin right) => !left.Equals(right);

        public static bool operator <(Petrin left, Petrin right) => left.Value < right.Value;

        public static bool operator >(Petrin left, Petrin right) => left.Value > right.Value;

        public static bool operator <=(Petrin left, Petrin right) => left.Value <= right.Value;

        public static bool operator >=(Petrin left, Petrin right) => left.Value >= right.Value;
    }
}
