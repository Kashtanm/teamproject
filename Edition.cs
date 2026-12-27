using System;

namespace Part2
{
    public class Edition
    {
        protected string name;
        protected DateTime date;
        protected int circulation;

        public Edition(string name, DateTime date, int circulation)
        {
            this.name = name;
            this.date = date;
            Circulation = circulation;
        }

        public Edition() : this("Издание", DateTime.Today, 1000) { }

        public string Name { get { return name; } set { name = value; } }
        public DateTime Date { get { return date; } set { date = value; } }
        public int Circulation
        {
            get { return circulation; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException("Circulation", "Тираж должен быть неотрицательным числом (0 или больше).");
                circulation = value;
            }
        }

        public virtual object DeepCopy() { return new Edition(name, date, circulation); }

        public override bool Equals(object obj)
        {
            Edition other = obj as Edition;
            if (ReferenceEquals(other, null)) return false;
            return name == other.name && date == other.date && circulation == other.circulation;
        }

        public static bool operator ==(Edition left, Edition right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (ReferenceEquals(left, null) || ReferenceEquals(right, null)) return false;
            return left.Equals(right);
        }

        public static bool operator !=(Edition left, Edition right) { return !(left == right); }

        public override int GetHashCode()
        {
            unchecked { return ((name == null ? 0 : name.GetHashCode()) * 397 ^ date.GetHashCode()) * 397 ^ circulation; }
        }

        public override string ToString() { return "Название: " + Name + "; дата выхода: " + Date.ToShortDateString() + "; тираж: " + Circulation; }
    }
}
