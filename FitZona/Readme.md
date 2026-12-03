# FITZONA – Sistema de Inscripción de Gimnasio

## Información académica

- **Estudiante:** Albert Carty
- **Matrícula:** 2025-2788
- **Asignatura:** Programación Básica
- **Profesor:** Gamalier Reyes del Carmen
- **Proyecto:** Sistema de Inscripción Mensual – FitZona
- **Lenguaje:** C#
- **Entorno de desarrollo:** Visual Studio
- **Tecnología:** Windows Forms

---

## 1. Descripción del proyecto

FitZona es una aplicación de escritorio desarrollada en C# utilizando Windows Forms. Su propósito es facilitar el proceso de inscripción mensual de clientes en un gimnasio.

El sistema permite registrar los datos personales del cliente, seleccionar un plan de membresía, agregar servicios adicionales y elegir una forma de pago. Finalmente, calcula automáticamente el subtotal, los descuentos, los recargos y el total que debe pagar el cliente.

La interfaz utiliza controles agrupados mediante Panel y GroupBox para organizar la información y facilitar su utilización.

## 2. Entradas del sistema

El programa recibe los siguientes datos:

- Nombre completo del cliente.
- Número de teléfono.
- Edad del cliente (entre 14 y 80 años).
- Plan de membresía seleccionado.
- Servicios adicionales.
- Forma de pago.

### Planes disponibles

| Plan | Precio mensual |
|---|---:|
| Básico | RD$ 1,200.00 |
| Estándar | RD$ 1,800.00 |
| Premium | RD$ 2,500.00 |

### Servicios adicionales

| Servicio | Precio |
|---|---:|
| Entrenador personal | RD$ 1,000.00 |
| Casillero | RD$ 300.00 |
| Clases de spinning | RD$ 500.00 |

### Formas de pago

| Forma de pago | Condición |
|---|---|
| Efectivo | 5% de descuento |
| Tarjeta | 3% de recargo |
| Transferencia | Sin descuento ni recargo |

## 3. Procesos del sistema

El programa realiza los siguientes procesos:

1. Valida que el cliente introduzca su nombre y teléfono.
2. Verifica que se haya seleccionado un plan de membresía.
3. Comprueba que se haya seleccionado una forma de pago.
4. Habilita los servicios adicionales cuando se selecciona un plan.
5. Suma el precio del plan y los servicios seleccionados.
6. Calcula el descuento o recargo según la forma de pago.
7. Calcula el total final que debe pagar el cliente.
8. Presenta el resumen de pago en pantalla.

### Fórmulas utilizadas

**Subtotal:**

Subtotal = Precio del plan + Servicios adicionales

**Total a pagar:**

Total = Subtotal - Descuento + Recargo

## 4. Salidas del sistema

El sistema presenta un resumen con los siguientes resultados:

- Subtotal.
- Descuento aplicado.
- Recargo aplicado.
- Total a pagar.

Los importes se muestran en pesos dominicanos (RD$) con dos posiciones decimales.

## 5. Validaciones

La aplicación utiliza el control ErrorProvider para indicar los campos que necesitan corrección.

Entre las validaciones realizadas se encuentran:

- Nombre obligatorio.
- Teléfono obligatorio.
- Selección obligatoria de un plan.
- Selección obligatoria de una forma de pago.

También permite limpiar los datos del formulario y confirmar la salida del programa.

## 6. Controles utilizados

- Panel.
- GroupBox.
- Label.
- TextBox.
- NumericUpDown.
- RadioButton.
- CheckBox.
- Button.
- ErrorProvider.

## 7. Capturas de pantalla

### Formulario inicial
![Formulario inicial](capturas/Inicial.jfif)

### Validación de datos
![Validación con ErrorProvider](capturas/Validacion.jfif)

### Resultado del cálculo
![Resumen de pago](capturas/Calculado.jfif)

## 8. Conclusión

El desarrollo de FitZona permitió aplicar los conocimientos adquiridos en Programación Básica, especialmente el uso de Windows Forms, controles de interfaz gráfica, eventos, estructuras condicionales, validaciones y operaciones matemáticas.

El proyecto demuestra cómo desarrollar una aplicación de escritorio que permite organizar y automatizar el proceso de inscripción mensual de un gimnasio.
