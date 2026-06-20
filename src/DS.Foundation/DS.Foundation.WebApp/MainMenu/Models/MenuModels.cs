namespace DS.Foundation.WebApp.MainMenu.Models
{
    public class Menu
    {
        public string ID { get; set; } = "";
        public string? ParentID { get; set; }
        public string Content { get; set; } = "";
        public string Url { get; set; } = "";
        public string SelectedClass { get; set; } = "";
        public string OnClick { get; set; } = "";
        public long Order { get; set; }
        public List<string> AllowedRoles { get; set; } = new();
    }

    public class MenuViewModel
    {
        public string ID { get; set; } = "";
        public string? ParentID { get; set; }
        public string Content { get; set; } = "";
        public string Url { get; set; } = "";
        public string SelectedClass { get; set; } = "";
        public string OnClick { get; set; } = "";
        public IList<MenuViewModel> Children { get; set; } = new List<MenuViewModel>();
    }
}
