namespace DS.Foundation.WebApp.MainMenu.PublishedMenu.Models
{
    /// <summary>
    /// Top level of a published menu tree (for example a catalog system). Shape is service-agnostic;
    /// map your API response into these types before flattening.
    /// </summary>
    public class PublishedMenuModule
    {
        public string Code { get; set; } = "";

        public string Name { get; set; } = "";

        public bool Disabled { get; set; }

        public List<PublishedMenuNode> Items { get; set; } = new();
    }
}