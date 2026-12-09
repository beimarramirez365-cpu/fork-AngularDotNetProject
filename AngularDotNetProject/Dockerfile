# Stage 1: Build and publish .NET Core 3.1 API
FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src

# Copy solution and project files first for better layer caching
COPY AngularDotNetProject.sln ./
COPY AngularDotNetProject/AngularDotNetProject.API.csproj AngularDotNetProject/
COPY AngularDotNetProject.Domain/AngularDotNetProject.Domain.csproj AngularDotNetProject.Domain/
COPY AngularDotNetProject.Repository/AngularDotNetProject.Repository.csproj AngularDotNetProject.Repository/

RUN dotnet restore AngularDotNetProject/AngularDotNetProject.API.csproj

# Copy the rest of the source and publish
COPY . .
RUN dotnet publish AngularDotNetProject/AngularDotNetProject.API.csproj -c Release -o /app/publish --no-restore

# Stage 2: Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:5002
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 5002

COPY --from=build /app/publish ./

ENTRYPOINT ["dotnet", "AngularDotNetProject.API.dll"]
