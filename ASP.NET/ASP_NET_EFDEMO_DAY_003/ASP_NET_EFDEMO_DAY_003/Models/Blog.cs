namespace ASP_NET_EFDEMO_DAY_003.Models
{
    public class Blog
    {
        public int BlogId { get; set; } // convention will be trated as class
        public string? Url { get; set; }

        // NAvigation property: A blog can have many post

        public List<Post> Posts { get; set; } =  new List<Post>();
    }
}
