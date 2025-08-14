#!/bin/bash

# Script para levantar la solución completa
echo "🚀 Iniciando Orders Manager Solution..."

# Función para verificar si un servicio está listo
wait_for_service() {
    local service_name=$1
    local max_attempts=30
    local attempt=1
    
    echo "⏳ Esperando que $service_name esté listo..."
    
    while [ $attempt -le $max_attempts ]; do
        if docker-compose ps $service_name | grep -q "Up"; then
            echo "✅ $service_name está listo!"
            return 0
        fi
        echo "   Intento $attempt/$max_attempts - Esperando..."
        sleep 10
        ((attempt++))
    done
    
    echo "❌ $service_name no respondió después de $max_attempts intentos"
    return 1
}

# Función para verificar conectividad a la base de datos externa
check_database_connectivity() {
    echo "🔌 Verificando conectividad a la base de datos externa (186.137.180.64)..."
    
    # Intentar conexión usando un contenedor temporal con sqlcmd
    docker run --rm --network orders-network mcr.microsoft.com/mssql-tools \
        /opt/mssql-tools/bin/sqlcmd -S 186.137.180.64 -U uwu -P manuelita1719 -Q "SELECT 1" -l 10
    
    if [ $? -eq 0 ]; then
        echo "✅ Conectividad a la base de datos externa verificada"
        return 0
    else
        echo "⚠️  No se pudo verificar la conectividad a la BD externa"
        echo "   Los servicios intentarán conectarse directamente"
        echo "   Asegúrate de que la BD esté accesible desde Docker"
        return 1
    fi
}

# Función para ejecutar migraciones
run_migrations() {
    echo "📊 Ejecutando migraciones de base de datos..."
    
    # Migración de StockService
    echo "🔧 Aplicando migraciones de StockService..."
    docker-compose exec stock-service dotnet ef database update --no-build
    
    if [ $? -eq 0 ]; then
        echo "✅ Migraciones de StockService aplicadas correctamente"
    else
        echo "❌ Error al aplicar migraciones de StockService"
        echo "💡 Puedes intentar ejecutarlas manualmente:"
        echo "   docker-compose exec stock-service dotnet ef database update"
        return 1
    fi
    
    # Migración de PedidoService
    echo "🔧 Aplicando migraciones de PedidoService..."
    docker-compose exec pedido-service dotnet ef database update --no-build
    
    if [ $? -eq 0 ]; then
        echo "✅ Migraciones de PedidoService aplicadas correctamente"
    else
        echo "❌ Error al aplicar migraciones de PedidoService"
        echo "💡 Puedes intentar ejecutarlas manualmente:"
        echo "   docker-compose exec pedido-service dotnet ef database update"
        return 1
    fi
}

# Verificar si Docker está funcionando
if ! docker --version &> /dev/null; then
    echo "❌ Docker no está instalado o no está funcionando"
    exit 1
fi

if ! docker-compose --version &> /dev/null; then
    echo "❌ Docker Compose no está instalado o no está funcionando"
    exit 1
fi

# Limpiar contenedores anteriores si existen
echo "🧹 Limpiando contenedores anteriores..."
docker-compose down --volumes --remove-orphans

# Construir e iniciar servicios
echo "🏗️  Construyendo e iniciando servicios..."
docker-compose up -d --build

# Esperar a que RabbitMQ esté listo
wait_for_service "rabbitmq"

# Verificar conectividad a la base de datos (opcional)
check_database_connectivity

# Esperar a que los servicios de aplicación estén funcionando
echo "⏳ Esperando que los servicios de aplicación estén listos..."
sleep 30

# Verificar que los servicios respondan
echo "🔍 Verificando que los servicios respondan..."
for service in stock-service pedido-service notification-service; do
    if docker-compose ps $service | grep -q "Up"; then
        echo "✅ $service está funcionando"
    else
        echo "⚠️  $service no está respondiendo correctamente"
        echo "   Revisa los logs con: docker-compose logs $service"
    fi
done

# Ejecutar migraciones
echo ""
read -p "¿Deseas ejecutar las migraciones de base de datos ahora? (y/N): " -n 1 -r
echo
if [[ $REPLY =~ ^[Yy]$ ]]; then
    run_migrations
else
    echo "⏭️  Migraciones omitidas. Puedes ejecutarlas manualmente más tarde."
fi

echo ""
echo "🎉 ¡Orders Manager Solution está funcionando!"
echo ""
echo "📋 Servicios disponibles:"
echo "   🗄️  Base de datos externa: 186.137.180.64:1433 (uwu/manuelita1719)"
echo "   🐰 RabbitMQ Management:   http://localhost:15672 (admin/admin123)"
echo "   📦 Stock Service:         http://localhost:5001"
echo "   📋 Pedido Service:        http://localhost:5002"
echo "   📧 Notification Service:  http://localhost:5003"
echo ""
echo "🔧 Comandos útiles:"
echo "   Ver logs:                 docker-compose logs -f [service_name]"
echo "   Parar servicios:          docker-compose down"
echo "   Reiniciar servicio:       docker-compose restart [service_name]"
echo "   Ejecutar migraciones:     docker-compose exec [service] dotnet ef database update"
echo ""
echo "📖 Swagger disponible en:"
echo "   Stock Service:            http://localhost:5001/swagger"
echo "   Pedido Service:           http://localhost:5002/swagger"
echo "   Notification Service:     http://localhost:5003/swagger"
echo ""
echo "⚠️  Nota: Los servicios se conectan a la BD externa (186.137.180.64)"
echo "   Asegúrate de que la base de datos esté accesible desde Docker"