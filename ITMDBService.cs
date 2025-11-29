using System.Collections.Generic;
using System.Threading.Tasks;

namespace MovieOption
{
    public interface ITMDBService
    {
        Task<List<Movie>> GetPopularMoviesAsync(int page = 1);
        Task<List<Movie>> SearchMoviesAsync(string query);
        Task<Movie> GetMovieDetailsAsync(int movieId);
        Task<List<Genre>> GetGenresAsync();
    }
}