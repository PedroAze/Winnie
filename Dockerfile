# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Directory.Packages.props ./
COPY src/Finance.Domain/Finance.Domain.csproj src/Finance.Domain/
COPY src/Finance.Infrastructure/Finance.Infrastructure.csproj src/Finance.Infrastructure/
COPY src/Finance.Api/Finance.Api.csproj src/Finance.Api/
RUN dotnet restore src/Finance.Api/Finance.Api.csproj

COPY src/ src/
RUN dotnet publish src/Finance.Api/Finance.Api.csproj --no-restore --configuration Release --output /app/publish

FROM build AS migrations
RUN dotnet tool install --tool-path /tools dotnet-ef --version 8.0.31
ENV PATH="/tools:${PATH}"
ENTRYPOINT ["dotnet-ef"]

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
RUN addgroup --system --gid 10001 finance && adduser --system --uid 10001 --ingroup finance finance
COPY --from=build /app/publish ./
USER finance
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Finance.Api.dll"]
