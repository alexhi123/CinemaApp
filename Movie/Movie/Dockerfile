# Этап 1: Сборка
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Movie.csproj", "./"]
RUN dotnet restore "Movie.csproj"
COPY . .
RUN dotnet publish "Movie.csproj" -c Release -o /app/publish

# Этап 2: Запуск
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Указываем порт
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Точка входа
ENTRYPOINT ["dotnet", "Movie.dll"]