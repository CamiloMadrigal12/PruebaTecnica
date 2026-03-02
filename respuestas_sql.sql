/*
Consulta de Análisis:
*/


SELECT 
    p.Nombre AS NombreProducto,
    p.StockActual,
    c.Nombre AS NombreCategoria
FROM Productos p
INNER JOIN Categorias c 
    ON p.CategoriaId = c.Id
WHERE 
    c.Nombre = 'Hogar'
    AND p.Precio > 50000;

/*
Consulta de Agregación
*/

SELECT 
    c.Nombre AS NombreCategoria,
    AVG(p.Precio) AS PromedioPrecio
FROM Productos p
INNER JOIN Categorias c 
    ON p.CategoriaId = c.Id
GROUP BY c.Nombre;