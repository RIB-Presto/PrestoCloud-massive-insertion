# Presto Cloud – Inserción masiva de datos (C#)

Herramienta de línea de comandos en **C#** que muestra cómo realizar una **inserción masiva de registros** en **Presto Cloud** utilizando la **Presto Web API**.

Está construida sobre el esqueleto [PrestoCloud-client-base](https://github.com/RIB-Presto/PrestoCloud-client-base) y sirve como ejemplo práctico para cargar grandes volúmenes de datos en una obra con una sola llamada.

---

# 🔄 Funcionamiento

1. **Crea una obra nueva** en el servidor con el nombre `Nueva Obra <marca de tiempo>.Presto`.
2. **Inicia sesión** en Presto Cloud con las credenciales indicadas.
3. **Abre la obra** recién creada.
4. Prepara **1.000 conceptos** en la tabla `Conceptos`, con los campos:
   * `Código` → `Code 0`, `Code 1`, …
   * `Resumen` → `Resumen 0`, `Resumen 1`, …
   * `Nat` → `5` (partida)
5. Los envía en **una única operación `InsertRecord`**.
6. Cierra la obra y la sesión.
7. Muestra el tiempo total de ejecución.

El número de registros se controla con la constante `MaxComInsertions` en `PrestoCommunication.cs`.

---

# ⚙️ Parámetros de línea de comandos

| Parámetro | Nombre largo | Descripción                 |
| --------- | ------------ | --------------------------- |
| `-s`      | `--server`   | URL de la Web API           |
| `-i`      | `--instance` | Instancia de Presto Cloud   |
| `-u`      | `--user`     | Usuario de Presto Cloud     |
| `-p`      | `--password` | Contraseña del usuario      |
| `-j`      | `--project`  | Nombre de la obra (no se usa en este ejemplo: la obra se crea automáticamente) |

Ejemplo:

```
PrestoCloud-massive-insertion.exe -s URL/webapi -i INSTANCIA -u USUARIO -p CONTRASEÑA
```

---

# 🚀 Uso

1. Clonar el repositorio:

   ```
   git clone https://github.com/RIB-Presto/PrestoCloud-massive-insertion.git
   ```

2. Configurar los argumentos en `Properties/launchSettings.json` (para depurar desde Visual Studio) o pasarlos por línea de comandos.

3. Compilar y ejecutar:

   ```
   dotnet build
   dotnet run -- -s URL/webapi -i INSTANCIA -u USUARIO -p CONTRASEÑA
   ```

4. Abrir en Presto Cloud la obra `Nueva Obra <marca de tiempo>.Presto` para comprobar los conceptos insertados.

---

# 🧩 Adaptarlo a otros usos

* Cambiar la tabla de destino en `new DataBaseOpInsert("Conceptos")`.
* Añadir o modificar campos con `AddFieldValue(new DataBaseOpFieldValue("Campo", valor))`.
* Sustituir el bucle de ejemplo por la lectura de datos reales (CSV, Excel, base de datos…).
* Para insertar en una obra existente en lugar de crear una nueva, usar el parámetro `-j` y eliminar la llamada a `CreateProject`.

---

# 📂 Estructura

```
PrestoCloud-massive-insertion
│
├── Program.cs                 Punto de entrada y medición de tiempo
├── CommandLineOptions.cs      Parámetros de línea de comandos
├── PrestoCommunication.cs     Creación de la obra e inserción masiva
├── Utils.cs                   Utilidades de salida por consola
├── Properties/
│   └── launchSettings.json    Argumentos de ejemplo para depuración
└── libraries/
    ├── PrestoCloudApiClient.dll
    └── PrestoCloudJsonModel.dll
```

---

# 👨‍💻 Requisitos

* .NET 8 SDK
* Acceso a un servidor con **Presto Web API** (Presto Cloud)
* Credenciales válidas con permiso para crear obras

Dependencias NuGet: `CommandLineParser` 2.9.1 y `Newtonsoft.Json` 13.0.4.

---

# 📄 Licencia

Publicado bajo **The Unlicense** (dominio público).
Puedes adaptarlo y reutilizarlo según tus necesidades.
