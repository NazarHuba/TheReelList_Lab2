using TheReelList_Lab2.Models;

namespace TheReelList_Lab2.Services;

public class SearchService
{
    // Пункт 8: Регістронезалежний пошук
    public List<Movie> SearchMovies(List<Movie> movies, string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return movies;
        
        return movies.Where(m => 
            m.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
            m.Year.ToString().Contains(searchTerm)
        ).ToList();
    }

    // Пункт 9: Типове сортування - від найновіших до найстаріших
    public List<Movie> SortMoviesByLatest(List<Movie> movies)
    {
        return movies.OrderByDescending(m => m.CreatedAt).ToList();
    }

    // Пункт 19: Збереження стану фільтрації
    public List<Movie> FilterMoviesByStatus(List<Movie> movies, string? status)
    {
        if (string.IsNullOrEmpty(status))
            return movies;
        
        return movies.Where(m => m.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<Movie> FilterMoviesByRating(List<Movie> movies, int minRating)
    {
        return movies.Where(m => m.Rating >= minRating).ToList();
    }
}