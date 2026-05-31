# TestSaver API

## 📌 Descripción

API REST para almacenar y consultar resultados de tests automatizados.
Permite registrar ejecuciones de tests (nombre, suite, estado, duración, etc.) y consultarlas, con opción de filtrado por estado.

---

## 🚀 Cómo correr el proyecto

### Requisitos

- .NET 8 SDK
- Visual Studio o VS Code

### Pasos

#### Ejecutar la API

1. Abrir la carpeta 'TestSaver' en Visual Studio

2. Seleccionar la opción 'Cambiar entre soolcuioones y vistas disponibles'

3. Seleccionar TestSaver.API.slnx

4. Verificar que el proyecto de inicio sea TestSaver.API y ejecutar la solución

5. Acceder a Swagger:

```
https://localhost:<puerto>/swagger
```

#### Visualizar las pruebas automatizadas

1. Abrir Visual Studio

2. Seleccionar en el menú de VS 'Prueba'

3. Seleccionar 'Explorador de Pruebas'

---

## 📡 Endpoints

### POST /api/testresults

Guarda un resultado de test.

Ejemplo:

```json
{
  "testName": "LoginTest",
  "suiteName": "AuthSuite",
  "status": "Passed",
  "durationMs": 120,
  "executedAt": "2026-04-28T12:00:00"
}
```

---

### GET /api/testresults

Devuelve todos los resultados.

### GET /api/testresults?status=Failed

Filtra resultados por estado (`Passed`, `Failed`, `Skipped`).

---

## 🧪 Tests

El proyecto incluye tests automatizados usando xUnit:

- Validación de request inválida (falta de campos obligatorios)
- Flujo correcto (guardar y recuperar resultados)

Para ejecutar los tests:

- Desde Visual Studio → Test Explorer → Run All
- O desde terminal:

```bash
dotnet test
```

---

## 🧠 Decisiones tomadas

- Se utilizó ASP.NET Core Web API por ser el estándar para construir APIs REST en .NET.
- Se usaron Data Annotations para validaciones básicas de los modelos.
- La lógica de almacenamiento se implementó en memoria para simplificar la solución.
- Se separaron los tests en un proyecto independiente para mantener aislamiento.

---

## 🔧 Mejoras futuras

Si tuviera más tiempo, agregaría:

- Persistencia en base de datos (ej: Entity Framework)
- Logging estructurado
- Manejo global de errores
- Más filtros en consultas (por fecha, suite, duración)
- Autenticación y autorización (por ejemplo JWT) para proteger los endpoints
- Middleware de seguridad básico (validación de requests, manejo de errores, logging)

---

## 🤖 Diseño: análisis de resultados con IA

¿Cómo diseñaría la funcionalidad?

Permitiría seleccionar un conjunto de resultados de tests (por ejemplo mediante filtros o selección manual) y enviarlos como un lote para análisis.

El sistema tomaría ese lote y lo enviaría a una API de IA junto con un prompt bien definido que indique:

el rol de la IA (analista de calidad de software)
qué debe analizar (patrones de fallos, recurrencias, tiempos, etc.)
el formato esperado de respuesta (estructurado)

## 📡 Endpoint propuesto

POST /api/testresults/analyze

Este endpoint recibiría los criterios de selección o directamente los IDs de los tests a analizar.

## 📦 ¿Qué le mandaría a la IA?

No enviaría todos los datos crudos, sino una versión simplificada para optimizar:

nombre del test
cantidad de ejecuciones
cantidad de fallos
últimos errores
duración promedio

También incluiría un prompt que indique a la IA su rol, cuáles son sus tareas a detalle y la estructura de la respuesta esperada.

## ⏳ ¿Qué haría si la IA tarda mucho?

No tengo claro las buenas prácticas, pero definitivamente no haría la llamada de forma sincrónica. El endpoint recibiría la solicitud de análisis, devolvería una respuesta inmediata (por ejemplo un 202 Accepted) y procesaría el análisis en segundo plano

## ⚠️ ¿Qué haría si la IA devuelve algo inesperado?

Validaría el formato de la respuesta en relación al promt
Si no cumple lo esperado, devolvería un resultado de error (ej: “no se pudo analizar correctamente”)
Implementaría reintentos
Loguearía la respuesta para análisis posterior

---

## Notas

Utilicé ChatGPT para generar parte del códigoo y la documentación, en esta última hora aprendí a usar xUnit.
Encontré desafiante escribir tests sin conocer la herramienta, pero logré entender lo básico y escribir algunos casos de prueba.
También fue interesante diseñar la funcionalidad de análisis con IA, ya que no es algo que suela implementar.

Muchas gracias por la oportunidad!
