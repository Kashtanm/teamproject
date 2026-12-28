using System;

namespace Part1
{
    public class Person
    {
        private string firstName;
        private string lastName;
        private DateTime birthDate;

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

        public virtual string ToShortString() { return FirstName + " " + LastName; }
        public override string ToString() { return ToShortString() + ", дата рождения: " + BirthDate.ToShortDateString(); }
    }
}
