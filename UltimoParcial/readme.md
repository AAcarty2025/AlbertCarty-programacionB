
# Sistema de Reservas de Habitaciones

## Datos del estudiante

- **Nombre:** Albert Alexander Carty
- **Matrícula:** 2025-2788

## Descripción

Aplicación de escritorio desarrollada con Windows Forms y .NET 10 para registrar y calcular reservas de habitaciones de un hotel.

El sistema permite introducir los datos del huésped, seleccionar el tipo de habitación, indicar la habitación y la cantidad de noches. Luego valida la información, calcula el importe, aplica los descuentos correspondientes y suma el ITBIS para obtener el total de la reserva.

## Tecnologías utilizadas

- C#
- .NET 10
- Windows Forms
- Visual Studio

## Datos de entrada

El sistema recibe los siguientes datos:

- **Nombre del huésped:** nombre y apellido del cliente.
- **Teléfono:** número telefónico de 10 dígitos; también puede utilizar guiones.
- **Número de habitación:** número entre 101 y 120.
- **Tipo de habitación:**
  - Sencilla
  - Doble
  - Suite
- **Cantidad de noches:** número entero entre 1 y 30.

## Proceso

1. El usuario introduce los datos del huésped.
2. El sistema valida que los campos obligatorios tengan información válida.
3. Se verifica que el número de habitación esté entre 101 y 120.
4. Se valida que la cantidad de noches esté entre 1 y 30.
5. Se obtiene la tarifa según el tipo de habitación seleccionado:
   - Habitación sencilla: RD$2,000.00 por noche.
   - Habitación doble: RD$3,200.00 por noche.
   - Suite: RD$5,500.00 por noche.
6. Si la reserva tiene 5 noches o más, se aplica un descuento del 10% al importe.
7. Si la estadía supera las 15 noches, el sistema solicita autorización antes de continuar.
8. El sistema calcula el ITBIS del 18%.
9. Se calcula el total de la reserva sumando el importe y el ITBIS.
10. Se actualizan los contadores de reservas e ingresos acumulados.
11. Los valores monetarios se muestran en pesos dominicanos (`RD$`).

## Datos de salida

Al registrar una reserva, el sistema muestra:

- Importe de la reserva.
- Monto del ITBIS.
- Total a pagar.
- Cantidad de reservas registradas.
- Ingresos acumulados.
- Mensaje de confirmación con el número de habitación y el total.

También se muestran mensajes de validación cuando los datos introducidos son incorrectos.

## Botones principales

- **Registrar:** valida los datos, calcula la reserva y muestra los resultados.
- **Nueva reserva:** limpia los campos para permitir el registro de otra reserva.
- **Salir:** solicita confirmación antes de cerrar la aplicación.

## Capturas de pantalla

Añade aquí las capturas de pantalla de la aplicación:

### Pantalla principal

<!-- Agregar captura de la pantalla principal aquí -->

### Registro de una reserva

<!-- Agregar captura del formulario completado aquí -->

### Resultado de la reserva

<!-- Agregar captura con el importe, ITBIS y total aquí -->

### Mensajes de validación

<!-- Agregar captura de los mensajes de validación aquí -->

## Resultado esperado

La aplicación debe permitir registrar reservas correctamente, validar los datos de entrada y mostrar los cálculos en pesos dominicanos con el formato `RD$`.
