# Logística Envíos

Prueba técnica Full Stack: admisión, liquidación, facturación y consulta de envíos.

- **Backend:** .NET 10, arquitectura hexagonal, EF Core, SQL Server y JWT.
- **Frontend:** Angular 22, organizado por dominios, con Standalone Components y Signals.

## Credenciales de prueba

| Usuario | Contraseña | Rol |
|---|---|---|
| `operador` | `Operador2026*` | Operador |

El usuario se crea en el primer arranque. En la base de datos solo se guarda el hash de la contraseña.

## Ejecutar en local

Requisitos:

- SDK de .NET 10.0.402 o una versión posterior de 10.0
- Node.js 24.15 o posterior de la línea 24
- SQL Server LocalDB, u otra instancia de SQL Server

### 1. Backend

```powershell
cd backend
dotnet run --project src/LogisticaEnvios.Api
```

Al arrancar, la API crea la base `LogisticaEnvios`, aplica las migraciones e inserta los datos iniciales que falten. Queda en <http://localhost:5070/swagger>.

Para probar desde Swagger, ejecute `POST /api/auth/login`, copie el `token` y péguelo en **Authorize**.

Si no usa LocalDB, indique su conexión antes de arrancar:

```powershell
$env:ConnectionStrings__Logistica = "Server=localhost;Database=LogisticaEnvios;Trusted_Connection=True;TrustServerCertificate=True"
```

### 2. Frontend

En otra terminal:

```powershell
cd frontend
npm ci
npm start
```

Abra <http://localhost:4200>.

### 3. Pruebas

```powershell
cd backend
dotnet test

cd ../frontend
npm test -- --watch=false
```

| Proyecto | Pruebas | Qué cubre |
|---|---|---|
| `Domain.Tests` | 65 | Los tres ejemplos del enunciado, bordes de cada rango, bloqueos y validaciones |
| `Infrastructure.Tests` | 10 | Seeding sin sobrescritura, persistencia y consecutivo con ventas simultáneas |
| `Api.Tests` | 40 | JWT, códigos HTTP, ventas de extremo a extremo y cambio de tarifas en vivo |
| `frontend` | 73 | Cálculo, validaciones, control de teclado, sesión, interceptores y guards |

`Infrastructure.Tests` y `Api.Tests` crean bases temporales en LocalDB y las borran al terminar. Para usar otra instancia, defina `LOGISTICA_TEST_SERVIDOR` con su cadena de conexión, sin `Database`.

## Base de datos

### Crear el esquema con el script SQL

Si la aplicación no debe crear el esquema, use [`database/esquema.sql`](database/esquema.sql). Se genera a partir de las migraciones y puede ejecutarse varias veces.

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "CREATE DATABASE LogisticaEnvios"
sqlcmd -S "(localdb)\MSSQLLocalDB" -d LogisticaEnvios -b -i database/esquema.sql
```

El script solo crea las tablas. Los datos iniciales los inserta la API al arrancar, porque el hash de la contraseña se calcula en ese momento.

Para regenerarlo tras una migración nueva:

```powershell
cd backend
dotnet tool restore
dotnet ef migrations script --idempotent -p src/LogisticaEnvios.Infrastructure -s src/LogisticaEnvios.Infrastructure -o ../database/esquema.sql
```

### Cambiar tarifas en vivo

Las tarifas se leen de la base de datos en cada operación, así que un cambio se aplica sin recompilar ni reiniciar:

```sql
UPDATE ParametrosNegocio SET Valor = 50000 WHERE Codigo = 'TARIFA_BASE';
UPDATE RangosValorDeclarado SET Porcentaje = 2 WHERE Codigo = 'RANGO_1';
```

El formulario muestra las tarifas nuevas al volver a la ventana del navegador. Al reiniciar la API los cambios se conservan, porque el seeding solo inserta las claves que no existen.

| Código | Valor inicial |
|---|---|
| `TARIFA_BASE` | 45000 |
| `PESO_BASE_KG` | 5 |
| `VALOR_KG_ADICIONAL` | 2000 |
| `TOPE_VALOR_DECLARADO` | 1500000 |
| `LIMITE_VOLUMEN_M3` | 1.2 |
| `PORCENTAJE_IVA` | 19 |

Para subir `TOPE_VALOR_DECLARADO` por encima del último rango, amplíe antes la columna `Hasta` de `RANGO_5`. Si los rangos no cubren el tope, la API responde un error de configuración en vez de liquidar mal.

### Volver a empezar en la remesa 1000001

Este comando **borra la base con todas sus ventas**. Detenga la API antes de ejecutarlo; al arrancarla de nuevo, la base se crea desde cero.

```powershell
cd backend
dotnet tool restore
dotnet ef database drop -p src/LogisticaEnvios.Infrastructure -s src/LogisticaEnvios.Infrastructure
```

## Arquitectura

### Backend: hexagonal

```
Api ──────────────► Application ──────► Domain
(entrada HTTP)      (casos de uso       (reglas puras,
                     y puertos)          sin dependencias)
                        ▲
Infrastructure ─────────┘
(EF Core, JWT, hash)
```

| Proyecto | Contenido |
|---|---|
| `Domain` | `Tarifario`, `Envio`, `Persona`, `Paquete` y excepciones de negocio |
| `Application` | Casos de uso y puertos de entrada y salida |
| `Infrastructure` | Repositorios, consecutivo, migraciones, seeding y emisión del token |
| `Api` | Controllers, contratos, `IExceptionHandler`, autenticación y Swagger |

### Frontend: por dominios

```
src/app/
├── autenticacion/    sesión, login, guards e interceptor del token
├── envios/           registro, liquidación, documentos y reporte
├── compartido/       control de entradas, avisos, errores y decimales
└── plantilla/        encabezado y navegación
```

`autenticacion` y `envios` se dividen en `dominio`, `aplicacion`, `infraestructura` y `presentacion`. El dominio es TypeScript sin Angular y define los puertos que implementa la infraestructura.

### Decisiones principales

- **El dominio no conoce la base de datos.** `Tarifario` recibe los parámetros ya leídos y no tiene valores por defecto. Así se prueba sin infraestructura, y las tablas usan entidades propias, separadas de las del dominio.
- **El consecutivo es una fila, no un `IDENTITY` ni una `SEQUENCE`.** Se incrementa en la misma transacción que guarda la venta, por lo que una venta fallida no deja huecos. A cambio, las ventas simultáneas esperan su turno en esa fila.
- **Cada venta guarda sus porcentajes e importes.** Reimprimir una factura antigua da los mismos valores aunque las tarifas hayan cambiado.
- **El servidor no confía en el cliente.** El frontend calcula para informar; el dominio vuelve a validar y liquidar al vender. Si las tarifas cambiaron entre tanto, se avisa la diferencia al operador.
- **400 y 422 significan cosas distintas.** 400 es un dato mal formado, con el detalle por campo; 422 es un dato válido que incumple una regla de negocio, como el tope o el volumen.
- **Todos los endpoints exigen token por defecto,** salvo el login. La expiración es exacta, sin los cinco minutos de tolerancia habituales de .NET.
- **El token se guarda en `sessionStorage`** y desaparece al cerrar la pestaña. Un ataque XSS podría leerlo; una cookie `HttpOnly` lo evitaría, pero el enunciado pide el encabezado `Authorization: Bearer`.
- **El frontend calcula con decimales exactos.** `number` es binario y puede diferir en un centavo del `decimal` de .NET.
- **Signals:** `signal()` guarda lo que escribe el operador, `computed()` deriva errores, volumen y liquidación, y `effect()` queda para efectos secundarios, como guardar la sesión o cerrarla al vencer.

## Supuestos

El enunciado no define estos puntos:

- El kilo adicional se cobra en proporción: 5,5 kg pagan medio kilo adicional.
- El recargo y el IVA se redondean a centavos por separado; la mitad de un centavo sube.
- Se rechaza todo volumen mayor a 1,2 m³, no solo desde 1,21 m³.
- El valor declarado se expresa en pesos enteros.
- Formato de los documentos:

  | Tipo | Formato |
  |---|---|
  | CC | 5 a 10 dígitos |
  | CE | 6 a 10 dígitos |
  | NIT | 9 dígitos y dígito de verificación opcional |
  | Pasaporte | 5 a 15 letras o números |

- El teléfono tiene entre 7 y 10 dígitos.
- La dirección también admite punto (`.`) y coma (`,`), además de `#` y `-`.

## Limitaciones

- Un remitente con NIT también debe registrar nombre y apellido, porque el enunciado los exige y no contempla razón social.
- No se comprueba que el dígito de verificación del NIT sea correcto.
- La factura es un soporte de la venta, no una factura electrónica ante la DIAN.
- El seeding crea un solo usuario. El rol `Coordinador` está autorizado, pero no tiene usuario de prueba.
- La API migra la base al arrancar. Con varias instancias en producción conviene aplicar el script SQL antes del despliegue.

## Producción

La configuración de desarrollo no se usa fuera de `Development`. Defina estas variables de entorno:

| Variable | Uso |
|---|---|
| `ConnectionStrings__Logistica` | Conexión a SQL Server |
| `Jwt__Clave` | Clave de firma, de 32 caracteres como mínimo. Sin ella la API no arranca |
| `Cors__Origenes__0` | Origen del frontend, solo si está en otro dominio |

El seeding también crea el usuario de prueba en producción. No borre su fila, porque se volvería a crear en el siguiente arranque; quítele el rol:

```sql
UPDATE Usuarios SET Rol = 'Inactivo' WHERE NombreUsuario = 'operador';
```

Con un rol no autorizado, la API responde 403 a toda operación.

`npm run build` deja el frontend en `frontend/dist/frontend/browser`. La compilación de producción busca la API en `/api`, bajo el mismo dominio, y el servidor web debe devolver `index.html` en las rutas que no sean archivos.
