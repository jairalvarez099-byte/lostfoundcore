# ---- Etapa 1: compilar y publicar ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restaurar dependencias (capa cacheable)
COPY LostFoundCore.csproj .
RUN dotnet restore

# Copiar el resto y publicar en modo Release
COPY . .
RUN dotnet publish LostFoundCore.csproj -c Release -o /app /p:UseAppHost=false

# ---- Etapa 2: imagen de ejecución (más liviana) ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

# Render entrega el puerto por la variable PORT; usamos 10000 por defecto
ENV ASPNETCORE_URLS=http://0.0.0.0:10000
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000

ENTRYPOINT ["dotnet", "LostFoundCore.dll"]
