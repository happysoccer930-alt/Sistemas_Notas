# Sistemas_Notas

Sistema de gestión académica (WinForms, .NET Framework 4.7.2) con arquitectura en capas:

| Proyecto | Rol |
|---|---|
| `Capa_Presentacion` | Formularios (Splash, Login, Menú MDI, listados) con el diseño oscuro SunnyUI |
| `capaNegocio` | Reglas de negocio (`nLogin`, `nAlumno`, `nDocente`, `nCurso`, `nProgramaEstudio`) |
| `capaDatos` | Acceso a SQL Server (`c*.cs`) |
| `capaEntidad` | Entidades (`oAlumno`, `oDocente`, `oCurso`, `oProgramaEstudio`) |

## Puesta en marcha

1. Ejecutar `Scripts/Creacion BDNotas.sql` en SQL Server (crea la BD `BdNotas`, tablas y datos de prueba).
   Opcional: `Scripts/Script_ALTER_Docente.sql` agrega columnas extra a `Docente`.
2. Ajustar el servidor en `Capa_Presentacion/App.config` (`connectionStrings > sqlConexion`).
3. Abrir `Sistemas_Notas.slnx` en Visual Studio y ejecutar `Capa_Presentacion`.
4. Usuario de prueba: **AD** / clave **1**.
