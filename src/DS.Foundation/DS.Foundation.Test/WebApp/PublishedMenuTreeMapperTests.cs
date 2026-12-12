using DS.Foundation.WebApp.MainMenu.PublishedMenu;
using DS.Foundation.WebApp.MainMenu.PublishedMenu.Models;

namespace DS.Foundation.Test.WebAppTests
{
    public class PublishedMenuTreeMapperTests
    {
        [Fact]
        public void FlattenForMainMenu_SkipsDisabledModule()
        {
            var modules = new List<PublishedMenuModule>
            {
                new PublishedMenuModule { Code = "OBX", Disabled = true, Items = { new PublishedMenuNode { Code = 1, Name = "X" } } }
            };

            var items = PublishedMenuTreeMapper.FlattenForMainMenu(modules, "OBX", "/home", "localhost");

            Assert.Empty(items);
        }

        [Fact]
        public void FlattenForMainMenu_OmitsDisabledNodesAndDoesNotTraverseTheirDescendants()
        {
            var modules = new List<PublishedMenuModule>
            {
                new PublishedMenuModule
                {
                    Code = "OBX",
                    Items =
                    {
                        new PublishedMenuNode
                        {
                            Code = 1,
                            Name = "Section",
                            Children =
                            {
                                new PublishedMenuNode { Code = 10, Name = "Visible", Segment = "visible" },
                                new PublishedMenuNode
                                {
                                    Code = 2,
                                    Name = "Disabled",
                                    Disabled = true,
                                    Children =
                                    {
                                        new PublishedMenuNode { Code = 4, Name = "Would be hidden", Segment = "hijo" }
                                    }
                                }
                            }
                        }
                    }
                }
            };

            var items = PublishedMenuTreeMapper.FlattenForMainMenu(modules, "OBX", "/", "localhost");

            Assert.Equal(new[] { "OBX:10" }, items.Select(x => x.ID));
        }

        [Fact]
        public void FlattenForMainMenu_SkipsDisabledSectionRootsWithoutFlatteningTheirChildren()
        {
            var modules = new List<PublishedMenuModule>
            {
                new PublishedMenuModule
                {
                    Code = "OBX",
                    Items =
                    {
                        new PublishedMenuNode
                        {
                            Code = 1,
                            Name = "Disabled section",
                            Disabled = true,
                            Children =
                            {
                                new PublishedMenuNode { Code = 99, Name = "Orphan in payload", Segment = "x" }
                            }
                        }
                    }
                }
            };

            var items = PublishedMenuTreeMapper.FlattenForMainMenu(modules, "OBX", "/", "localhost");

            Assert.Empty(items);
        }

        [Fact]
        public void FlattenForMainMenu_FlattensChildrenUnderRootsWithUrls()
        {
            var modules = new List<PublishedMenuModule>
            {
                new PublishedMenuModule
                {
                    Code = "OBX",
                    Items =
                    {
                        new PublishedMenuNode
                        {
                            Code = 1,
                            Name = "Root",
                            Children =
                            {
                                new PublishedMenuNode
                                {
                                    Code = 2,
                                    Name = "Pedidos",
                                    Segment = "pedidos",
                                    SortOrder = 1
                                },
                                new PublishedMenuNode
                                {
                                    Code = 3,
                                    Name = "Disabled",
                                    Segment = "x",
                                    Disabled = true,
                                    Children =
                                    {
                                        new PublishedMenuNode { Code = 4, Name = "Hidden", Segment = "h" }
                                    }
                                }
                            }
                        }
                    }
                }
            };

            var items = PublishedMenuTreeMapper.FlattenForMainMenu(modules, "OBX", "/pedidos/5", "localhost:5000");

            Assert.Equal(new[] { "OBX:2" }, items.Select(x => x.ID));
            Assert.Equal("/pedidos", items[0].Url);
            Assert.Equal("active", items[0].SelectedClass);
            Assert.DoesNotContain(items, x => x.ID == "OBX:3" || x.ID == "OBX:4");
        }

        [Theory]
        [InlineData("https://other.app", "other.app", "seg", "/seg")]
        [InlineData("https://other.app", "localhost", "seg", "https://other.app/seg")]
        [InlineData(null, "localhost", "/", "/")]
        public void BuildUrl_RespectsAuthority(string? baseUrl, string requestHost, string segment, string expected)
        {
            var url = PublishedMenuUrlBuilder.BuildUrl(baseUrl, segment, requestHost);
            Assert.Equal(expected, url);
        }
    }
}