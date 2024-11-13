using DS.Foundation.Authentication.Security;
using DS.Foundation.Authentication.Services;
using DS.Foundation.Extensions;
using DS.Foundation.WebApi.Client;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace DS.Foundation.Test
{
    public class RunCmdTestFixture
        : IClassFixture<RunCmdTestFixture>
    {
        [Fact]
        public void RunDataBridgeTool()
        {

            var file = "C:\\Storesys.Companion\\databridge-tool\\HQS.DataBridge.Tool.exe";
            var cmd = new RunCmd(file, "--help");
            cmd.Execute();


            var file2 = "C:\\Storesys.Companion\\databridge-tool\\HQS.DataBridge.Tool.exe";
            var cmd2 = new RunCmd(
                file2, "convert",
                "--working-directory=C:\\Work\\GSAM\\INAUM",
                "--origen=CLARION",
                "--variante=SANTAROSA",
                "--to-storesys-csv");
            cmd2.Execute();


        }


        [Fact]
        public void GetFoundationServices()
        {
            var serviceCollection = new ServiceCollection();

            serviceCollection.AddFoundationServices(new IServiceRepository[]
            {
                new DS.Foundation.ServiceRepository(),
                new DS.Foundation.Authentication.ServiceRepository()
            });
        }

    }
}