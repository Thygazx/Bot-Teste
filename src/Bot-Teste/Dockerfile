FROM mcr.microsoft.com/dotnet/aspnet:10.0-nanoserver-ltsc2022 AS base
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-nanoserver-ltsc2022 AS build
ARG configuration=Release
WORKDIR /src
COPY ["src/Bot-Teste/Bot-Teste.csproj", "src/Bot-Teste/"]
RUN dotnet restore "src\Bot-Teste\Bot-Teste.csproj"
COPY . .
WORKDIR "/src/src/Bot-Teste"
RUN dotnet build "Bot-Teste.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "Bot-Teste.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Bot-Teste.dll"]
