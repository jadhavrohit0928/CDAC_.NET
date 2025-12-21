namespace ASP_NET_EFDEMO_DAY_003.Models
{
    public class Post
    {
        public int PostId { get; set; }
        public string? PostTitle { get; set; }
        public string? Content { get; set; }

        // Foreign key property for the related blog
        public int BlogId { get; set; }

        // Navigation Properties: A post belongs to new blog
        public Blog Blog { get; set; }
    }
}
