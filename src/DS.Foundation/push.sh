. clean.sh
. build.sh

dotnet nuget push **/DS.Foundation.8.*.nupkg --no-symbols --api-key oy2fqkr4yh35hlfi4g7qufwsb3h72nyutf2wz7mmmen76y --source https://api.nuget.org/v3/index.json --skip-duplicate

dotnet nuget push **/DS.Foundation.Authentication.8.*.nupkg --no-symbols --api-key oy2fqkr4yh35hlfi4g7qufwsb3h72nyutf2wz7mmmen76y --source https://api.nuget.org/v3/index.json --skip-duplicate

dotnet nuget push **/DS.Foundation.Automation.8.*.nupkg --no-symbols --api-key oy2fqkr4yh35hlfi4g7qufwsb3h72nyutf2wz7mmmen76y --source https://api.nuget.org/v3/index.json --skip-duplicate

dotnet nuget push **/DS.Foundation.Data.8.*.nupkg --no-symbols --api-key oy2fqkr4yh35hlfi4g7qufwsb3h72nyutf2wz7mmmen76y --source https://api.nuget.org/v3/index.json --skip-duplicate

dotnet nuget push **/DS.Foundation.Data.Tactica.8.*.nupkg --no-symbols --api-key oy2fqkr4yh35hlfi4g7qufwsb3h72nyutf2wz7mmmen76y --source https://api.nuget.org/v3/index.json --skip-duplicate

dotnet nuget push **/DS.Foundation.NHibernate.8.*.nupkg --no-symbols --api-key oy2fqkr4yh35hlfi4g7qufwsb3h72nyutf2wz7mmmen76y --source https://api.nuget.org/v3/index.json --skip-duplicate

dotnet nuget push **/DS.Foundation.WebApi.8.*.nupkg --no-symbols --api-key oy2fqkr4yh35hlfi4g7qufwsb3h72nyutf2wz7mmmen76y --source https://api.nuget.org/v3/index.json --skip-duplicate

dotnet nuget push **/DS.Foundation.Licensing.8.*.nupkg --no-symbols --api-key oy2fqkr4yh35hlfi4g7qufwsb3h72nyutf2wz7mmmen76y --source https://api.nuget.org/v3/index.json --skip-duplicate
