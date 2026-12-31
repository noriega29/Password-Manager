# NorGuete: Password Manager

Gestor de contraseñas de escritorio para Windows, con almacenamiento local y sin depender de servicios de terceros.

[English](README.md) | **Español**

> **Versión preliminar (v0.1.0).** Es un proyecto de aprendizaje que no ha pasado por una auditoría de seguridad. Todavía no permite exportar ni importar tus datos.

## Funciones

- Generador de contraseñas, disponible sin crear una cuenta.
- Cuentas protegidas con contraseña maestra y código de recuperación.
- Bóveda para agregar, ver, copiar, abrir, editar y eliminar contraseñas.
- Contraseñas agrupadas por sitio.
- Temas Claro, Oscuro, Medianoche o el del sistema, y color de énfasis.
- Ajustes independientes para cada usuario.

## Seguridad

- La clave se deriva con **PBKDF2-SHA256** (3.000.000 de iteraciones).
- Se cifran con **AES-256-GCM** el nombre de cada plataforma, el usuario, la contraseña, la URL y la nota.
- **No se cifran** el nombre de tu cuenta, las fechas ni la cantidad de plataformas y contraseñas.
- Lo copiado queda fuera del historial del portapapeles de Windows y no se sincroniza.
- Si pierdes la contraseña maestra **y** el código de recuperación, no hay forma de recuperar tus datos.

## Dónde se guardan los datos

En `%LocalAppData%\NorGuete\Password Manager` (`vault.db`, `settings.json` y `Backups`).

**Modo portable:** si existe un archivo `portable.txt` junto al `.exe`, los datos se guardan en la carpeta `UserData`, al lado de la app.

## Cómo compilarlo

Requisitos:

- Windows 10 (versión 1809 o posterior) de 64 bits.
- Visual Studio con las herramientas para desarrollar aplicaciones WinUI.
- SDK de .NET 10.

Pasos:

1. Clona el repositorio.
2. Abre `Password Manager.slnx`.
3. Elige `Password Manager` como proyecto de inicio y la plataforma `x64`.
4. Ejecuta.

## Estructura

| Carpeta | Contenido |
|---|---|
| `Password Manager` | La aplicación |
| `Noriega.UI` | Biblioteca de componentes reutilizables |
| `Password Manager.Tests` | Pruebas (MSTest) |

## Tecnologías

C#, .NET 10, WinUI 3, Entity Framework Core y SQLite.

## Pendiente

- Borrado automático del portapapeles.
- Bloqueo por inactividad.
- Exportar e importar la base de datos.
- Pantallas de Cuenta, Seguridad y Drive.
- Generador dentro del formulario.
- Iconos de los sitios.
