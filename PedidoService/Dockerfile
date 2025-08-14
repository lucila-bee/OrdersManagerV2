# Consulte https://aka.ms/customizecontainer para aprender a personalizar su contenedor de depuración y cómo Visual Studio usa este Dockerfile para compilar sus imágenes para una depuración más rápida.

# Esta fase se usa cuando se ejecuta desde VS en modo rápido (valor predeterminado para la configuración de depuración)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Esta fase se usa para compilar el proyecto de servicio
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiar archivos de proyecto y restaurar dependencias
COPY ["PedidoService/PedidoService.csproj", "PedidoService/"]
COPY ["Common/Common.csproj", "Common/"]
COPY ["StockService/StockService.csproj", "StockService/"]
RUN dotnet restore "PedidoService/PedidoService.csproj"

# Copiar código fuente
COPY ["PedidoService/", "PedidoService/"]
COPY ["Common/", "Common/"]
COPY ["StockService/", "StockService/"]

# Compilar
WORKDIR "/src/PedidoService"
RUN dotnet build "PedidoService.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publicar la aplicación - solo PedidoService
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "PedidoService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Imagen final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "PedidoService.dll"]