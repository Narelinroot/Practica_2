# UNIVERSIDAD CENTRAL DEL ESTE (UCE)

## Práctica – Programación Básica

Estudiante: Narelin Vittini

Matrícula: 2025-2618

Maestro: Gamalier Reyes del Carmen

Asignatura: Programación Básica

Lenguaje: C#

Entorno de desarrollo: Visual Studio

Tipo de proyecto: Windows Forms (.NET)

## Descripción
Este proyecto consiste en desarrollar una aplicación de escritorio para el gimnasio FitZona, que permite registrar los datos de los clientes,

seleccionar un plan de inscripción, agregar servicios adicionales y calcular el monto mensual que deben pagar según la forma de pago elegida.


## Elementos utilizados

Panel: para organizar el encabezado, el resumen de pago y los botones.

GroupBox: para agrupar los datos del cliente, los planes, los servicios y las formas de pago.

TextBox: para introducir el nombre y el teléfono.

NumericUpDown: para seleccionar la edad entre 14 y 80 años.

RadioButton: para seleccionar un plan y una forma de pago.

CheckBox: para seleccionar los servicios adicionales.

Label: para mostrar los resultados del cálculo.

Button: para calcular, limpiar y salir del programa.

MessageBox: para mostrar mensajes de validación y confirmación.

## Funcionalidades

Registrar el nombre, teléfono y edad del cliente.

Seleccionar uno de los tres planes disponibles.

Elegir uno o varios servicios adicionales.

Seleccionar la forma de pago.

Calcular el subtotal, descuento, recargo y total a pagar.

Validar que se hayan completado los datos obligatorios.

Mostrar el resumen de pago después de realizar un cálculo válido.

Limpiar los campos y restablecer el formulario.

Solicitar confirmación antes de salir del programa.


## ¿Qué hará el programa?

El programa permitirá registrar clientes del gimnasio, seleccionar su plan de inscripción y los servicios adicionales que deseen contratar. 

También permitirá elegir la forma de pago y calcular automáticamente el monto mensual correspondiente.

## Datos de entrada

Nombre del cliente.

Número de teléfono.

Edad.

### Plan de inscripción:

Básico: RD$ 1,200.

Estándar: RD$ 1,800.

Premium: RD$ 2,500.

### Servicios adicionales:

Entrenador personal: RD$ 1,000.

Casillero: RD$ 300.

Clases de spinning: RD$ 500.

### Forma de pago:

Efectivo.

Tarjeta.

Transferencia.

## Proceso

Capturar los datos personales del cliente.

Verificar que el nombre y el teléfono no estén vacíos y que se haya seleccionado un plan y una forma de pago.

Obtener el precio del plan seleccionado.

Sumar los precios de los servicios adicionales seleccionados.

Calcular el subtotal.

Aplicar un descuento del 5 % si el pago es en efectivo.

Aplicar un recargo del 3 % si el pago es con tarjeta.

No aplicar cambios al monto si el pago es por transferencia.

Calcular el total a pagar restando el descuento y sumando el recargo.

## Salida

Subtotal.

Descuento.

Recargo.

Total a pagar.

## Evidencias del funcionamiento del sistema

### 1. Pantalla Inicial

![Pantalla Inicial](Inicial.png)

### 2. Pantalla Funcional

![Pantalla Funcional](Funcional.png)

### 3. Validacion

![Validaciones](Validacion.png)

 UNIVERSIDAD CENTRAL DEL ESTE (UCE)
 PROGRAMACION BASICA (C#)
