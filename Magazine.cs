using System;
using System.Text;

namespace Part1
{
    public enum Frequency { Weekly, Monthly, Yearly }

    public class Magazine
    {
        private string name;
        private Frequency frequency;
        private DateTime releaseDate;
        private int circulation;
        private Article[] articles;

        public Magazine(string name, Frequency frequency, DateTime releaseDate, int circulation)
        {
            this.name = name;
            this.frequency = frequency;
            this.releaseDate = releaseDate;
            this.circulation = circulation;
            articles = new Article[0];
        }

        public Magazine() : this("Наука и жизнь", Part1.Frequency.Monthly, DateTime.Today, 1000) { }

        public string Name { get { return name; } set { name = value; } }
        public Frequency Frequency { get { return frequency; } set { frequency = value; } }
        public DateTime ReleaseDate { get { return releaseDate; } set { releaseDate = value; } }
        public int Circulation { get { return circulation; } set { circulation = value; } }
        public Article[] Articles { get { return articles; } set { articles = value ?? new Article[0]; } }

        public double AverageRating
        {
            get
            {
                if (articles.Length == 0) return 0;
                double sum = 0;
                foreach (Article article in articles) sum += article.Rating;
                return sum / articles.Length;
            }
        }

        public bool this[Frequency value] { get { return frequency == value; } }

        public void AddArticles(params Article[] newArticles)
        {
            if (newArticles == null || newArticles.Length == 0) return;
            Article[] result = new Article[articles.Length + newArticles.Length];
            articles.CopyTo(result, 0);
            newArticles.CopyTo(result, articles.Length);
            articles = result;
        }

        public virtual string ToShortString()
        {
            return "Журнал: " + Name + "; периодичность: " + Frequency + "; дата выхода: " + ReleaseDate.ToShortDateString() +
                   "; тираж: " + Circulation + "; средний рейтинг: " + AverageRating.ToString("F2");
        }

        public override string ToString()
        {
            StringBuilder result = new StringBuilder(ToShortString());
            result.AppendLine("\nСтатьи:");
            foreach (Article article in articles) result.AppendLine(article.ToString());
            return result.ToString();
        }
    }
}
