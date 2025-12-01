#APISTATUSCREDIT
API desarrollada en .NET 8, con Entity Framework Core, JWT Authentication, y arquitectura con capas de servicio.  
Sirve como backend para la gestión y seguimiento de solicitudes de crédito, respuestas de financieras y notificaciones automáticas.

#Tecnologia Usada
- .NET 8 Web API (SDK 8.x requerido)
- Entity Framework Core 8
- SQL Server 
- JWT Bearer Authentication
- Swagger UI
- AutoMapper
- Logging estructurado
- Arquitectura por capas (Controllers , Services , Repository / DbContext → Database)


#Funcionalidades principales

#Autenticación
- Registro de usuarios (POST) (`/api/auth/register`)
- Login con JWT (POST) (`/api/auth/login`)
- Contraseñas encriptadas y Protección de endpoints

#Gestión de Créditos
- Recepción de respuesta de financieras (POST) /api/creditos/respuesta
- Consulta de estado de solicitud (GET) (`GET /api/creditos/respuesta/{numeroSolicitud}`)
- Validaciones por estado (APROBADO, NEGADO, CONDICIONADO, EN_PROCESO)
- Parámetro de reintento configurable por financiera

#Notificaciones
- Guardadas en tabla `notificacion`
- Registradas en log
- Incluidas en la respuesta detallada del crédito

**Pasos para ejecutar proyecto**

1. Ejecutar SCRIPT de BASE DE DATOS
	-CREATE DATABASE BDCredito;
	
	-**Ejecutar Script/BaseBDCredito.sql**
	**Tomando encuenta que este Script crea la Base de Datos y existen ejemplos de como se crea datos de dichas tabla se encuentra en elñ comentario que dice Datos de Prueba**
	
 **IMPORTANTE**
   -Si quieres ver solo el script de las tablas estan aparte NotificacionAsesor y RespuestaCreditoFinanciera

2. Ajustar cadena de conexión en `appsettings.json` si corresponde.
3. Ejecutar
	dotnet restore
	dotnet run
4. Registar un usuario si lo desea en: POST /api/auth/register - Si no desea en elñ script ya se encuentra este usuario creado
json
	{
		"userName": "admin",
		"password": "Admin123",
		"rol": "Administrador"
	}

6. Realizar el Login en: POST /api/auth/login` - La respuesta incluye un token que se caduca en 60 min
json
{
	"userName": "admin",
	"password": "Admin123"
}
7. Para el uso de las apis de credito se debe usar siempre : 
Authorization: Bearer {token}

8. Para el Insertar la respuesta del credito se usa: POST /api/creditos/respuesta
{
  "numeroSolicitud": "SOL-2025-001245",
  "estado": "APROBADO",
  "montoAprobado": 14500,
  "tasa": 15.6,
  "observacion": "",
  "fechaRespuesta": "2025-07-10T10:25:00"
}
9. Para consultar el estado de la solicitid:  GET /api/creditos/respuesta/{numeroSolicitud}

