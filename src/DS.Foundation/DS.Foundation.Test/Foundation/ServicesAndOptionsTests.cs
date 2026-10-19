using DS.Foundation.Configuration.Options;
using DS.Foundation.Configuration.Options.DataIntegration;
using DS.Foundation.Configuration.Options.DS;
using DS.Foundation.Configuration.Options.WebApi;
using DS.Foundation.Extensions;
using DS.Foundation.Reflection;
using DS.Foundation.Security.Cryptography;
using DS.Foundation.Services;
using DS.Foundation.Services.Extensions;
using DS.Foundation.Services.TimeServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DS.Foundation.Test.FoundationTests
{
    public class TestApplicationServiceRepository : IServiceRepository
    {
    }

    public class TestApplicationService : IApplicationService
    {
    }

    public class ServicesAndOptionsTests
    {
        private static SystemDateTimeProviderService CreateDateProvider(string date) =>
            new SystemDateTimeProviderService(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string> { ["System:Date"] = date })
                .Build());

        [Fact]
        public void AddFoundationServices_RegistersFoundationServicesAsScoped()
        {
            var services = new ServiceCollection().AddFoundationServices(new IServiceRepository[] { new ServiceRepository() });

            var descriptor = Assert.Single(services, d => d.ServiceType == typeof(DsCryptographyService));
            Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
            Assert.Contains(services, d => d.ServiceType == typeof(SystemDateTimeProviderService));
        }

        [Fact]
        public void AddApplicationServices_RegistersApplicationServicesAsScoped()
        {
            var services = new ServiceCollection().AddApplicationServices(new IServiceRepository[] { new TestApplicationServiceRepository() });

            var descriptor = Assert.Single(services, d => d.ServiceType == typeof(TestApplicationService));
            Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
            Assert.DoesNotContain(services, d => d.ServiceType == typeof(DsCryptographyService));
        }

        [Fact]
        public void AddMapsterTypeAdapters_ReturnsTheSameCollection()
        {
            var services = new ServiceCollection();

            Assert.Same(services, services.AddMapsterTypeAdapters());
            Assert.Same(services, services.AddMapsterTypeAdapters(typeof(ServicesAndOptionsTests).Assembly));
            Assert.Empty(services);
        }

        [Theory]
        [InlineData("TODAY")]
        [InlineData("hoy")]
        public void SystemDateTimeProviderService_ReturnsTheCurrentDate(string date)
        {
            var before = DateTime.Now;

            var now = CreateDateProvider(date).GetNow();

            Assert.InRange(now, before, DateTime.Now);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void SystemDateTimeProviderService_WithoutConfiguredDate_ReturnsTheCurrentDate(bool nullConfiguration)
        {
            var configuration = nullConfiguration ? null : new ConfigurationBuilder().Build();
            var before = DateTime.Now;

            var now = new SystemDateTimeProviderService(configuration).GetNow();

            Assert.InRange(now, before, DateTime.Now);
        }

        [Fact]
        public void SystemDateTimeProviderService_WithBlankDate_ReturnsTheCurrentDate()
        {
            var before = DateTime.Now;

            Assert.InRange(CreateDateProvider("  ").GetNow(), before, DateTime.Now);
        }

        [Fact]
        public void SystemDateTimeProviderService_ReturnsTheConfiguredDateWithTheCurrentTime()
        {
            var now = CreateDateProvider("2024-02-29").GetNow();

            Assert.Equal(new DateTime(2024, 2, 29), now.Date);
        }

        [Fact]
        public void EmbeddedResourceProvider_ReadsResourcesByNameSuffix()
        {
            var provider = new EmbeddedResourceProvider(typeof(ServicesAndOptionsTests).Assembly);

            Assert.Contains("<item>valor</item>", provider.GetEmbeddedResourceAsString("sample-resource.xml"));
            using (var stream = provider.GetEmbeddedResourceAsStream("sample-resource.xml"))
            {
                Assert.True(stream.Length > 0);
            }
            Assert.Equal("valor", provider.GetEmbeddedResourceAsXmlDocument("sample-resource.xml").SelectSingleNode("/root/item").InnerText);
            Assert.Throws<InvalidOperationException>(() => provider.GetEmbeddedResourceAsString("missing.xml"));
        }

        [Fact]
        public void FolderResourceReader_OpensFilesRelativeToTheCurrentDirectory()
        {
            Assert.NotNull(new FolderResourceReader());
            var fileName = $"{Guid.NewGuid():N}.txt";
            var path = Path.Combine(Environment.CurrentDirectory, fileName);
            File.WriteAllText(path, "contenido");
            try
            {
                using var stream = FolderResourceReader.GetStream(fileName);
                using var reader = new StreamReader(stream);
                Assert.Equal("contenido", reader.ReadToEnd());
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void VersionProvider_ReturnsTheEntryAssemblyVersion()
        {
            var version = System.Reflection.Assembly.GetEntryAssembly().GetName().Version;

            Assert.Equal(new[] { version.Major, version.Minor, version.Build, version.Revision }, new VersionProvider().GetArray());
        }

        [Fact]
        public void SystemOptions_HasDefaultsAndDerivesTheCookieName()
        {
            var options = new SystemOptions { Code = "CRM" };

            Assert.Equal("CRM-USR-SID", options.CookieName);
            Assert.Equal("DEFAULT", options.Environment);
            Assert.Equal("", options.Name);
            Assert.False(options.Scheduler.Enable);
            Assert.Empty(options.Services);
            Assert.Equal("", options.Application.Code);
            Assert.Equal("", options.Application.Name);
            Assert.Empty(options.Application.Settings);
            Assert.Equal(30, options.Application.DataStore.Timeout);
        }

        [Fact]
        public void Options_HaveEmptyDefaults()
        {
            var setting = new SettingOptions();
            var service = new ServiceOptions();
            var webApi = new WebApiOptions();
            var identity = new DsIdentityOptions { SignInUrl = "/signin", CookieName = "c", CookieDomainDepth = 2 };
            var cryptography = new CryptographyOptions();

            Assert.Equal("", setting.Key + setting.Value);
            Assert.Equal("", service.Code + service.Name + service.BaseUrl);
            Assert.Equal("", webApi.BaseUrl + webApi.AuthType + webApi.AuthKey + webApi.AuthValue + webApi.AuthUsername + webApi.AuthPassword);
            Assert.Equal("/signin", identity.SignInUrl);
            Assert.Equal("c", identity.CookieName);
            Assert.Equal(2, identity.CookieDomainDepth);
            Assert.Equal(64, cryptography.Key.Length);
            Assert.Equal(32, cryptography.InitializationVector.Length);
        }

        [Fact]
        public void DataIntegrationOptions_HaveDefaults()
        {
            var lane = new DataLaneOptions();
            var task = new DataTaskOptions();
            var step = new DataStepOptions();
            var store = new DataStoreOptions();
            var security = store.Security;

            Assert.NotEqual(Guid.Empty, lane.InstanceGuid);
            Assert.Equal("", lane.Type + lane.Code + lane.Name + lane.TenantCode);
            Assert.Equal(0, lane.Order);
            Assert.False(lane.Enabled);
            Assert.Empty(lane.Tasks);
            Assert.NotEqual(Guid.Empty, task.InstanceGuid);
            Assert.Equal("", task.Type + task.Code + task.Name);
            Assert.Equal(0, task.Order);
            Assert.False(task.Enabled);
            Assert.Empty(task.Steps);
            Assert.NotEqual(Guid.Empty, step.InstanceGuid);
            Assert.Equal("", step.Type + step.Code + step.Name);
            Assert.Equal(0, step.Order);
            Assert.False(step.Enabled);
            Assert.Null(step.Source);
            Assert.Null(step.Destination);
            Assert.Equal(DataStoreTypeEnum.Database, store.Type);
            Assert.Equal("", store.Host + store.Path + store.Filter);
            Assert.Equal(0, store.Port);
            Assert.False(store.IsPathDirectory);
            Assert.Equal(30, store.Timeout);
            Assert.Equal("", security.AuthorizationType + security.Username + security.Password + security.BaseUrl
                + security.ApiKeyName + security.ApiKeyValue + security.ApiClientId + security.ApiClientSecret);
            Assert.Empty(security.Workspaces);
        }
    }
}
