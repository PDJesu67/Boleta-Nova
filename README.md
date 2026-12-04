# Boleta Nova

**Registro de calificaciones** – aplicación de escritorio en C# (Windows Forms, .NET Framework 4.8) desarrollada por **Colibrí Code**.

> Software ligero que llega directo a lo que necesitas.

| | |
|---|---|
| Versión | 1.0 |
| Empresa | Colibrí Code |
| Autores | Pedro Jesus, Maday, Bryan Usiel e Idali |
| Historias de usuario | US11 a US23 |
| Entrega | Jueves 3 de diciembre de 2026 |

## Funciones

- Captura de **nombre**, **grupo** y **cinco calificaciones** por alumno.
- Cálculo del **promedio** y del **estado**: Reprobado (< 6), Aprobado (6 a 8.99) y Excelente (≥ 9).
- **Registrar, Modificar, Eliminar, Buscar, Limpiar** y **Exportar a Excel** (.xlsx).
- Los datos se guardan en `%AppData%\BoletaNova\alumnos.xml` y no se pierden al cerrar.
- Validaciones con FluentValidation 11.11.0, confirmación antes de eliminar, manejo de excepciones, MessageBox con íconos y ErrorProvider.

## Estructura

```
BoletaNova.slnx              Solución de Visual Studio
BoletaNova/                  Proyecto Windows Forms (namespace BoletaNova)
  Form1.cs / Form1.Designer.cs
  Modelos/                   Alumno, AlumnoEntrada
  Validaciones/              AlumnoEntradaValidator (FluentValidation)
  Datos/                     RepositorioAlumnos (guardar y cargar)
  Exportacion/               ExportadorExcel (.xlsx sin Office)
packages/                    Bibliotecas incluidas para compilar sin internet
Logos/                       Logos de Colibrí Code y Boleta Nova (SVG y PNG) e ícono
Documentacion/               Backlog y bitácora, y manual de usuario (PDF)
Capturas/                    Capturas de la aplicación
scripts/                     Script para armar la carpeta de entrega
```

## Cómo abrir y compilar

1. Abrir `BoletaNova.slnx` con **Visual Studio 2022** (17.13 o posterior) con la carga de trabajo *Desarrollo de escritorio de .NET*.
2. Elegir la configuración **Release** y presionar **Compilar → Compilar solución** (Ctrl+Mayús+B).
3. El ejecutable queda en `BoletaNova\bin\Release\BoletaNova.exe`.

No hace falta internet: FluentValidation y sus dependencias ya vienen en la carpeta `packages`.

## Equipo

| Integrante | Rol | Historias |
|---|---|---|
| Pedro Jesus | Scrum Master y desarrollador | US11, US12, US13 |
| Maday | Product Owner y desarrolladora | US14, US15, US16 |
| Bryan Usiel | Desarrollador | US19, US20, US21 |
| Idali | Diseñadora y documentadora | US17, US18, US22 |
| Todo el equipo | — | US23 |

© 2026 Colibrí Code. Todos los derechos reservados.
