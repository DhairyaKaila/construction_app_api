# Multi-stage build for ASP.NET Core 10 Clean Architecture project

# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first for better caching
COPY ConstructionManagement.Domain/ConstructionManagement.Domain.csproj ./ConstructionManagement.Domain/
COPY ConstructionManagement.Application/ConstructionManagement.Application.csproj ./ConstructionManagement.Application/
COPY ConstructionManagement.Infrastructure/ConstructionManagement.Infrastructure.csproj ./ConstructionManagement.Infrastructure/
COPY construction_app_api/construction_app_api.csproj ./construction_app_api/

# Restore dependencies
RUN dotnet restore construction_app_api/construction_app_api.csproj

# Copy all source files
COPY ConstructionManagement.Domain/ ./ConstructionManagement.Domain/
COPY ConstructionManagement.Application/ ./ConstructionManagement.Application/
COPY ConstructionManagement.Infrastructure/ ./ConstructionManagement.Infrastructure/
COPY construction_app_api/ ./construction_app_api/

# Stage 2: Publish
FROM build AS publish
WORKDIR /src/construction_app_api
RUN dotnet publish construction_app_api.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Create directories for uploads, logs, and wwwroot
RUN mkdir -p /app/uploads /app/logs /app/wwwroot

# Copy published output from previous stage
COPY --from=publish /app/publish .

# Set environment variables for Render
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Expose port 8080 for Render
EXPOSE 8080

# Set entrypoint
ENTRYPOINT ["dotnet", "construction_app_api.dll"]
