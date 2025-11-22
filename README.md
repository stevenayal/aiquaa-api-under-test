# Aiquaa API Under Test - Mitos y Leyendas del Paraguay

Este proyecto implementa una API REST completa basada en el dominio de **Mitos y Leyendas del Paraguay**, diseñada específicamente como base para pruebas funcionales y de rendimiento (QA).

## 🎯 Objetivo
Proveer una API realista con buenas prácticas, documentación y monitoreo para practicar:
- Pruebas Funcionales (Postman)
- Pruebas de Rendimiento (JMeter, k6, etc.)
- Monitoreo y Observabilidad (Prometheus + Grafana)

## 🛠 Stack Tecnológico
- **.NET 8** (Minimal API)
- **Entity Framework Core**
- **PostgreSQL** (Base de datos)
- **Docker & Docker Compose**
- **Prometheus & Grafana** (Monitoreo)
- **Swagger/OpenAPI** (Documentación)

## 🚀 Cómo Ejecutar (Docker)
La forma más fácil de levantar todo el entorno es usando Docker Compose.

1. Asegúrate de tener Docker Desktop corriendo.
2. Ejecuta en la raíz del proyecto:
   ```bash
   docker-compose up -d --build
   ```
3. Espera unos segundos a que inicien los servicios.

### URLs Importantes
- **API**: [http://localhost:5000](http://localhost:5000)
- **Swagger UI**: [http://localhost:5000/swagger](http://localhost:5000/swagger)
- **Prometheus**: [http://localhost:9090](http://localhost:9090)
- **Grafana**: [http://localhost:3000](http://localhost:3000) (Login: `admin` / `admin`)

## 🧪 Pruebas

### Postman
En la carpeta `tests/postman/` encontrarás:
- `aiquaa-myths-api.postman_collection.json`: Colección con ejemplos de requests.
- `aiquaa-myths-local.postman_environment.json`: Entorno configurado para localhost.

**Instrucciones:**
1. Importa ambos archivos en Postman.
2. Selecciona el entorno "Aiquaa Local".
3. Ejecuta los requests o corre la colección completa con "Run Collection".

### JMeter (Performance)
En la carpeta `tests/performance/` encontrarás:
- `aiquaa-myths-api.jmx`: Plan de pruebas básico.
- `data/myths.csv`: Archivo de datos para parametrización.

**Instrucciones:**
1. Abre JMeter.
2. Carga el archivo `.jmx`.
3. Ajusta el "Thread Group" según la carga deseada.
4. Ejecuta la prueba y observa los resultados.

## 📊 Monitoreo
El proyecto incluye un stack de observabilidad preconfigurado.
- **Prometheus** recolecta métricas de la API (`/metrics`).
- **Grafana** visualiza estas métricas en un dashboard pre-cargado.

Para ver el dashboard:
1. Ve a [http://localhost:3000](http://localhost:3000).
2. Loguéate con `admin` / `admin` (te pedirá cambiar la password, puedes saltarlo).
3. Ve a **Dashboards** -> **Aiquaa Myths API Dashboard**.
4. Verás gráficos de Requests/seg, Latencia y Errores en tiempo real.

## 📂 Estructura del Proyecto
- `src/`
  - `Aiquaa.Api`: Endpoints y configuración.
  - `Aiquaa.Application`: DTOs y Validaciones.
  - `Aiquaa.Domain`: Entidades y Enums.
  - `Aiquaa.Infrastructure`: Acceso a datos y Seeding.
- `tests/`: Assets para pruebas (Postman, JMeter).
- `monitoring/`: Configuración de Prometheus y Grafana.
- `docker-compose.yml`: Orquestación de contenedores.

---
**AIQUAA Labs** - *Advanced Agentic Coding*
