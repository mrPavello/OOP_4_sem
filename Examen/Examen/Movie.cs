namespace Examen
{
    public class Movie
    {
        public string Title;
        public string Director;
        public int Year;

        public Movie(string title, string director, int year)
        {
            Title = title;
            Director = director;
            Year = year;
        }

        public string GetInfo()
        {
            return $"Title: {Title}  Director: {Director}  Year: {Year}";
        }
    }
}
