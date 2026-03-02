Prueba Técnica – Auxiliar de Desarrollo

Este proyecto corresponde a la prueba técnica para el cargo de Auxiliar de Desarrollo.
La solución está dividida en Backend (.NET) y Frontend (Angular). También se incluye un archivo con las consultas SQL solicitadas.

-Tecnologías utilizadas
.NET 9 Web API
Entity Framework Core
SQL Server
Angular

-Estructura del proyecto
La carpeta principal contiene:

fastStore.Api → Proyecto backend en .NET
fastStore.Web → Proyecto frontend en Angular
respuestas_sql.sql → Consultas SQL solicitadas
README.md

-Configuración de la base de datos

--Crear una base de datos en SQL Server .

Ir al archivo fastStore.Api/appsettings.json.
Modificar el Connection String con los datos locales.

-Ejemplo:
"ConnectionStrings": {
"DefaultConnection": "Server=localhost;Database=FastStoreDB;Trusted_Connection=True;TrustServerCertificate=True;"
}

-Ejecutar el backend

--Ubicarse en la carpeta fastStore.Api y ejecutar:

dotnet restore
dotnet ef database update
dotnet run

La API se iniciará y se podrá probar desde Swagger.

-Ejecutar el frontend

--Ubicarse en la carpeta fastStore.Web y ejecutar:

npm install
ng serve

Luego abrir en el navegador:
http://localhost:4200

Funcionalidades implementadas

Visualización del inventario en una tabla.
Indicador visual cuando el stock está por debajo del mínimo.
Buscador por nombre de producto.
Botón para reponer productos.

Al reponer, se llama al endpoint POST del backend, se actualiza el stock en la base de datos y se recarga la tabla.

-Persistencia

Los datos se almacenan en SQL Server usando Entity Framework.
Las reposiciones modifican el stock del producto y se guardan correctamente en la base de datos.

-Archivo SQL

El archivo respuestas_sql.sql contiene:

Consulta para obtener productos de la categoría 'Hogar' con precio mayor a 50.000.
Consulta para obtener el promedio de precios por categoría.