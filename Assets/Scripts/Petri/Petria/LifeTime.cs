using System;

namespace Petrecord.Petria.Definition
{
    /// <summary>生存時間を定義するValueObject</summary>
    public readonly struct LifeTime : IEquatable<LifeTime>, IComparable<LifeTime>
    {
        public readonly float Value;

        public LifeTime(float value)
        {
            if (value < 0f || float.IsNaN(value) || float.IsInfinity(value))
                throw new ArgumentOutOfRangeException(nameof(value), value, "生存時間は有限かつ0以上である必要があります。");

            Value = value;
        }

        public bool Equals(LifeTime other) => Value.Equals(other.Value);

        public override bool Equals(object obj) => obj is LifeTime other && Equals(other);

        public override int GetHashCode() => Value.GetHashCode();

        public int CompareTo(LifeTime other) => Value.CompareTo(other.Value);

        public static LifeTime operator +(LifeTime left, LifeTime right) => new LifeTime(left.Value + right.Value);

        public static LifeTime operator -(LifeTime left, LifeTime right) => new LifeTime(left.Value - right.Value);

        public static LifeTime operator *(LifeTime left, LifeTime right) => new LifeTime(left.Value * right.Value);

        public static LifeTime operator /(LifeTime left, LifeTime right)
        {
            if (right.Value == 0f)
                throw new DivideByZeroException();

            return new LifeTime(left.Value / right.Value);
        }

        public static LifeTime operator %(LifeTime left, LifeTime right)
        {
            if (right.Value == 0f)
                throw new DivideByZeroException();

            return new LifeTime(left.Value % right.Value);
        }

        public static bool operator ==(LifeTime left, LifeTime right) => left.Equals(right);

        public static bool operator !=(LifeTime left, LifeTime right) => !left.Equals(right);

        public static bool operator <(LifeTime left, LifeTime right) => left.Value < right.Value;

        public static bool operator >(LifeTime left, LifeTime right) => left.Value > right.Value;

        public static bool operator <=(LifeTime left, LifeTime right) => left.Value <= right.Value;

        public static bool operator >=(LifeTime left, LifeTime right) => left.Value >= right.Value;
    }
}
