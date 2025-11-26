namespace MovieAPI.Model
{
   public class MovieModel
   {
      public required string MovieId { get; init; }

      public required string MovieName { get; init; }

      public string Description { get; init; } = "";

      public string Genres { get; init; } = "";

      public string CoverUrl { get; set; } = "";

      public DateTime ReleasedAt { get; init; }

      public bool Favorited { get; init; } = false;


   }
}
