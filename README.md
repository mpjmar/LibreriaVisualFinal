# Registro de muestras de laboratorio

Aplicación de escritorio WPF + SQLite para gestionar tipos de muestra y muestras de un laboratorio de análisis.

## Tema elegido

**Laboratorio de análisis.**

La aplicación permite:

- consultar los tipos de muestra y las muestras asociadas
- filtrar por tipo y buscar por nombre, código o tipo
- crear, editar y eliminar tipos y muestras
- registrar resultado, reactivos, volumen, observaciones y prioridad

## Tablas y relación

Hay dos tablas relacionadas **1:N**: un tipo de muestra puede tener muchas muestras.

### `TiposMuestra` (tabla principal)

| Campo | Tipo | Descripción |
| --- | --- | --- |
| Id | INTEGER PRIMARY KEY AUTOINCREMENT | Identificador del tipo |
| Nombre | TEXT | Nombre del tipo (Sangre, Orina…) |
| Area | TEXT | Área del laboratorio (Hematología, Uroanálisis…) |

### `Muestras` (tabla secundaria)

| Campo | Tipo | Descripción |
| --- | --- | --- |
| Id | INTEGER PRIMARY KEY AUTOINCREMENT | Identificador de la muestra |
| Nombre | TEXT | Nombre o descripción |
| Codigo | TEXT UNIQUE | Código de laboratorio |
| FechaRecepcion | TEXT | Fecha en formato `yyyy-MM-dd` |
| TipoId | INTEGER | Clave ajena a `TiposMuestra.Id` |
| Resultado | TEXT | `Normal`, `En revisión` o `Crítico` |
| Reactivos | TEXT | Reactivos separados por comas |
| Observaciones | TEXT | Texto largo opcional |
| Urgente | INTEGER | `0` o `1` |
| VolumenMl | REAL | Volumen en ml. Si se deja vacío se guarda `0` |

Relación:

```text
TiposMuestra (1) ──────── (N) Muestras
       Id                      TipoId
```

La fila **Todas las muestras** del listado izquierdo no está en la base de datos: es un filtro para ver todas las muestras.

Las tablas se crean con `CREATE TABLE IF NOT EXISTS` al iniciar. Si `TiposMuestra` está vacía, se insertan datos de ejemplo.

## Funcionalidad

- **Listado principal:** tipos de muestra, con `ItemsSource` y `SelectedValuePath`. Cada fila usa una plantilla con icono, nombre, área y número de muestras.
- **Listado secundario sincronizado:** al cambiar el tipo (`SelectionChanged`) se cargan las muestras con `WHERE` y parámetros `@tipoId`.
- **Búsqueda:** barra de texto con `LIKE` sobre nombre, código o tipo, combinada con el filtro de tipo.
- **CRUD de tipos:** Nuevo, Guardar y Eliminar. No se puede borrar un tipo que tenga muestras.
- **CRUD de muestras:** Nueva muestra, Guardar, Limpiar y Eliminar.
- **Formulario:** TextBox, ComboBox (`DisplayMemberPath` / `SelectedValuePath`), DatePicker, campo numérico de volumen, observaciones, RadioButton, CheckBox.
- **Validación:** no se guardan campos obligatorios vacíos. El volumen es opcional; si se rellena, debe ser mayor que 0. Se acepta coma o punto decimal.
- **Mensajes:** `MessageBox` al guardar, eliminar o avisar de un error.
- **Tooltips** en campos y botones principales.

## Diseño visual

La paleta y los estilos están en `Estilos.xaml`, enlazado desde `App.xaml`. Así los colores y el aspecto de botones, campos e iconos se cambian en un solo sitio.

### Colores

| Recurso | Color | Uso |
| --- | --- | --- |
| ColorFondo | `#EFF5F3` | Fondo de la ventana |
| ColorTarjeta | `#FFFFFF` | Paneles |
| ColorBorde | `#E2E8E4` | Bordes suaves |
| ColorPrincipal | `#166D64` | Botones principales, selección, iconos |
| ColorTexto | `#1A2D29` | Texto principal |
| ColorSecundario | `#7E918B` | Subtítulos y textos de apoyo |
| ColorSeleccion | `#E5F0EC` | Fila o control seleccionado |
| ColorNormal | `#2C7A64` | Resultado normal |
| ColorRevision | `#C4842A` | Resultado en revisión |
| ColorCritico | `#C85150` | Resultado crítico y botón Eliminar |

El fondo es un verde muy claro, de laboratorio. Los paneles son blancos para separar listados y formulario. Guardar usa el verde principal; Eliminar, el rojo. Cada resultado tiene su color y su fondo de pastilla para leer el estado de un vistazo.

### Iconos

Se usa **Segoe MDL2 Assets**:

- matraz en la cabecera, en tipos y en el formulario
- lista en “Todas las muestras”
- `+` en Nueva muestra y Nuevo tipo
- lápiz en el título del tipo
- lupa en la búsqueda
- calendario en la fecha
- guardar, limpiar y eliminar
- chevron en cada muestra

### Estructura

La ventana se organiza en **tres columnas**:

1. tipos de muestra y su formulario
2. listado de muestras, búsqueda y filtro
3. panel de edición de la muestra

Tipografía: Segoe UI, tamaño base 14. Títulos en negrita. Márgenes y separación entre paneles para que la interfaz se lea con facilidad. Los botones tienen hover y estado pulsado.

## Capturas de pantalla

Haz las capturas con la aplicación en ejecución y guárdalas en la carpeta `capturas/` con estos nombres. Después descomenta o deja las imágenes en este README.

1. `capturas/01-listado-principal.png` — listado de tipos de muestra  
2. `capturas/02-listado-secundario.png` — muestras del tipo seleccionado  
3. `capturas/03-panel-edicion.png` — formulario con una muestra cargada  
4. `capturas/04-busqueda.png` — búsqueda o filtro aplicado  
5. `capturas/05-crud.png` — alta, edición o baja, con el `MessageBox` de confirmación o de éxito  

Cuando estén hechas, puedes insertarlas así:

```markdown
![Listado principal](capturas/01-listado-principal.png)
![Listado secundario](capturas/02-listado-secundario.png)
![Panel de edición](capturas/03-panel-edicion.png)
![Búsqueda](capturas/04-busqueda.png)
![CRUD](capturas/05-crud.png)
```

## Cómo ejecutar el proyecto

1. Abrir `LibreriaVisualFinal.slnx` con Visual Studio en Windows.
2. Comprobar que está instalado **.NET Framework 4.7.2**.
3. Restaurar los paquetes NuGet si Visual Studio lo pide (`System.Data.SQLite`).
4. Compilar y ejecutar.

La base de datos es `LibreriaVisualFinal/muestras.db`. Está dentro del proyecto y se copia a la carpeta de salida (`bin\Debug` o `bin\Release`). La aplicación la abre desde esa carpeta, junto al `.exe`.

Si el archivo no existe, se crea al arrancar, con las tablas y los datos de ejemplo.

## Organización del código

```text
LibreriaVisualFinal.slnx
README.md
LibreriaVisualFinal/
  App.xaml
  Estilos.xaml
  MainWindow.xaml
  MainWindow.xaml.cs
  muestras.db
  Models/Muestra.cs
  Database/Database.cs
```

## Notas

- Cerrar Visual Studio antes de comprimir la entrega.
- No hace falta incluir `bin/`, `obj/` ni `.vs/`.
- El ZIP de entrega debe llamarse `Apellido_Nombre_ProyectoWPF.zip`.
