# Code Challenge — Ingematica

Ejercicios técnicos resueltos por **Andrés Montes** para un proceso de selección en Ingematica (junio 2026).

## 1. IngematicaAppTest — WinForms (.NET Framework, C#)

Ingematica entregó una solución base en capas (**Model → Business → Service → UI**) con los combos de localidades y tipos de transporte. La consigna fue continuarla y agregar el cálculo de demora de un envío.

**Lo que agregué:**

- `TipoViajeModel.cs`: enum `TipoViaje` (Ruta / Autopista).
- `CalculoBusiness` y `CalculoService`:
  - `CalcularTotalDias`: días de demora de la localidad × coeficiente del transporte × coeficiente del tipo de viaje (autopista 1,1).
  - `CalcularFechaLlegada`: suma los días (redondeando hacia arriba) y, si la llegada cae sábado o domingo, la pasa al lunes.
- `FrmTest`:
  - Botones **Calcular** y **Limpiar**.
  - Resultado en verde, o en rojo si la demora supera 4 días.
  - La fecha inicial no permite días pasados y salta los fines de semana.
  - **Historial** de los últimos 20 cálculos.
- Corrección de los `ValueMember` de los combos (`IdTipoTransporte` / `IdLocalidad`).

**Ejecutar:** abrir `IngematicaAppTest 3/IngematicaAppTest/IngematicaAppTest.sln` en Visual Studio y ejecutar el proyecto `IngematicaAppTest`.

## 2. WebAppCV — Web Application (ASP.NET, .NET Framework 4.8)

Consigna: una página HTML con mi currículum que incluya foto, al menos un enlace a redes sociales y un formulario de contacto, hecha en Visual Studio con la plantilla Web Application.

- `WebAppCV-AndresMontes/WebApp-CV/WebApplication1/index.html`: CV con foto, links a LinkedIn, GitHub y Portfolio, y un formulario de contacto (Formspree).

**Ejecutar:** abrir `WebAppCV-AndresMontes/WebApp-CV/WebApp-CV.sln`, restaurar los paquetes NuGet y ejecutar con IIS Express.
