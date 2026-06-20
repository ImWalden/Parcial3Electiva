# Parcial Final — Electiva de Profundización I
**Docente:** Jose Torres Vanstrahlen  
**Enfoque:** Windows Forms · POO · Colecciones en Memoria

---

## Descripción
Aplicación de escritorio desarrollada en **C# / .NET 8 (Windows Forms)** que gestiona el registro y visualización de usuarios aplicando los principios de Programación Orientada a Objetos.

---

## Estructura del proyecto

```
Parcial3Electiva/
├── Parcial3Electiva.csproj   → Configuración del proyecto (.NET 8 WinForms)
├── Program.cs                → Punto de entrada (Main)
├── Usuario.cs                → Clase modelo con propiedades encapsuladas (Fase 1)
├── FormPrincipal.cs          → Lógica del formulario: validaciones y almacenamiento (Fases 3 y 4)
└── FormPrincipal.Designer.cs → Diseño de la interfaz gráfica (Fase 2)
```

---

## Fases implementadas

### Fase 1 — Modelado de Datos (POO)
- Clase pública `Usuario` con propiedades encapsuladas: `Nombres`, `Apellidos`, `Cedula`, `Edad`, `Correo`.
- Constructor que recibe los 5 campos requeridos.

### Fase 2 — Interfaz Gráfica
- 5 `TextBox` debidamente nombrados (`txtNombres`, `txtApellidos`, `txtCedula`, `txtEdad`, `txtCorreo`).
- Botones `btnRegistrar` y `btnLimpiar`.
- `DataGridView` (`dgvUsuarios`) en la parte inferior con columnas en español.

### Fase 3 — Validaciones
| Regla | Implementación |
|---|---|
| Filtro de teclado (KeyPress) | `txtCedula` y `txtEdad` bloquean cualquier tecla que no sea dígito o Backspace |
| Campos vacíos | Comprueba `IsNullOrWhiteSpace` en todos los campos antes de registrar |
| Validación lógica de edad | `edad > 0 && edad < 120` |
| Formato de correo | Verifica que el texto contenga `@` |

### Fase 4 — Almacenamiento y Enlace de Datos
- `BindingList<Usuario>` declarada a nivel del formulario.
- Al registrar: instancia un objeto `Usuario` → lo agrega a la lista → el `DataGridView` se actualiza automáticamente.
- Tras registro exitoso: limpia los campos y regresa el foco a `txtNombres`.

---

## Requisitos para ejecutar
- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (o Visual Studio 2022+)

## Cómo ejecutar
```bash
dotnet run
```
O abrir `Parcial3Electiva.csproj` en **Visual Studio 2022** y presionar `F5`.
