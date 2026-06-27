# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files first for better layer caching
COPY ["src/ProjectTaskManager.API/ProjectTaskManager.API.csproj", "src/ProjectTaskManager.API/"]
COPY ["src/ProjectTaskManager.Application/ProjectTaskManager.Application.csproj", "src/ProjectTaskManager.Application/"]
COPY ["src/ProjectTaskManager.Infrastructure/ProjectTaskManager.Infrastructure.csproj", "src/ProjectTaskManager.Infrastructure/"]
COPY ["src/ProjectTaskManager.Domain/ProjectTaskManager.Domain.csproj", "src/ProjectTaskManager.Domain/"]
COPY ["ProjectTaskManager.sln", "./"]

RUN dotnet restore "src/ProjectTaskManager.API/ProjectTaskManager.API.csproj"

# Copy everything and build
COPY . .
WORKDIR "/src/src/ProjectTaskManager.API"
RUN dotnet build "ProjectTaskManager.API.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "ProjectTaskManager.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3     CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "ProjectTaskManager.API.dll"]
