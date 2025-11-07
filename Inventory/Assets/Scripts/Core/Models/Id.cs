using System;

namespace Inventory.Core.Models
{
    public class Id : IEquatable<Id>
    {
        public string Value { get; }

        public Id(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("ID cannot be null or whitespace.", nameof(value));
            Value = value;
        }

        public bool Equals(Id other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return Value == other.Value;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((Id)obj);
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
