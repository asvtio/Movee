using System;

namespace MovieOption
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Overview { get; set; }
        public string PosterPath { get; set; }
        public DateTime ReleaseDate { get; set; }
        public double VoteAverage { get; set; }
        public int Runtime { get; set; } 

        public string Duration => Runtime > 0 ? $"{Runtime} мин" : "Не указано";

        public string ReleaseYear => ReleaseDate.Year.ToString();
        public string PosterUrl => !string.IsNullOrEmpty(PosterPath) ? PosterPath : "/placeholder.jpg";
        public string Rating => VoteAverage.ToString("0.0");
    }

    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}