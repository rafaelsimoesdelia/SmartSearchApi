# Build a partir da raiz repo-utils (contexto: ..)
# docker build -f SmartSearchApi/Dockerfile -t smart-search-api:local .

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY SmartSearchApi/SmartSearchApi.csproj SmartSearchApi/
COPY api-vivestone-bff/vivestone.bff.Core/vivestone.bff.Core.csproj api-vivestone-bff/vivestone.bff.Core/
COPY api-vivestone-bff/vivestone.bff.Integrations/vivestone.bff.Integrations.csproj api-vivestone-bff/vivestone.bff.Integrations/
COPY api-vivestone-bff/vivestone.bff.Application/vivestone.bff.Application.csproj api-vivestone-bff/vivestone.bff.Application/

RUN dotnet restore SmartSearchApi/SmartSearchApi.csproj --source https://api.nuget.org/v3/index.json

COPY SmartSearchApi/ SmartSearchApi/
COPY api-vivestone-bff/vivestone.bff.Core/ api-vivestone-bff/vivestone.bff.Core/
COPY api-vivestone-bff/vivestone.bff.Integrations/ api-vivestone-bff/vivestone.bff.Integrations/
COPY api-vivestone-bff/vivestone.bff.Application/ api-vivestone-bff/vivestone.bff.Application/

RUN dotnet publish SmartSearchApi/SmartSearchApi.csproj \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SmartSearchApi.dll"]
