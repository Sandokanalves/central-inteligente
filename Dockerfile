# ==========================================
# Estágio 1: Build (SDK completo)
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copia apenas os .csproj primeiro para aproveitar o cache do restore
COPY src/CentralInteligente.Dominio/CentralInteligente.Dominio.csproj src/CentralInteligente.Dominio/
COPY src/CentralInteligente.Aplicacao/CentralInteligente.Aplicacao.csproj src/CentralInteligente.Aplicacao/
COPY src/CentralInteligente.Infraestrutura/CentralInteligente.Infraestrutura.csproj src/CentralInteligente.Infraestrutura/
COPY src/CentralInteligente.API/CentralInteligente.API.csproj src/CentralInteligente.API/

RUN dotnet restore src/CentralInteligente.API/CentralInteligente.API.csproj

# Agora copia o restante do código-fonte e publica em Release
COPY src/ src/
RUN dotnet publish src/CentralInteligente.API/CentralInteligente.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ==========================================
# Estágio 2: Runtime (imagem enxuta, sem SDK)
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app

COPY --from=build /app/publish .

# Segurança: executa como usuário não-root (app) na porta 8080
USER $APP_UID
EXPOSE 8080

ENTRYPOINT ["dotnet", "CentralInteligente.API.dll"]