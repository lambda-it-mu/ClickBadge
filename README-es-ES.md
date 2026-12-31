# <img src="ClickBadge.svg" width="48" height="48" align="middle" alt=""> ClickBadge

[Français](README.md) · [English (United States)](README-en-US.md) · [Deutsch (Deutschland)](README-de-DE.md) · [Português (Portugal)](README-pt-PT.md)

Documente un procedimiento, marque los clics y oculte los datos sensibles antes de compartir las capturas.

[Windows x64](https://github.com/lambda-it-mu/ClickBadge/releases/latest) · [Guía de usuario](Guide-es-ES.md) · [HTML](Guide-es-ES.html) · [CHANGELOG](CHANGELOG.md) · [GNU GPL v3](LICENSE)

## Primeros pasos

1. En Windows 11 x64 con .NET Framework 4.8 o posterior, extraiga todo el ZIP portátil en una carpeta local con permiso de escritura. Mantenga las imágenes y las páginas HTML junto a `ClickBadge.exe`.
2. Abra la [página de práctica](Essai-es-ES.html) en un navegador, inicie ClickBadge y elija la ventana del navegador. Seleccione **Ventana completa** y pulse **Vista previa**.
3. Compruebe el encuadre. Pulse **Iniciar** y vuelva al navegador. Use los clics automáticos o los atajos. Para abrir un menú contextual, haga clic con el botón derecho y espere un momento antes de elegir la opción con el izquierdo.
4. Finalice la sesión y abra **Editar capturas**. Desmarque los pasos que sobren, recorte las capturas y oculte los datos sensibles. Elija **Crear copia ordenada** para conservar el original.

[![ClickBadge](es-ES-Interface.png)](Guide-es-ES.md)

**Solo pestaña activa** permite aislar el contenido en aplicaciones compatibles. **Zona de pantalla** registra todo lo visible dentro del rectángulo, incluidas notificaciones y partes de otras ventanas. Citrix, RDP y otras aplicaciones pueden limitar la captura. Consulte la [guía ilustrada](Guide-es-ES.md#sources).

## Anotaciones de texto

En Editar capturas, activa una fila que quieras conservar y elige Texto…. Escribe una línea, elige fuente, tamaño y colores y arrastra el texto. Puedes añadir borde, fondo transparente y flecha. Haz clic en el destino o arrastra la punta. Añadir permite hasta 32 anotaciones por captura. Selecciona una para editarla o eliminarla. Aplica los cambios y crea una copia ordenada. Solo los PNG de Annotes muestran el texto. Conserva Annotations.txt con la sesión para editarlo. Contiene las anotaciones en texto claro. Usa una máscara para los datos sensibles. Si el recorte corta el texto o la punta, muévelos o amplía el marco.

Abre las sesiones con títulos en ClickBadge 1.45 o posterior. Para editar anotaciones, usa la versión 1.46 o posterior con las mismas fuentes. Si el resultado difiere del PNG guardado, se bloquea la ordenación para proteger los retoques.

### Reutilizar un estilo de anotación

En Texto…, selecciona una anotación, ajusta su aspecto y pulsa Guardar como…. Dale un nombre, por ejemplo «Consejo», y pulsa Crear. En otra sesión, selecciona una anotación y elige «Consejo» en la lista Estilo. Comprueba el encuadre y pulsa Aplicar. Se guardan la fuente, el tamaño, los colores de texto y fondo, la transparencia, el borde y la activación de la flecha. La anotación conserva su texto y sus posiciones. Ajustes iniciales restaura su aspecto original. En Gestionar puedes actualizar, cambiar el nombre o eliminar un estilo. Los cambios se guardan de inmediato y respetan las sesiones guardadas. Los estilos se almacenan en el archivo local styles-textes.txt de tu cuenta de Windows.

### Exportar estilos de texto

En «Texto…», elija «Gestionar → Exportar estilos…». Marque los estilos guardados que desee compartir, compruebe la vista previa y pulse «Exportar…». Elija un nombre nuevo para el archivo `.cbtextstyles`. Solo contiene los nombres y el formato de los estilos seleccionados en texto sin cifrar. Revise los nombres antes de compartirlo. Los textos de las anotaciones, sus posiciones, las capturas y los perfiles OCR permanecen en su equipo. [Compartir estilos de texto](Guide-es-ES.md#text-styles)

### Importar estilos de texto

En ClickBadge 1.48.0 o posterior, elija «Texto… → Gestionar → Importar estilos…» y abra el archivo `.cbtextstyles`. Marque los estilos que desee importar. Se omiten los estilos idénticos con el mismo nombre. Si cambia el formato, compare las vistas previas y elija «Crear copia» (opción inicial), «Conservar» o «Reemplazar». «Todos los conflictos» permite aplicar una acción común y ajustarla en cada fila. Al confirmar, los estilos se guardan de inmediato en la biblioteca. Para aplicar un estilo a una anotación, selecciónelo en la lista «Estilo».

### Elegir la acción predeterminada para los estilos de texto

En «Configuración → Acciones predeterminadas en caso de conflicto al importar», seleccione «Crear copia», «Conservar» o «Reemplazar» en «Estilos de anotaciones de texto». La opción se guarda de inmediato para su cuenta de Windows y es independiente de los estilos de marcas. Se aplica a los estilos del mismo nombre con distinto formato. De forma predeterminada, ClickBadge propone una copia numerada o conserva la copia idéntica que ya exista. Puede ajustar cada fila antes de confirmar la importación sin cambiar su preferencia.

### Deshacer una o varias importaciones de estilos de texto

Abra «Texto… → Gestionar → Historial…». En «Importaciones que deshacer», mantenga «Última importación» o elija varias importaciones consecutivas a partir de la más reciente. La fecha y el nombre del primer estilo identifican la importación más antigua de la selección. Revise el resultado conjunto y confirme, por ejemplo, con «Deshacer 3 importaciones». «Atrás» cierra la vista previa sin hacer cambios. Se restauran los estilos reemplazados y se eliminan los añadidos, incluidas las copias. Las anotaciones existentes conservan su formato. El historial conserva las últimas 20 importaciones que modificaron la biblioteca, incluso tras reiniciar. Si modifica, cambia de nombre o elimina un estilo, se retiran del historial las importaciones que dependen de él. Las demás siguen disponibles.

## Título de la captura

En Editar capturas, selecciona las filas que quieras conservar con Ctrl o Mayús y pulsa Título…. Introduce hasta 200 caracteres y pulsa Aplicar. El título se conserva al ordenar y recortar. Al crear una copia ordenada se guarda la columna Titre en Etapes.csv y el metadato Title en ambos PNG sin escribir sobre la imagen. Para compartir una copia sin títulos, marca la opción de eliminación en Título…. También elimina los campos de texto, EXIF y fecha de los PNG. Revisa por separado el contenido visible y los demás archivos. Las sesiones sin títulos usan siete columnas.

## **Idioma de la aplicación**

Abra **Configuración** → **Idioma de la aplicación** antes o después de grabar. En francés, elija **Paramètres → Langue de l’application → Español (España)**. Al cambiar de idioma, la ventana se vuelve a abrir. Compruebe de nuevo la vista previa.

El modo Windows reconoce las variantes regionales de francés, inglés, español, alemán y portugués. Las demás usan inglés estadounidense. Las cuentas con ajustes existentes sin preferencia de idioma conservan el francés. La elección se guarda por cuenta en `language.txt`.

**Français** (`fr-FR`) · **English (United States)** (`en-US`) · **Español (España)** (`es-ES`) · **Deutsch (Deutschland)** (`de-DE`) · **Português (Portugal)** (`pt-PT`)

## Idioma del OCR

**Configuración → Idioma del OCR** · Elija un idioma de OCR instalado en Windows. Puede mantener la interfaz en español y leer capturas en inglés. La opción se guarda en su cuenta y se aplica al siguiente análisis sin reiniciar la aplicación. (`ocr-language.txt`)

**Automático** da prioridad al francés, después al inglés y luego al primer idioma disponible. Si el idioma elegido deja de estar disponible, ClickBadge conserva la preferencia y avisa del cambio temporal. La ventana de detección y `-check` indican el idioma utilizado. Si no hay motor de OCR, use máscaras manuales.

### Idioma del OCR por perfil

Abra **Perfiles y reglas OCR…** y seleccione un perfil. Elija un **Idioma del OCR** instalado en Windows y pulse **Guardar perfil**. Seleccione **Ajuste general** para seguir la configuración de la aplicación, como hacen los perfiles sin idioma asignado.

ClickBadge selecciona el perfil de cada captura antes de leer el texto. Por ejemplo, puede combinar francés e inglés británico en una sesión. Al cambiar de perfil, solo se vuelven a leer las capturas cuyo idioma de reconocimiento cambia. Sin perfil se aplica el ajuste general.

Si falta el idioma, ClickBadge avisa y utiliza el ajuste general sin cambiar el perfil. El idioma se conserva al renombrar, duplicar o compartir el perfil cifrado. Al fusionar se mantiene la elección del perfil inicial. Para abrir perfiles con un idioma explícito, use ClickBadge 1.44.0 o posterior.

## **Atajos de teclado**

- **Alt + Q** para capturar la zona (ventana o pestaña).
- **Alt + Z** para capturar la zona (ventana o pestaña) y marcar la posición del puntero.
- **Alt + D** para pausar la captura al introducir datos sensibles. Pulse de nuevo para reanudar la captura.
- **Alt + F** para finalizar la sesión.

Los atajos funcionan con o sin captura automática. En **Configuración** → **Atajos** asigne Ctrl, Alt o Alt Gr con una letra. En una zona fija tienen prioridad en todas las aplicaciones.

## Datos locales y OCR

Los ajustes y perfiles se guardan en `%LOCALAPPDATA%\ClickBadge`. Si solo existe `%LOCALAPPDATA%\CaptureGuide` se usa esa carpeta. Conserve los nombres `Originaux`, `Annotes` y `Etapes.csv` al mover una sesión.

La selección manual por captura tiene prioridad sobre el sitio exacto, la aplicación y el perfil predeterminado.

**Revise cada imagen antes de compartir.** El OCR puede omitir datos. Proteja originales y copias de seguridad. Las búsquedas literales pueden contener información sensible. Para compartir un perfil .cgocrx, envíe la contraseña por separado. Los archivos .cbstyles contienen nombres y ajustes sin cifrar.

## Línea de comandos

```bat
start "" /b /wait ".\ClickBadge.exe" -check
echo %ERRORLEVEL%
```

Use una opción por ejecución. `-check` comprueba los requisitos locales, `-version` muestra la versión y `-help` abre la ayuda. Códigos de salida: 0 correcto, 1 aviso, 2 requisito ausente, 3 comando incorrecto o error de diagnóstico.

## Compilación y pruebas

Cierre ClickBadge y ejecute estas órdenes en PowerShell 7.2 o posterior desde la raíz del proyecto. El compilador usa .NET Framework y los metadatos de Windows. Las traducciones se integran en el ejecutable. El programa y las guías funcionan sin conexión. Consulte el [inventario de dependencias](lambda-it-mu_Dependances_ClickBadge_v1.51.0.json).

```powershell
.\src\Compiler.cmd
if ($LASTEXITCODE) { throw $LASTEXITCODE }
.\src\Compiler.cmd test
if ($LASTEXITCODE) { throw $LASTEXITCODE }
.\tests\Verifier-Dependances.ps1
.\tests\Verifier-Langues.ps1
```

Ejecute `tests\SortTests.exe es-ES` para probar la edición, `tests\SortTests.exe es-ES ocr` para el OCR y `tests\SortTests.exe language` para el selector. Use la ruta completa del ejecutable desde una carpeta temporal vacía distinta en cada prueba. Para generar la guía Markdown desde el HTML, use `.\tools\Generer-Guide.ps1 -Langue es-ES`.

## Licencia y avisos

© 2026 lambda-it-mu · [GNU GPL v3](LICENSE)

Puede crear un fork y [notificar errores](https://github.com/lambda-it-mu/ClickBadge/issues/new/choose) con datos ficticios. El repositorio oficial no acepta contribuciones externas. Comunique [vulnerabilidades en privado](https://github.com/lambda-it-mu/ClickBadge/security/advisories/new).
