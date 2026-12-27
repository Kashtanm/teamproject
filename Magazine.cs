using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Part2
{
    public enum Frequency { Weekly, Monthly, Yearly }

    public class Magazine : Edition, IRateAndCopy, IEnumerable
    {
        private Frequency frequency;
        private ArrayList editors;
        private ArrayList articles;

        public Magazine(string name, Frequency frequency, DateTime date, int circulation)
            : base(name, date, circulation)
        {
            this.frequency = frequency;
            editors = new ArrayList();
            articles = new ArrayList();
        }

        public Magazine() : this("Наука и жизнь", Frequency.Monthly, DateTime.Today, 1000) { }

        public Frequency Frequency { get { return frequency; } set { frequency = value; } }
        public ArrayList Articles { get { return articles; } set { articles = value ?? new ArrayList(); } }
        public ArrayList Editors { get { return editors; } set { editors = value ?? new ArrayList(); } }

        public double Rating
        {
            get
            {
                if (articles.Count == 0) return 0;
                double sum = 0;
                foreach (Article article in articles) sum += article.Rating;
                return sum / articles.Count;
            }
        }

        public Edition EditionData
        {
            get { return new Edition(name, date, circulation); }
            set
            {
                if (value == null) throw new ArgumentNullException("value");
                name = value.Name;
                date = value.Date;
                Circulation = value.Circulation;
            }
        }

        public void AddArticles(params Article[] newArticles)
        {
            if (newArticles == null) return;
            foreach (Article article in newArticles) if (article != null) articles.Add(article);
        }

        public void AddEditors(params Person[] newEditors)
        {
            if (newEditors == null) return;
            foreach (Person editor in newEditors) if (editor != null) editors.Add(editor);
        }

        public override object DeepCopy()
        {
            Magazine copy = new Magazine(name, frequency, date, circulation);
            foreach (Person editor in editors) copy.editors.Add(editor.DeepCopy());
            foreach (Article article in articles) copy.articles.Add(article.DeepCopy());
            return copy;
        }

        public override string ToString()
        {
            StringBuilder result = new StringBuilder(base.ToString());
            result.Append("; периодичность: ").Append(frequency).AppendLine();
            result.AppendLine("Редакторы:");
            foreach (Person editor in editors) result.AppendLine("  " + editor);
            result.AppendLine("Статьи:");
            foreach (Article article in articles) result.AppendLine("  " + article);
            return result.ToString();
        }

        public virtual string ToShortString()
        {
            return base.ToString() + "; периодичность: " + frequency + "; средний рейтинг статей: " + Rating.ToString("F2");
        }

        // Статьи с рейтингом выше заданного значения.
        public IEnumerable<Article> GetArticlesByRating(double minRating)
        {
            foreach (Article article in articles)
                if (article.Rating > minRating) yield return article;
        }

        // Статьи, в названии которых содержится заданная строка.
        public IEnumerable<Article> GetArticlesByTitle(string text)
        {
            foreach (Article article in articles)
                if (article.Title != null && article.Title.IndexOf(text ?? "", StringComparison.OrdinalIgnoreCase) >= 0)
                    yield return article;
        }

        // Статьи, авторы которых входят в список редакторов.
        public IEnumerable<Article> GetArticlesByEditors()
        {
            foreach (Article article in articles)
                if (IsEditor(article.Author)) yield return article;
        }

        // Редакторы, у которых нет статей в журнале.
        public IEnumerable<Person> GetEditorsWithoutArticles()
        {
            foreach (Person editor in editors)
            {
                bool hasArticle = false;
                foreach (Article article in articles)
                    if (article.Author == editor) { hasArticle = true; break; }
                if (!hasArticle) yield return editor;
            }
        }

        private bool IsEditor(Person author)
        {
            foreach (Person editor in editors) if (editor == author) return true;
            return false;
        }

        // IEnumerable: статьи, авторы которых НЕ являются редакторами.
        public IEnumerator GetEnumerator() { return new MagazineEnumerator(this); }

        public class MagazineEnumerator : IEnumerator
        {
            private readonly Magazine magazine;
            private int position = -1;
            private Article current;

            public MagazineEnumerator(Magazine magazine) { this.magazine = magazine; }
            public object Current
            {
                get
                {
                    if (position < 0 || current == null) throw new InvalidOperationException();
                    return current;
                }
            }

            public bool MoveNext()
            {
                while (++position < magazine.articles.Count)
                {
                    Article candidate = (Article)magazine.articles[position];
                    if (!magazine.IsEditor(candidate.Author)) { current = candidate; return true; }
                }
                current = null;
                return false;
            }

            public void Reset() { position = -1; current = null; }
        }
    }
}
