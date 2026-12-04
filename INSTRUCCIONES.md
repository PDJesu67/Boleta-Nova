# Instrucciones para terminar en tu computadora

Estos pasos requieren Windows y Visual Studio, por eso se hacen en tu PC.

## 1. Descargar el proyecto

```
git clone https://github.com/perezpedrojesus88-ship-it/BoletaNova.git
```

O en GitHub: **Code → Download ZIP** y descomprime.

## 2. Compilar en Release (US19)

1. Abre `BoletaNova.slnx` con Visual Studio 2022 (17.13 o posterior).
2. Arriba elige **Release**.
3. **Compilar → Recompilar solución**. Debe decir *0 errores, 0 advertencias*.
4. El ejecutable queda en `BoletaNova\bin\Release\BoletaNova.exe` con el ícono de Boleta Nova.

No necesitas internet: FluentValidation 11.11.0 ya viene en la carpeta `packages`.
Si Visual Studio no abre `.slnx`, actualiza Visual Studio (Ayuda → Buscar actualizaciones).

## 3. Publicar el instalador ClickOnce (US20)

Las propiedades ya están en el proyecto (versión 1.0.0.0, editor Colibrí Code, instalación desde disco).

1. Clic derecho en el proyecto **BoletaNova → Publicar…**
2. Destino: **ClickOnce** → Siguiente.
3. Ubicación de publicación: `bin\Release\app.publish\` → Siguiente.
4. Cómo instalarán los usuarios: **Desde un CD, DVD o unidad USB** → Siguiente.
5. Configuración: versión **1.0.0.0**, **Instalar la aplicación** marcado. En *Opciones → Descripción*: editor **Colibrí Code**, producto **Boleta Nova**, conjunto **Colibrí Code** (esto crea la carpeta del menú Inicio).
6. Firma: puedes dejar los manifiestos sin firmar, o crear un certificado de prueba.
7. **Finalizar** y luego **Publicar**. Se genera `setup.exe`.
8. Prueba: ejecuta `setup.exe`, instala y verifica que aparezca en **Inicio → Colibrí Code → Boleta Nova**.

> Windows 11: si **Smart App Control** bloquea el ejecutable o la publicación, ve a Seguridad de Windows → Control de aplicaciones y del navegador → Configuración de Smart App Control → Desactivado.

Pendiente del equipo: **Bryan Usiel** prueba el instalador en otra computadora.

## 4. Armar la carpeta de entrega y copiarla a la USB

Con la memoria USB conectada (por ejemplo en `E:`), en PowerShell dentro de la carpeta del repositorio:

```
powershell -ExecutionPolicy Bypass -File .\scripts\Organizar-Entrega.ps1 -Usb E:
```

Crea en el **Escritorio** la carpeta **Boleta Nova** con `Documentacion`, `Instalador`, `Codigo fuente`, `Capturas`, `Logos`, `BoletaNova_Instalador.zip` y `BoletaNova_CodigoFuente.zip`, y la copia a la USB.

## 5. GitHub Project (US22)

Las historias US11 a US23 están como *issues* en el repositorio. Para el tablero:

1. En GitHub: tu perfil → **Projects → New project → Table**. Nombre: **Boleta Nova – Proyecto Final**.
2. Agrega campos (botón **+** en la tabla): **Épica** (selección única: E1 Validación de datos, E2 Errores y mensajes, E3 Identidad visual, E4 Distribución, E5 Control de versiones, E6 Cierre), **Responsable** (texto o selección), **Inicio** (fecha) y **Fin** (fecha).
3. Agrega los issues US11–US23 (escribe `#` en la fila nueva y elígelos, o **Add item → Add from repository**) y llena los campos con la tabla de abajo.
4. Renombra la vista 1 como **Backlog**.
5. **New view → Board**, nómbrala **Tablero Kanban**, agrupada por **Status** (Todo / In Progress / Done; puedes renombrar a Pendiente / En progreso / Terminado y agregar En revisión).
6. **New view → Roadmap**, nómbrala **Roadmap**; en *Date fields* elige **Inicio** como fecha de inicio y **Fin** como fecha de término.
7. Toma una captura de cada vista y guárdalas en `Capturas`.

| Historia | Épica | Responsable | Inicio | Fin | Estado |
|---|---|---|---|---|---|
| US11 | E1 Validación de datos | Pedro Jesus | 2026-11-17 | 2026-11-20 | Terminado |
| US12 | E1 Validación de datos | Pedro Jesus | 2026-11-18 | 2026-11-21 | Terminado |
| US13 | E1 Validación de datos | Pedro Jesus | 2026-11-21 | 2026-11-23 | Terminado |
| US14 | E2 Errores y mensajes | Maday | 2026-11-19 | 2026-11-24 | Terminado |
| US15 | E2 Errores y mensajes | Maday | 2026-11-22 | 2026-11-25 | Terminado |
| US16 | E2 Errores y mensajes | Maday | 2026-11-24 | 2026-11-26 | Terminado |
| US17 | E3 Identidad visual | Idali | 2026-11-16 | 2026-11-20 | Terminado |
| US18 | E3 Identidad visual | Idali | 2026-11-24 | 2026-11-26 | Terminado |
| US19 | E4 Distribución | Bryan Usiel | 2026-11-26 | 2026-11-28 | Terminado |
| US20 | E4 Distribución | Bryan Usiel | 2026-11-28 | 2026-12-02 | En progreso |
| US21 | E5 Control de versiones | Bryan Usiel | 2026-11-17 | 2026-12-03 | En revisión |
| US22 | E5 Control de versiones | Idali | 2026-11-25 | 2026-12-03 | En revisión |
| US23 | E6 Cierre | Todo el equipo | 2026-12-02 | 2026-12-03 | Pendiente |

## Nota sobre las capturas

Las capturas de `Capturas/` son de la aplicación real en ejecución, tomadas en un entorno Linux (Mono). Por eso la ventana no muestra la barra de título de Windows y los cuadros de mensaje se ven con otro estilo (por ejemplo "Yes/No" en lugar de "Sí/No"). Si el maestro pide capturas de Windows, tómalas con <kbd>Windows</kbd>+<kbd>Mayús</kbd>+<kbd>S</kbd> y reemplaza los archivos con el mismo nombre.
