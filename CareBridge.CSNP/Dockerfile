# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["CareBridge.CSNP.csproj", "./"]
RUN dotnet restore "./CareBridge.CSNP.csproj"
COPY . .
RUN dotnet publish "CareBridge.CSNP.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 5000
EXPOSE 5001
ENTRYPOINT ["dotnet", "CareBridge.CSNP.dll"]
