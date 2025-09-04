Esta es una prueba tecnica para NEXOCORP, creada por MATEO RODOLFO MUNGUIA GARCIA AGREDA.
Requerimientos tecnicos: se necesita tener .NET 7 y docker instalado en la computadora.
Para correr el proyecto, primero se necesita levantar la BD. Sobre la carpeta FarmacorpPost, 
ejecutar 'docker compose up -d' 
Luego de tener la BD contenerizada, correr los siguientes comandos:
- dotnet restore
- dotnet run --project Presentation
Luego de correr esos comandos, se puede apreciar en consola la subida de migraciones a la BD,
la creacion de un tipo de producto, la creacion de un producto, la asignacion de un codigo de barra,
la creacion y asignacion de una categoria, el registro de una venta.

Gran parte del codigo se encuentra con comentarios para una mejor comprension.