. clean.sh
. build.sh

dotnet nuget push **/DS.Foundation.6.*.nupkg --no-symbols --api-key oy2fsuemb7mjcp2v6irqaiduprnyex4erdymtobtfxeqli --source https://api.nuget.org/v3/index.json

dotnet nuget push **/DS.Foundation.Authentication.6.*.nupkg --no-symbols --api-key oy2fsuemb7mjcp2v6irqaiduprnyex4erdymtobtfxeqli --source https://api.nuget.org/v3/index.json

dotnet nuget push **/DS.Foundation.NHibernate.6.*.nupkg --no-symbols --api-key oy2fsuemb7mjcp2v6irqaiduprnyex4erdymtobtfxeqli --source https://api.nuget.org/v3/index.json

dotnet nuget push **/DS.Foundation.Data.6.*.nupkg --no-symbols --api-key oy2fsuemb7mjcp2v6irqaiduprnyex4erdymtobtfxeqli --source https://api.nuget.org/v3/index.json

dotnet nuget push **/DS.Foundation.Data.FluentMigrator.6.*.nupkg --no-symbols --api-key oy2fsuemb7mjcp2v6irqaiduprnyex4erdymtobtfxeqli --source https://api.nuget.org/v3/index.json
