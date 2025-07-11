. clean.sh
. build.sh

dotnet nuget push **/DS.Foundation.Data.Tactica.8.*.nupkg --no-symbols --api-key oy2mtmdlmhxsz7pxybcatn7f2e6f3sxephp5ofhu6inyqq --source https://api.nuget.org/v3/index.json --skip-duplicate

