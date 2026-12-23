# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore separately so packages stay cached until the csproj changes
COPY todo-devops-aspnet.api/todo-devops-aspnet.api.csproj todo-devops-aspnet.api/
RUN dotnet restore todo-devops-aspnet.api/todo-devops-aspnet.api.csproj

COPY todo-devops-aspnet.api/ todo-devops-aspnet.api/
RUN dotnet publish todo-devops-aspnet.api/todo-devops-aspnet.api.csproj \
    -c Release -o /app/publish --no-restore /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# The .NET base image listens on 8080 by default and provides a non-root user
EXPOSE 8080
USER $APP_UID

ENTRYPOINT ["dotnet", "todo-devops-aspnet.api.dll"]
