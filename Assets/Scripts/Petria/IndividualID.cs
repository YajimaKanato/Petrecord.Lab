using System;

namespace Petrecord.Definition
{
    /// <summary>個体の識別番号に使用するValueObject</summary>
    public readonly struct IndividualID : IEquatable<IndividualID>
    {
        public readonly uint ID;

        public IndividualID(uint id)
        {
            ID = id;
        }

        public bool Equals(IndividualID other) => other.ID == ID;
        public override bool Equals(object obj) => obj is IndividualID other && Equals(other);
        public override int GetHashCode() => ID.GetHashCode();

        public static bool operator ==(IndividualID left, IndividualID right) => left.Equals(right);

        public static bool operator !=(IndividualID left, IndividualID right) => !left.Equals(right);
    }
}
