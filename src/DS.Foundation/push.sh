. clean.sh
. build.sh

dotnet nuget push **/DS.Foundation.8.*.nupkg --no-symbols --api-key oy2bdpe42qtuu5otyvsqz6bm3wf2zsaenmh5xso6wtaebm --source https://api.nuget.org/v3/index.json

dotnet nuget push **/DS.Foundation.Authentication.8.*.nupkg --no-symbols --api-key oy2bdpe42qtuu5otyvsqz6bm3wf2zsaenmh5xso6wtaebm --source https://api.nuget.org/v3/index.json

dotnet nuget push **/DS.Foundation.Data.8.*.nupkg --no-symbols --api-key oy2bdpe42qtuu5otyvsqz6bm3wf2zsaenmh5xso6wtaebm --source https://api.nuget.org/v3/index.json

dotnet nuget push **/DS.Foundation.Data.FluentMigrator.8.*.nupkg --no-symbols --api-key oy2bdpe42qtuu5otyvsqz6bm3wf2zsaenmh5xso6wtaebm --source https://api.nuget.org/v3/index.json

dotnet nuget push **/DS.Foundation.NHibernate.8.*.nupkg --no-symbols --api-key oy2bdpe42qtuu5otyvsqz6bm3wf2zsaenmh5xso6wtaebm --source https://api.nuget.org/v3/index.json

dotnet nuget push **/DS.Foundation.WebApi.8.*.nupkg --no-symbols --api-key oy2bdpe42qtuu5otyvsqz6bm3wf2zsaenmh5xso6wtaebm --source https://api.nuget.org/v3/index.json

dotnet nuget push **/DS.Foundation.WebApp.8.*.nupkg --no-symbols --api-key oy2bdpe42qtuu5otyvsqz6bm3wf2zsaenmh5xso6wtaebm --source https://api.nuget.org/v3/index.json
