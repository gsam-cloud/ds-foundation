using DS.Foundation.WebApp.MainMenu;
using DS.Foundation.WebApp.MainMenu.PublishedMenu;
using DS.Foundation.WebApp.MainMenu.PublishedMenu.Models;
using Microsoft.Extensions.Options;

namespace DS.Foundation.Test.WebAppTests
{
    public class PublishedMenuTreeDataSourceTests
    {
        private sealed class FixedLoader : IPublishedMenuTreeLoader
        {
            public Task<IReadOnlyList<PublishedMenuModule>> LoadAsync(CancellationToken cancellationToken) =>
                Task.FromResult<IReadOnlyList<PublishedMenuModule>>(new List<PublishedMenuModule>
                {
                    new PublishedMenuModule
                    {
                        Code = "CRM",
                        Items =
                        {
                            new PublishedMenuNode
                            {
                                Code = 10,
                                Name = "Root",
                                Children = { new PublishedMenuNode { Code = 11, Name = "Home", Segment = "/", SortOrder = 1 } }
                            }
                        }
                    }
                });
        }

        [Fact]
        public async Task GetMenuItemsAsync_UsesSystemCodeFromOptions()
        {
            var source = new PublishedMenuTreeDataSource(
                new FixedLoader(),
                Options.Create(new PublishedMenuTreeOptions { SystemCode = "CRM" }));

            var items = await source.GetMenuItemsAsync(new MenuRequestContext { Route = "/", UserRoles = Array.Empty<string>() });

            Assert.Single(items);
            Assert.Equal("CRM:11", items[0].ID);
        }

        [Fact]
        public async Task GetMenuItemsAsync_WithoutSystemCode_Throws()
        {
            var source = new PublishedMenuTreeDataSource(
                new FixedLoader(),
                Options.Create(new PublishedMenuTreeOptions()));

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                source.GetMenuItemsAsync(new MenuRequestContext { Route = "/", UserRoles = Array.Empty<string>() }));
        }
    }
}