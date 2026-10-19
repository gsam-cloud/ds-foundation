namespace DS.Foundation.WebApp.MainMenu
{
    /// <summary>
    /// Options for the main menu.
    /// </summary>
    public class MainMenuOptions
    {
        /// <summary>
        /// Gets or sets the code of the current application, for example "CRM".
        /// When set, the roles the user has in this application (ApplicationRoles claim issued by
        /// DS.Foundation.Authentication) are added to the general roles used to filter the menu.
        /// When empty, only the general roles are used.
        /// </summary>
        public string ApplicationCode { get; set; } = "";
    }
}
