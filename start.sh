#!/bin/bash

echo "🚀 Starting GED Application..."

# Check if Docker is running
if ! docker info > /dev/null 2>&1; then
    echo "❌ Docker is not running. Please start Docker first."
    exit 1
fi

# Build and start containers
echo "📦 Building and starting containers..."
docker-compose up --build -d

# Wait for services to be ready
echo "⏳ Waiting for services to start..."
sleep 10

# Check service status
echo "✅ Checking service status..."
docker-compose ps

echo ""
echo "🎉 GED Application is ready!"
echo ""
echo "📍 Access points:"
echo "   - Frontend: http://localhost:4200"
echo "   - Backend API: http://localhost:8080"
echo "   - Swagger: http://localhost:8080/swagger"
echo "   - MySQL: localhost:3306"
echo ""
echo "👤 Default credentials:"
echo "   - Username: admin"
echo "   - Password: Admin123!"
echo ""
echo "📝 To view logs: docker-compose logs -f"
echo "🛑 To stop: docker-compose down"
