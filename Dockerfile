# ── Stage 1: Build ──────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and all project files first (layer-cache friendly)
COPY QuantityMeasurementApp.sln ./
COPY QuantityMeasurementApp.Api/QuantityMeasurementApp.Api.csproj                                           QuantityMeasurementApp.Api/
COPY QuantityMeasurementAppBusinessLayer/QuantityMeasurementAppBusinessLayer.csproj                         QuantityMeasurementAppBusinessLayer/
COPY QuantityMeasurementAppModelLayer/QuantityMeasurementAppModelLayer.csproj                               QuantityMeasurementAppModelLayer/
COPY QuantityMeasurementAppRepositoryLayer/QuantityMeasurementAppRepositoryLayer.csproj                     QuantityMeasurementAppRepositoryLayer/

# Restore dependencies
RUN dotnet restore QuantityMeasurementApp.sln

# Copy all source code
COPY . .

# Publish the API project
RUN dotnet publish QuantityMeasurementApp.Api/QuantityMeasurementApp.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ── Stage 2: Runtime ─────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy published output from build stage
COPY --from=build /app/publish .

# Render sets PORT env var; default to 8080
ENV PORT=8080
ENV ASPNETCORE_URLS=http://0.0.0.0:${PORT}
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE ${PORT}

ENTRYPOINT ["dotnet", "QuantityMeasurementApp.Api.dll"]
