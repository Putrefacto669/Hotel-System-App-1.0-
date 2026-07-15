# RoomDesk - Sistema de Gestion Hotelera

Sistema de gestion hotelera desarrollado en **C# Windows Forms** (.NET 8) con persistencia local en archivos JSON.

## Caracteristicas

### Login
- Acceso con usuario `admin` y contrasena `1234`
- Interfaz moderna con tema dark
- Animacion de shake en errores de credenciales

### Dashboard
- Tarjetas de estadisticas en tiempo real
- Total de habitaciones, disponibles, ocupadas y reservadas
- Total de huespedes y reservaciones activas
- Ingresos totales del hotel
- Tabla de reservaciones recientes

### CRUD Habitaciones
- Crear, editar y eliminar habitaciones
- Campos: numero, tipo (Individual/Doble/Suite/Familiar/Presidencial), precio por noche, estado, piso, capacidad, descripcion
- Estados: Disponible, Ocupada, Reservada, Mantenimiento

### CRUD Huespedes
- Crear, editar y eliminar huespedes
- Campos: nombre, apellido, documento, telefono, email, direccion, fecha de registro

### CRUD Reservaciones
- Crear, editar y eliminar reservaciones
- Seleccion de huesped y habitacion disponible
- Calculo automatico del total (noches x precio)
- Completar reservacion (libera habitacion)
- Cancelar reservacion (libera habitacion)
- Campo de notas

### Reportes
- Ocupacion por tipo de habitacion
- Reservaciones por estado con ingresos
- Huespedes mas frecuentes

## Persistencia
Todos los datos se guardan localmente en archivos JSON dentro de la carpeta `Data/`:
- `usuarios.json` - Usuarios del sistema
- `habitaciones.json` - Catalogo de habitaciones
- `huespedes.json` - Registro de huespedes
- `reservaciones.json` - Reservaciones del hotel

## Ejecucion

```bash
cd RoomDesk
dotnet run
```

O abre `RoomDesk.csproj` en Visual Studio y presiona **F5**.

## Requisitos
- .NET 8 SDK
- Windows (Windows Forms)

## Estructura del Proyecto

```
RoomDesk/
  RoomDesk.csproj
  Program.cs
  Models/
    Usuario.cs
    Habitacion.cs
    Huesped.cs
    Reservacion.cs
  Services/
    JsonService.cs
  Forms/
    LoginForm.cs
    MainForm.cs
```

## Tecnologias
- C# / .NET 8
- Windows Forms
- System.Text.Json (serializacion JSON)
