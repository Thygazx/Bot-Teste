FROM https://microsoft.com AS build
WORKDIR /src

# Copia o .csproj e restaura as dependências
COPY ["src/Bot-Teste/Bot-Teste.csproj", "src/Bot-Teste/"]
RUN dotnet restore "src/Bot-Teste/Bot-Teste.csproj"

# Copia o restante do código e compila a aplicação
COPY . .
WORKDIR "/src/src/Bot-Teste"
RUN dotnet publish "Bot-Teste.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Estágio final (Linux leve)
FROM https://microsoft.com AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Bot-Teste.dll"]
