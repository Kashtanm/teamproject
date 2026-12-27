using System;

namespace Part2
{
    public class Article : IRateAndCopy
    {
        public Person Author { get; set; }
        public string Title { get; set; }
        public double Rating { get; set; }

        public Article(Person author, string title, double rating)
        {
            Author = author;
            Title = title;
            Rating = rating;
        }

        public Article() : this(new Person(), "Статья без названия", 0.0) { }

        public virtual object DeepCopy()
        {
            return new Article((Person)Author.DeepCopy(), Title, Rating);
        }

        public override string ToString() { return "Статья: " + Title + "; автор: " + Author + "; рейтинг: " + Rating; }
    }
}
