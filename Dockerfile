# =========================================================
# Stage 1: Build & Publish (Utiliza a imagem SDK do .NET 10)
# =========================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar os arquivos .csproj separadamente para aproveitar o cache de camadas do Docker
COPY ["Api/src/ClienteApi.Api/ClienteApi.Api.csproj", "Api/src/ClienteApi.Api/"]
COPY ["Api/src/ClienteApi.Application/ClienteApi.Application.csproj", "Api/src/ClienteApi.Application/"]
COPY ["Api/src/ClienteApi.Domain/ClienteApi.Domain.csproj", "Api/src/ClienteApi.Domain/"]
COPY ["Api/src/ClienteApi.Infrastructure/ClienteApi.Infrastructure.csproj", "Api/src/ClienteApi.Infrastructure/"]

# Restaurar as dependências dos projetos
RUN dotnet restore "Api/src/ClienteApi.Api/ClienteApi.Api.csproj"

# Copiar todo o código-fonte
COPY . .

# Compilar e publicar a aplicação em modo Release
WORKDIR "/src/Api/src/ClienteApi.Api"
RUN dotnet publish "ClienteApi.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# =========================================================
# Stage 2: Runtime (Imagem minimalista e segura)
# =========================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Criar pasta para persistência do banco de dados SQLite e ajustar permissões para o usuário 'app'
RUN mkdir -p /app/data && chown -R app:app /app/data

# Copiar os artefatos publicados do estágio de build
COPY --from=build --chown=app:app /app/publish .

# Definir variável de ambiente para salvar o SQLite na pasta /app/data
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/cliente.db"
ENV ASPNETCORE_URLS="http://+:8080"

# Boas Práticas de Segurança: Executar com usuário sem privilégios de root
USER app

EXPOSE 8080

ENTRYPOINT ["dotnet", "ClienteApi.Api.dll"]
