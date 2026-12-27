using System;

namespace Part2
{
    public class Person
    {
        protected string firstName;
        protected string lastName;
        protected DateTime birthDate;

        public Person(string firstName, string lastName, DateTime birthDate)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.birthDate = birthDate;
        }

        public Person() : this("Иван", "Иванов", new DateTime(2000, 1, 1)) { }

        public string FirstName { get { return firstName; } set { firstName = value; } }
        public string LastName { get { return lastName; } set { lastName = value; } }
        public DateTime BirthDate { get { return birthDate; } set { birthDate = value; } }
        public int BirthYear
        {
            get { return birthDate.Year; }
            set { birthDate = new DateTime(value, birthDate.Month, Math.Min(birthDate.Day, DateTime.DaysInMonth(value, birthDate.Month))); }
        }

        public virtual object DeepCopy() { return new Person(firstName, lastName, birthDate); }

        public override bool Equals(object obj)
        {
            Person other = obj as Person;
            if (ReferenceEquals(other, null)) return false;
            return firstName == other.firstName && lastName == other.lastName && birthDate == other.birthDate;
        }

        public static bool operator ==(Person left, Person right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (ReferenceEquals(left, null) || ReferenceEquals(right, null)) return false;
            return left.Equals(right);
        }

        public static bool operator !=(Person left, Person right) { return !(left == right); }

        public override int GetHashCode()
        {
            unchecked { return ((firstName == null ? 0 : firstName.GetHashCode()) * 397 ^ (lastName == null ? 0 : lastName.GetHashCode())) * 397 ^ birthDate.GetHashCode(); }
        }

        public override string ToString() { return firstName + " " + lastName + ", дата рождения: " + birthDate.ToShortDateString(); }
    }
}
