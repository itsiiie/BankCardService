# STAGE 1: Build Environment
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy all .csproj files individually to leverage Docker layer caching
# This ensures 'dotnet restore' only re-runs if a project file changes
COPY ["src/BankCardService.API/BankCardService.API.csproj", "BankCardService.API/"]
COPY ["src/BankCardService.Application/BankCardService.Application.csproj", "BankCardService.Application/"]
COPY ["src/BankCardService.Domain/BankCardService.Domain.csproj", "BankCardService.Domain/"]
COPY ["src/BankCardService.Infrastructure/BankCardService.Infrastructure.csproj", "BankCardService.Infrastructure/"]

# Restore dependencies for the entire solution
RUN dotnet restore "BankCardService.API/BankCardService.API.csproj"

# Copy the rest of the source code
COPY src/ .

# Build the API project in Release mode
WORKDIR "/src/BankCardService.API"
RUN dotnet build "BankCardService.API.csproj" -c Release -o /app/build

# STAGE 2: Publish Environment
FROM build AS publish
# Publish the application to a folder, disabling the app host for a smaller footprint
RUN dotnet publish "BankCardService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# STAGE 3: Final Runtime Image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Configure the ASP.NET Core environment
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Copy only the published files from the previous stage
COPY --from=publish /app/publish .

# Set the entry point to run the application
ENTRYPOINT ["dotnet", "BankCardService.API.dll"]