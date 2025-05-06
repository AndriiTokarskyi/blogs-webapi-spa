# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /app

# Copy everything (parent folder includes .csproj, wwwroot, other folders)
COPY . ./

# Restore dependencies
RUN dotnet restore ./BlogsApp.Web/BlogsApp.Web.csproj

# Build the app (Release mode)
RUN dotnet publish ./BlogsApp.Web/BlogsApp.Web.csproj -c Release -o /app/publish

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

WORKDIR /app

# Copy published app from build stage
COPY --from=build /app/publish .

# Copy static files
COPY ./BlogsApp.Web/wwwroot ./wwwroot

# Set environment variables if needed
ENV ASPNETCORE_URLS=http://+:5000

# Expose port
EXPOSE 5000

# Start the app
ENTRYPOINT ["dotnet", "BlogsApp.Web.dll"]