using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace MovieOption
{
    public class TMDBService : ITMDBService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://api.themoviedb.org/3";
        private const string ApiKey = "310e0af9abcf1a72970ce71021470721";

        public TMDBService()
        {

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(BaseUrl);
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "MovieApp/1.0");
            _httpClient.Timeout = TimeSpan.FromSeconds(15);

            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
        }

        public async Task<List<Movie>> GetPopularMoviesAsync(int page = 1)
        {
            try
            {
                var testUrl = $"https://api.themoviedb.org/3/movie/popular?api_key={ApiKey}&page={page}";
                Console.WriteLine($"ТЕСТ 1: Полный URL: {testUrl}");

                var response = await _httpClient.GetAsync(testUrl);
                Console.WriteLine($"ТЕСТ 1: Статус: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"ТЕСТ 1: УСПЕХ! Длина JSON: {json.Length}");
                    return ParseMovies(json);
                }
                Console.WriteLine($"ТЕСТ 2: Относительный путь");
                response = await _httpClient.GetAsync($"/movie/popular?api_key={ApiKey}&page={page}");
                Console.WriteLine($"ТЕСТ 2: Статус: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"ТЕСТ 2: УСПЕХ! Длина JSON: {json.Length}");
                    return ParseMovies(json);
                }

                Console.WriteLine($"ТЕСТ 3: Новый HttpClient");
                using (var testClient = new HttpClient())
                {
                    testClient.Timeout = TimeSpan.FromSeconds(10);
                    response = await testClient.GetAsync(testUrl);
                    Console.WriteLine($"ТЕСТ 3: Статус: {response.StatusCode}");

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"ТЕСТ 3: УСПЕХ! Длина JSON: {json.Length}");
                        return ParseMovies(json);
                    }
                }

                Console.WriteLine("используем локальные данные");
                return GetFallbackMovies();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ИСКЛЮЧЕНИЕ: {ex.GetType().Name}: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Внутреннее исключение: {ex.InnerException.Message}");
                }
                return GetFallbackMovies();
            }
        }

        public async Task<List<Movie>> SearchMoviesAsync(string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                    return new List<Movie>();

                var url = $"{BaseUrl}/search/movie?api_key={ApiKey}&query={Uri.EscapeDataString(query)}&language=ru-RU";
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<TMDBResponse>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return ConvertToMovies(result.Results);
                }
                else
                {
                    Console.WriteLine($"Ошибка поиска: {response.StatusCode}");
                    return new List<Movie>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка поиска: {ex.Message}");
                return new List<Movie>();
            }
        }

        private List<Movie> ParseMovies(string jsonResponse)
        {
            try
            {
                Console.WriteLine($"Парсим JSON, длина: {jsonResponse.Length}");

                if (string.IsNullOrWhiteSpace(jsonResponse) || jsonResponse.Length < 50)
                {
                    Console.WriteLine("Слишком короткий JSON ответ");
                    return GetFallbackMovies();
                }

                var result = JsonSerializer.Deserialize<TMDBResponse>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (result?.Results == null || result.Results.Count == 0)
                {
                    Console.WriteLine("Пустой результат после парсинга JSON");
                    Console.WriteLine($"JSON начало: {jsonResponse.Substring(0, Math.Min(200, jsonResponse.Length))}");
                    return GetFallbackMovies();
                }

                Console.WriteLine($"Успешно {result.Results.Count} фильмов");
                return ConvertToMovies(result.Results);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка парсинга JSON: {ex.Message}");
                Console.WriteLine($"JSON начало: {jsonResponse?.Substring(0, Math.Min(200, jsonResponse.Length))}...");
                return GetFallbackMovies();
            }
        }
        public static async Task<bool> CheckInternetConnection()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(3);
                    var response = await client.GetAsync("https://www.google.com");
                    return response.IsSuccessStatusCode;
                }
            }
            catch
            {
                return false;
            }
        }

        private List<Movie> ConvertToMovies(List<MovieDto> movieDtos)
        {
            var movies = new List<Movie>();

            foreach (var movieDto in movieDtos)
            {
                var movie = new Movie
                {
                    Id = movieDto.Id,
                    Title = movieDto.Title ?? "Без названия",
                    Overview = movieDto.Overview ?? "Нет описания",
                    PosterPath = !string.IsNullOrEmpty(movieDto.PosterPath) ?
                        $"https://image.tmdb.org/t/p/w500{movieDto.PosterPath}" :
                        "https://via.placeholder.com/500x750/333333/FFFFFF?text=No+Image",
                    VoteAverage = movieDto.VoteAverage,
               
                };

                if (DateTime.TryParse(movieDto.ReleaseDate, out var date))
                {
                    movie.ReleaseDate = date;
                }
                else
                {
                    movie.ReleaseDate = DateTime.Now.AddYears(-1);
                }

                movies.Add(movie);
            }

            return movies;
        }

        private List<Movie> GetFallbackMovies()
        {
            Console.WriteLine("Используем локальные данные");

            return new List<Movie>
    {
        new Movie {
            Id = 1,
            Title = "Аватар",
            Overview = "Бывший морпех Джейк Салли прикован к инвалидному креслу. Несмотря на немощное тело, Джейк в душе по-прежнему остается воином. Он получает задание совершить путешествие в несколько световых лет к базе землян на планете Пандора.",
            ReleaseDate = new DateTime(2009, 12, 18),
            VoteAverage = 7.8,
            Runtime = 162,
            PosterPath = "https://image.tmdb.org/t/p/w500/kyeqWdyUXW608qlYkRqosgbbJyK.jpg"
        },
        new Movie {
            Id = 2,
            Title = "Мстители: Финал",
            Overview = "Оставшиеся в живых члены команды Мстителей и их союзники должны разработать новый план, который поможет противостоять разрушительным действиям могущественного титана Таноса.",
            ReleaseDate = new DateTime(2019, 4, 26),
            VoteAverage = 8.4,
            Runtime = 181,
            PosterPath = "https://image.tmdb.org/t/p/w500/or06FN3Dka5tukK1e9sl16pB3iy.jpg"
        },
        new Movie {
            Id = 3,
            Title = "Интерстеллар",
            Overview = "Когда засуха приводит человечество к продовольственному кризису, коллектив исследователей и учёных отправляется сквозь червоточину в путешествие, чтобы превзойти прежние ограничения для космических путешествий человека.",
            ReleaseDate = new DateTime(2014, 11, 7),
            VoteAverage = 8.6,
            Runtime = 169,
            PosterPath = "https://image.tmdb.org/t/p/w500/gEU2QniE6E77NI6lCU6MxlNBvIx.jpg"
        },
        new Movie {
            Id = 4,
            Title = "Джокер",
            Overview = "Готэм, начало 1980-х годов. Комик Артур Флек живет с больной матерью, которая с детства учит его «ходить с улыбкой». Пытаясь нести в мир хорошее и дарить людям радость.",
            ReleaseDate = new DateTime(2019, 10, 4),
            VoteAverage = 8.4,
            Runtime = 122,
            PosterPath = "https://image.tmdb.org/t/p/w500/xLxgVxFWvb9hhUxCDI9QITurxj7.jpg"
        },
        new Movie {
            Id = 5,
            Title = "Начало",
            Overview = "Кобб — талантливый вор, лучший из лучших в опасном искусстве извлечения: он крадет ценные секреты из глубин подсознания во время сна.",
            ReleaseDate = new DateTime(2010, 7, 16),
            VoteAverage = 8.4,
            Runtime = 148,
            PosterPath = "https://image.tmdb.org/t/p/w500/9gkFW7iyWLSVvjSU1LhqJM4edko.jpg"
        },
        new Movie {
            Id = 6,
            Title = "Король Лев",
            Overview = "У величественного Короля-Льва Муфасы рождается наследник по имени Симба. Уже в детстве любознательный малыш становится жертвой интриг своего завистливого дяди Шрама.",
            ReleaseDate = new DateTime(1994, 6, 24),
            VoteAverage = 8.3,
            Runtime = 88,
            PosterPath = "https://image.tmdb.org/t/p/w500/rV7YpQqtKFgXcG1tZDqQfUkFz9N.jpg"
        }
    };
        }


        public async Task<Movie> GetMovieDetailsAsync(int movieId)
        {
            try
            {
                var url = $"{BaseUrl}/movie/{movieId}?api_key={ApiKey}&language=ru-RU";
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var movieDto = JsonSerializer.Deserialize<MovieDto>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return new Movie
                    {
                        Id = movieDto.Id,
                        Title = movieDto.Title ?? "Без названия",
                        Overview = movieDto.Overview ?? "Нет описания",
                        PosterPath = movieDto.PosterPath != null ?
                            $"https://image.tmdb.org/t/p/w500{movieDto.PosterPath}" :
                            "/placeholder-poster.jpg",
                        VoteAverage = movieDto.VoteAverage,
                        ReleaseDate = DateTime.TryParse(movieDto.ReleaseDate, out var date) ? date : DateTime.MinValue
                    };
                }

                Console.WriteLine($"Ошибка получения деталей фильма: {response.StatusCode}");
                return new Movie();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения деталей: {ex.Message}");
                return new Movie();
            }
        }

        public async Task<List<Genre>> GetGenresAsync()
        {
            try
            {
                var url = $"{BaseUrl}/genre/movie/list?api_key={ApiKey}&language=ru-RU";
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var genreResponse = JsonSerializer.Deserialize<GenreResponse>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return genreResponse?.Genres ?? new List<Genre>();
                }

                Console.WriteLine($"Ошибка получения жанров: {response.StatusCode}");
                return new List<Genre>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения жанров: {ex.Message}");
                return new List<Genre>();
            }
        }
    }

    public class TMDBResponse
    {
        public List<MovieDto> Results { get; set; } = new List<MovieDto>();
    }

    public class MovieDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Overview { get; set; }

        [JsonPropertyName("poster_path")]
        public string PosterPath { get; set; }

        [JsonPropertyName("release_date")]
        public string ReleaseDate { get; set; }

        [JsonPropertyName("vote_average")]
        public double VoteAverage { get; set; }

        
    }

    public class GenreResponse
    {
        public List<Genre> Genres { get; set; } = new List<Genre>();
    }
}