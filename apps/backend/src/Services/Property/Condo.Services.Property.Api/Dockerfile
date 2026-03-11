FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "apps/backend/src/Services/Property/Condo.Services.Property.Api/Condo.Services.Property.Api.csproj"
RUN dotnet publish "apps/backend/src/Services/Property/Condo.Services.Property.Api/Condo.Services.Property.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080;http://+:8081
EXPOSE 8080
EXPOSE 8081
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Condo.Services.Property.Api.dll"]
