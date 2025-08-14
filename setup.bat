@echo off
echo 🚀 Iniciando Orders Manager Solution...

:: Verificar si Docker está funcionando
docker --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Docker no está instalado o no está funcionando
    pause
    exit /b 1
)

docker-compose --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Docker Compose no está instalado o no está funcionando
    pause
    exit /b 1
)

:: Limpiar contenedores anteriores
echo 🧹 Limpiando contenedores anteriores...
docker-compose down --volumes --remove-orphans

:: Construir e iniciar servicios
echo 🏗️  Construyendo e iniciando servicios...
docker-compose up -d --build

:: Esperar a que RabbitMQ esté listo
echo ⏳ Esperando que RabbitMQ esté listo...
timeout /t 30 /nobreak >nul

:: Verificar conectividad a la base de datos externa
echo 🔌 Verificando que los servicios estén funcionando...
docker-compose ps

:: Preguntar sobre migraciones
echo.
set /p migrate="¿Deseas ejecutar las migraciones de base de datos? (y/N): "
if /i "%migrate%"=="y" (
    echo 📊 Ejecutando migraciones de base de datos...
    
    echo 🔧 Aplicando migraciones de StockService...
    docker-compose exec stock-service dotnet ef database update --no-build
    if %errorlevel% equ 0 (
        echo ✅ Migraciones de StockService aplicadas correctamente
    ) else (
        echo ❌ Error al aplicar migraciones de StockService
        echo 💡 Puedes intentar ejecutarlas manualmente:
        echo    docker-compose exec stock-service dotnet ef database update
    )
    
    echo 🔧 Aplicando migraciones de PedidoService...
    docker-compose exec pedido-service dotnet ef database update --no-build
    if %errorlevel% equ 0 (
        echo ✅ Migraciones de PedidoService aplicadas correctamente
    ) else (
        echo ❌ Error al aplicar migraciones de PedidoService
        echo 💡 Puedes intentar ejecutarlas manualmente:
        echo    docker-compose exec pedido-service dotnet ef database update
    )
) else (
    echo ⏭️  Migraciones omitidas. Puedes ejecutarlas manualmente más tarde.
)

echo.
echo 🎉 ¡Orders Manager Solution está funcionando!
echo.
echo 📋 Servicios disponibles:
echo    🗄️  Base de datos externa: 186.137.180.64:1433 (uwu/manuelita1719)
echo    🐰 RabbitMQ Management:   http://localhost:15672 (admin/admin123)
echo    📦 Stock Service:         http://localhost:5001
echo    📋 Pedido Service:        http://localhost:5002
echo    📧 Notification Service:  http://localhost:5003
echo.
echo 🔧 Comandos útiles:
echo    Ver logs:                 docker-compose logs -f [service_name]
echo    Parar servicios:          docker-compose down
echo    Reiniciar servicio:       docker-compose restart [service_name]
echo    Ejecutar migraciones:     docker-compose exec [service] dotnet ef database update
echo.
echo 📖 Swagger disponible en:
echo    Stock Service:            http://localhost:5001/swagger
echo    Pedido Service:           http://localhost:5002/swagger
echo    Notification Service:     http://localhost:5003/swagger
echo.
echo ⚠️  Nota: Los servicios se conectan a la BD externa (186.137.180.64)
echo    Asegúrate de que la base de datos esté accesible desde Docker

pause