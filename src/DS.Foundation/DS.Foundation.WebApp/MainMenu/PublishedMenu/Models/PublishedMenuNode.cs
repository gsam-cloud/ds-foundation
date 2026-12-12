namespace DS.Foundation.WebApp.MainMenu.PublishedMenu.Models
{
    /// <summary>
    /// Node in a published menu module. <see cref="Children"/> is recursive.
    /// </summary>
    public class PublishedMenuNode
    {
        public long Code { get; set; }

        public string Name { get; set; } = "";

        /// <summary>Application base URL for this item; empty means resolve relative to the current site.</summary>
        public string? BaseUrl { get; set; }

        /// <summary>Click path segment; empty = no navigation; <c>/</c> = application root.</summary>
        public string? Segment { get; set; }

        public bool Disabled { get; set; }

        public int SortOrder { get; set; }

        public List<PublishedMenuNode> Children { get; set; } = new();
    }
}