# Calculadora de Figuras Geométricas

## Descripción
Aplicación de escritorio desarrollada en C# con Windows Forms para calcular el perímetro y área de figuras geométricas: rectángulo, círculo, cuadrado y triángulo.

## Características
- **Programación Orientada a Objetos**: Implementación con herencia y polimorfismo
- **Nomenclatura Estándar**: Todos los controles siguen convenciones de nomenclatura (btnArea, lblAltura, frmCirculo, etc.)
- **Validación de Entrada**: Solo acepta valores numéricos decimales
- **Manejo de Excepciones**: Validación completa de errores y mensajes informativos
- **Interfaz Visual**: Diseño moderno con colores distintivos para cada figura
- **Navegación Intuitiva**: Formulario principal con botones para acceder a cada figura

## Figuras Implementadas

### 1. Rectángulo
- **Datos requeridos**: Base y altura
- **Cálculos**: Área = base × altura, Perímetro = 2 × (base + altura)

### 2. Círculo
- **Datos requeridos**: Radio
- **Cálculos**: Área = π × r², Perímetro = 2 × π × r

### 3. Cuadrado
- **Datos requeridos**: Lado
- **Cálculos**: Área = lado², Perímetro = 4 × lado

### 4. Triángulo
- **Datos requeridos**: Base, altura y los tres lados
- **Cálculos**: Área = (base × altura) / 2, Perímetro = lado1 + lado2 + lado3
- **Validación**: Verifica que los lados puedan formar un triángulo válido

## Estructura del Proyecto

### Clases de Figuras
- `Figura.cs` - Clase base abstracta
- `Rectangulo.cs` - Implementación del rectángulo
- `Circulo.cs` - Implementación del círculo
- `Cuadrado.cs` - Implementación del cuadrado
- `Triangulo.cs` - Implementación del triángulo

### Formularios
- `frmPrincipal.cs` - Formulario principal con navegación
- `frmRectangulo.cs` - Formulario para cálculos de rectángulo
- `frmCirculo.cs` - Formulario para cálculos de círculo
- `frmCuadrado.cs` - Formulario para cálculos de cuadrado
- `frmTriangulo.cs` - Formulario para cálculos de triángulo

## Requisitos del Sistema
- .NET Framework 4.7.2 o superior
- Windows 7 o superior
- Visual Studio 2017 o superior (para desarrollo)

## Instrucciones de Compilación
1. Abrir el archivo `Figuras.csproj` en Visual Studio
2. Compilar la solución (Ctrl+Shift+B)
3. Ejecutar la aplicación (F5)

## Instrucciones de Uso
1. Ejecutar la aplicación
2. Seleccionar la figura geométrica deseada desde el formulario principal
3. Ingresar los valores requeridos en los campos de texto
4. Hacer clic en "Calcular" para obtener los resultados
5. Usar "Limpiar" para borrar los campos
6. Usar "Volver" para regresar al formulario principal

## Validaciones Implementadas
- **Campos vacíos**: Verifica que todos los campos requeridos estén completos
- **Valores numéricos**: Solo acepta números decimales válidos
- **Valores positivos**: Todos los valores deben ser mayores que cero
- **Triángulo válido**: Para triángulos, verifica que los lados puedan formar una figura válida

## Características Técnicas
- **Herencia**: Todas las figuras heredan de la clase base `Figura`
- **Polimorfismo**: Implementación de propiedades abstractas `Area` y `Perimetro`
- **Encapsulación**: Propiedades con validación automática
- **Manejo de errores**: Try-catch con mensajes específicos para cada tipo de error
- **Interfaz responsive**: Formularios con diseño adaptativo

## Colores de Interfaz
- **Rectángulo**: Azul claro
- **Círculo**: Verde claro
- **Cuadrado**: Amarillo claro
- **Triángulo**: Rojo claro
- **Botones de acción**: Colores distintivos para cada función

## Notas de Desarrollo
- El código está completamente documentado con comentarios XML
- Se siguen las mejores prácticas de programación en C#
- La interfaz es intuitiva y fácil de usar
- Los resultados se muestran con formato decimal de 2 posiciones
