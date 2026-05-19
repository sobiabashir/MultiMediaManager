using MultiMediaStore.Entities;

namespace MultiMediaStore.Models
{
    public class MediaListViewModel
    {
        public IQueryable<Media> MediaList { get; set; }
        public int PageSize { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string? Term { get; set; }
    }
}
