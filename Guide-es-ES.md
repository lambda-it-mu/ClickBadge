# <img src="ClickBadge.svg" width="48" height="48" align="middle" alt=""> ClickBadge — Guía de usuario

WINDOWS 64-BIT / VERSIÓN 1.51.0

Documente un procedimiento, marque los clics y oculte los datos sensibles antes de compartir las capturas.

Extraiga el ZIP y abra [Guide-es-ES.html](Guide-es-ES.html) para consultar la guía sin conexión o [Essai-es-ES.html](Essai-es-ES.html) para practicar.

[Français](Guide.md) · [English (United States)](Guide-en-US.md) · [Deutsch (Deutschland)](Guide-de-DE.md) · [Português (Portugal)](Guide-pt-PT.md) · [Primera captura](#first) · [Modos de captura](#sources) · [Idioma y configuración](#settings) · [Atajos de teclado](#keys) · [Ordenar y recortar](#edit) · [Compartir estilos de texto](#text-styles) · [Marcas y colores](#markers) · [Compartir estilos y deshacer importaciones](#styles) · [Ocultar o reemplazar datos](#mask) · [Reconocimiento local de texto](#ocr) · [Perfiles y reglas OCR](#profiles) · [Sitios, aplicaciones y capturas](#links) · [Compartir perfiles protegidos](#share) · [Guardar y verificar](#files) · [Línea de comandos y ayuda](#cli)

<a name="first"></a>

## Primera captura

En Windows 11 x64 con .NET Framework 4.8 o posterior, extraiga el ZIP completo en una carpeta local con permiso de escritura. Mantenga juntos el ejecutable, las páginas HTML y las imágenes.

Abra [la página de práctica](Essai-es-ES.html) en el navegador y ejecute ClickBadge.exe. Elija la ventana del navegador y **Ventana completa**. Para cambiar el idioma desde el francés, abra Paramètres → Langue de l’application → Español (España).

### Vista previa

Elija un destino con **Carpeta** y pulse **Vista previa**. Compruebe los bordes de la imagen. Si está negra o no corresponde a la ventana, no empiece. Active **Capturar clics izquierdo y derecho** y **Añadir el resultado tras 1 segundo**. Pulse **Iniciar**, vuelva al navegador y pulse el botón de la página dos veces con dos segundos de intervalo. Finalice con Alt + F y abra la carpeta con **Abrir**.

[![Vista previa](es-ES-Interface.png)](es-ES-Interface.png)

_Vista previa · Abrir la imagen ampliada_

> Practique con datos ficticios. Pause antes de introducir información confidencial y reanude solo cuando ya no esté visible. Proteja originales, copias de seguridad y perfiles.

<a name="sources"></a>

## Modos de captura

### Ventana completa

Incluye las barras de la ventana elegida. Para Citrix o RDP elija la ventana restaurada del cliente local. Algunas sesiones impiden la captura.

### Solo pestaña activa

Mantenga activa la pestaña en el navegador, Notepad++, Windows Terminal o el Explorador de archivos de Windows 11. Este último muestra solo la lista de archivos. Si cambia de pestaña, vuelva a la original y reanude. Tras cambiar el tamaño de la ventana, espere a que se ajuste el encuadre y repita la última acción si hace falta.

### Zona de pantalla

Pulse **Delimitar** y arrastre el ratón. Esc cancela la selección. Revise la vista previa. Se graba todo lo visible dentro del rectángulo fijo, incluidas notificaciones y ventanas parciales. Si cambia la disposición de los monitores, detenga la sesión y seleccione la zona de nuevo.

[![Zona de pantalla](es-ES-Zone-ecran.png)](es-ES-Zone-ecran.png)

_Zona de pantalla · Abrir la imagen ampliada_

### Clic derecho

Abra el menú contextual con el botón derecho, déjelo visible un momento y elija una opción con el izquierdo. Si falta el menú, use **Zona de pantalla**.

<a name="settings"></a>

## Idioma y configuración

### Idioma de la aplicación

Antes o después de grabar, abra **Configuración** → **Idioma de la aplicación**. Elija un idioma o **Usar el idioma de Windows**. La ventana se vuelve a abrir y guarda la elección para su cuenta. Compruebe de nuevo la vista previa.

[![Idioma de la aplicación](es-ES-Parametres.png)](es-ES-Parametres.png)

_Idioma de la aplicación · Abrir la imagen ampliada_

### Idioma del OCR

**Configuración → Idioma del OCR** · Elija un idioma de OCR instalado en Windows. Puede mantener la interfaz en español y leer capturas en inglés. La opción se guarda en su cuenta y se aplica al siguiente análisis sin reiniciar la aplicación.

**Automático** da prioridad al francés, después al inglés y luego al primer idioma disponible. Si el idioma elegido deja de estar disponible, ClickBadge conserva la preferencia y avisa del cambio temporal. La ventana de detección y `-check` indican el idioma utilizado. Si no hay motor de OCR, use máscaras manuales.

En la primera ejecución se usa el idioma de Windows. Las variantes regionales de francés, inglés, español, alemán y portugués usan fr-FR, en-US, es-ES, de-DE y pt-PT. Los demás idiomas usan en-US. Si ya hay ajustes sin idioma elegido, se conserva el francés. El OCR, los datos y los nombres de archivos no cambian. Los diálogos de Windows pueden mantener el idioma del sistema.

### Apariencia

Elija Windows, **Claro** o **Oscuro**. El borde azul identifica el tema seleccionado. No se modifica el tema de Windows.

[![Apariencia](es-ES-Parametres-clairs.png)](es-ES-Parametres-clairs.png)

_Apariencia · Abrir la imagen ampliada_

### Nueva captura

Vuelva a **Nueva captura**. Use **Actualizar** si la ventana que acaba de abrir no aparece en la lista.

[![Nueva captura](es-ES-Interface-claire.png)](es-ES-Interface-claire.png)

_Nueva captura · Abrir la imagen ampliada_

### Ventana compacta

[![Ventana compacta](es-ES-Interface-compacte.png)](es-ES-Interface-compacte.png)

_Ventana compacta · Abrir la imagen ampliada_

Reduzca el ancho para mostrar solo los iconos laterales. Pase el puntero sobre ellos para identificar las acciones.

### Ventana ampliada

[![Ventana ampliada](es-ES-Interface-agrandie.png)](es-ES-Interface-agrandie.png)

_Ventana ampliada · Abrir la imagen ampliada_

Amplíe la ventana para ver más detalles. La aplicación recuerda el tamaño y la posición de cada ventana, incluso con varios monitores.

### Tamaño y posición

En **Configuración** pulse **Restablecer** y confirme. Se centra la ventana principal y las 20 secundarias recuperan sus valores iniciales al abrirlas. Se conservan el tema, las capturas y los perfiles.

[![Tamaño y posición](es-ES-Reinitialisation.png)](es-ES-Reinitialisation.png)

_Tamaño y posición · Abrir la imagen ampliada_

<a name="keys"></a>

## Atajos de teclado

| Teclas | Acción | Uso |
| --- | --- | --- |
| <kbd>Alt + Q</kbd> | Captura manual | para capturar la zona (ventana o pestaña). |
| <kbd>Alt + Z</kbd> | Captura con marca | para capturar la zona (ventana o pestaña) y marcar la posición del puntero. |
| <kbd>Alt + D</kbd> | Pausa / seguir | para pausar la captura al introducir datos sensibles. Pulse de nuevo para reanudar la captura. |
| <kbd>Alt + F</kbd> | Detener | para finalizar la sesión. |

Los atajos de ventana y pestaña también funcionan en la zona fija de pantalla. Pase el puntero sobre ellos para ver la ayuda.

### Atajos de teclado

Los atajos funcionan con o sin captura automática. Mantenga la ventana de destino en primer plano. En una zona fija, los atajos se aplican a todas las aplicaciones. En **Configuración** → **Atajos**, elija una acción y pulse Ctrl, Alt o Alt Gr con una letra de A a Z. Pulse **Guardar**. Si hay un conflicto, cambie la combinación.

[![Atajos de teclado](es-ES-Raccourcis.png)](es-ES-Raccourcis.png)

_Atajos de teclado · Abrir la imagen ampliada_

<a name="edit"></a>

## Ordenar y recortar

### Editar capturas

Abra la carpeta que contiene Etapes.csv. Desmarque **Conservar** o pulse Supr para excluir una fila. **Quitar resultados** quita las imágenes de resultado. Compare **Antes** y **Después** antes de guardar.

[![Editar capturas](es-ES-Tri.png)](es-ES-Tri.png)

_Editar capturas · Abrir la imagen ampliada_

### Recortar

Dibuje la zona que desea conservar o ajuste los márgenes en píxeles. Elija **Esta captura** o **Toda la sesión**. Use márgenes proporcionales para imágenes de tamaños distintos.

[![Recortar](es-ES-Recadrage.png)](es-ES-Recadrage.png)

_Recortar · Abrir la imagen ampliada_

### Vista previa

Compruebe que el centro del clic sigue visible. Corrija individualmente las filas con «!» o pulse **Deshacer recortes**. Al guardar se reajustan las coordenadas.

[![Vista previa](es-ES-Apercu-recadrage.png)](es-ES-Apercu-recadrage.png)

_Vista previa · Abrir la imagen ampliada_

### Título de la captura

En Editar capturas, selecciona las filas que quieras conservar con Ctrl o Mayús y pulsa Título…. Introduce hasta 200 caracteres y pulsa Aplicar. El título se conserva al ordenar y recortar. Al crear una copia ordenada se guarda la columna Titre en Etapes.csv y el metadato Title en ambos PNG sin escribir sobre la imagen. Para compartir una copia sin títulos, marca la opción de eliminación en Título…. También elimina los campos de texto, EXIF y fecha de los PNG. Revisa por separado el contenido visible y los demás archivos. Las sesiones sin títulos usan siete columnas.

[![Título de la captura](es-ES-Titre.png)](es-ES-Titre.png)

_Título de la captura_

### Anotaciones de texto

En Editar capturas, activa una fila que quieras conservar y elige Texto…. Escribe una línea, elige fuente, tamaño y colores y arrastra el texto. Puedes añadir borde, fondo transparente y flecha. Haz clic en el destino o arrastra la punta. Añadir permite hasta 32 anotaciones por captura. Selecciona una para editarla o eliminarla. Aplica los cambios y crea una copia ordenada. Solo los PNG de Annotes muestran el texto. Conserva Annotations.txt con la sesión para editarlo. Contiene las anotaciones en texto claro. Usa una máscara para los datos sensibles. Si el recorte corta el texto o la punta, muévelos o amplía el marco.

Abre las sesiones con títulos en ClickBadge 1.45 o posterior. Para editar anotaciones, usa la versión 1.46 o posterior con las mismas fuentes. Si el resultado difiere del PNG guardado, se bloquea la ordenación para proteger los retoques.

[![Anotaciones de texto](es-ES-Texte.png)](es-ES-Texte.png)

_Anotaciones de texto_

### Reutilizar un estilo de anotación

En Texto…, selecciona una anotación, ajusta su aspecto y pulsa Guardar como…. Dale un nombre, por ejemplo «Consejo», y pulsa Crear. En otra sesión, selecciona una anotación y elige «Consejo» en la lista Estilo. Comprueba el encuadre y pulsa Aplicar. Se guardan la fuente, el tamaño, los colores de texto y fondo, la transparencia, el borde y la activación de la flecha. La anotación conserva su texto y sus posiciones. Ajustes iniciales restaura su aspecto original. En Gestionar puedes actualizar, cambiar el nombre o eliminar un estilo. Los cambios se guardan de inmediato y respetan las sesiones guardadas. Los estilos se almacenan en el archivo local styles-textes.txt de tu cuenta de Windows.

[![Reutilizar un estilo de anotación](es-ES-Style-texte.png)](es-ES-Style-texte.png)

_Reutilizar un estilo de anotación_

<a name="text-styles"></a>

### Exportar estilos de texto

En «Texto…», elija «Gestionar → Exportar estilos…». Marque los estilos guardados que desee compartir, compruebe la vista previa y pulse «Exportar…». Elija un nombre nuevo para el archivo `.cbtextstyles`. Solo contiene los nombres y el formato de los estilos seleccionados en texto sin cifrar. Revise los nombres antes de compartirlo. Los textos de las anotaciones, sus posiciones, las capturas y los perfiles OCR permanecen en su equipo.

[![Exportar estilos de texto](es-ES-Partage-texte.png)](es-ES-Partage-texte.png)

_Exportar estilos de texto_

### Importar estilos de texto

En ClickBadge 1.48.0 o posterior, elija «Texto… → Gestionar → Importar estilos…» y abra el archivo `.cbtextstyles`. Marque los estilos que desee importar. Se omiten los estilos idénticos con el mismo nombre. Si cambia el formato, compare las vistas previas y elija «Crear copia» (opción inicial), «Conservar» o «Reemplazar». «Todos los conflictos» permite aplicar una acción común y ajustarla en cada fila. Al confirmar, los estilos se guardan de inmediato en la biblioteca. Para aplicar un estilo a una anotación, selecciónelo en la lista «Estilo».

[![Importar estilos de texto](es-ES-Import-texte.png)](es-ES-Import-texte.png)

_Importar estilos de texto_

<a name="text-default"></a>

### Elegir la acción predeterminada para los estilos de texto

En «Configuración → Acciones predeterminadas en caso de conflicto al importar», seleccione «Crear copia», «Conservar» o «Reemplazar» en «Estilos de anotaciones de texto». La opción se guarda de inmediato para su cuenta de Windows y es independiente de los estilos de marcas. Se aplica a los estilos del mismo nombre con distinto formato. De forma predeterminada, ClickBadge propone una copia numerada o conserva la copia idéntica que ya exista. Puede ajustar cada fila antes de confirmar la importación sin cambiar su preferencia.

<a name="text-undo"></a>

### Deshacer una o varias importaciones de estilos de texto

Abra «Texto… → Gestionar → Historial…». En «Importaciones que deshacer», mantenga «Última importación» o elija varias importaciones consecutivas a partir de la más reciente. La fecha y el nombre del primer estilo identifican la importación más antigua de la selección. Revise el resultado conjunto y confirme, por ejemplo, con «Deshacer 3 importaciones». «Atrás» cierra la vista previa sin hacer cambios. Se restauran los estilos reemplazados y se eliminan los añadidos, incluidas las copias. Las anotaciones existentes conservan su formato. El historial conserva las últimas 20 importaciones que modificaron la biblioteca, incluso tras reiniciar. Si modifica, cambia de nombre o elimina un estilo, se retiran del historial las importaciones que dependen de él. Las demás siguen disponibles.

[![Deshacer una o varias importaciones de estilos de texto](es-ES-Annulation-texte.png)](es-ES-Annulation-texte.png)

_Deshacer una o varias importaciones de estilos de texto_

<a name="markers"></a>

## Marcas y colores

### Anotaciones y máscaras

Abra **Configuración** → **Anotaciones y máscaras**. Elija los colores del círculo, el fondo, el número y la máscara. **Contraste automático** selecciona blanco o negro para el número. Guarde los valores para las próximas capturas.

[![Anotaciones y máscaras](es-ES-Annotations.png)](es-ES-Annotations.png)

_Anotaciones y máscaras · Abrir la imagen ampliada_

### Marcas

En el editor seleccione los números con Ctrl o Mayús y pulse **Marcas**. Las filas seleccionadas y las casillas **Conservar** tienen funciones distintas.

[![Marcas](es-ES-Reperes-selection.png)](es-ES-Reperes-selection.png)

_Marcas · Abrir la imagen ampliada_

### Personalizar marcas

Aplique el estilo a la selección o a toda la sesión. El símbolo ◆ identifica un estilo individual. Pulse **Usar estilo de la sesión** para volver al estilo común.

[![Personalizar marcas](es-ES-Reperes.png)](es-ES-Reperes.png)

_Personalizar marcas · Abrir la imagen ampliada_

### Guardar como

Dé un nombre al estilo y pulse **Crear**. Se guardan los colores, el contraste, el grosor y el tamaño de la insignia. La máscara es independiente.

[![Guardar como](es-ES-Style-repere.png)](es-ES-Style-repere.png)

_Guardar como · Abrir la imagen ampliada_

<a name="styles"></a>

## Compartir estilos y deshacer importaciones

### Exportar estilos

En **Gestionar ▾** elija **Exportar estilos**. Marque los estilos y pulse **Exportar**. El archivo .cbstyles contiene nombres y ajustes sin cifrar. Revise los nombres antes de compartir.

[![Exportar estilos](es-ES-Styles-export.png)](es-ES-Styles-export.png)

_Exportar estilos · Abrir la imagen ampliada_

### Importar estilos

Abra el archivo recibido y compare los estilos. Se omiten los duplicados idénticos.

[![Importar estilos](es-ES-Styles-import.png)](es-ES-Styles-import.png)

_Importar estilos · Abrir la imagen ampliada_

### Acción en caso de conflicto

Para cada nombre en conflicto elija **Conservar**, **Reemplazar** o **Crear copia**. Puede aplicar una opción a todos y luego cambiar filas individuales. En **Configuración** → **Acciones predeterminadas en caso de conflicto al importar → Estilos de marcas** se define la opción inicial. Compruebe el número de reemplazos antes de confirmar.

[![Acción en caso de conflicto](es-ES-Styles-conflits.png)](es-ES-Styles-conflits.png)

_Acción en caso de conflicto · Abrir la imagen ampliada_

### Historial

Abra el historial y seleccione cuántas importaciones recientes desea deshacer, hasta 20. Revise los estilos que se restaurarán o eliminarán. Las sesiones no cambian. Modificar un estilo puede impedir la anulación.

[![Historial](es-ES-Styles-annulation.png)](es-ES-Styles-annulation.png)

_Historial · Abrir la imagen ampliada_

<a name="mask"></a>

## Ocultar o reemplazar datos

### Ocultar o reemplazar

Seleccione una captura, pulse **Ocultar o reemplazar** y dibuje un rectángulo con margen. Deje vacío el texto para crear una máscara opaca. Elija un color o use **Cuentagotas**. Quite una zona con clic derecho o deshaga el último gesto con Ctrl+Z.

[![Ocultar o reemplazar](es-ES-Masquage.png)](es-ES-Masquage.png)

_Ocultar o reemplazar · Abrir la imagen ampliada_

### Todas las máscaras

Use **Toda la sesión** solo si los datos mantienen su posición. Revise cada imagen después de desplazarse por una página. Corrija las zonas que no coincidan.

[![Todas las máscaras](es-ES-Apercu-masquage.png)](es-ES-Apercu-masquage.png)

_Todas las máscaras · Abrir la imagen ampliada_

### Texto de reemplazo

Para sustituir información, escriba un valor ficticio como 12345-jdoe y elija un fondo. Cada rectángulo puede contener un texto distinto.

[![Texto de reemplazo](es-ES-Remplacement.png)](es-ES-Remplacement.png)

_Texto de reemplazo · Abrir la imagen ampliada_

### Vista previa

Compruebe que el nuevo texto se lee y que los bordes no revelan caracteres originales. Ajuste cada imagen antes de guardar.

[![Vista previa](es-ES-Apercu-remplacement.png)](es-ES-Apercu-remplacement.png)

_Vista previa · Abrir la imagen ampliada_

<a name="ocr"></a>

## Reconocimiento local de texto

> El detector automático de teléfonos reconoce formatos franceses. Cambiar el idioma de la interfaz no cambia este detector. Compruebe los demás formatos con búsquedas adicionales o máscaras manuales.

### Detección OCR

En el editor pulse **Detección OCR**. El OCR de Windows busca correos, direcciones IPv4, identificadores, posibles códigos y teléfonos aunque cambien de posición. Añada nombres o referencias separados por punto y coma y pulse **Buscar**.

[![Detección OCR](es-ES-OCR.png)](es-ES-OCR.png)

_Detección OCR · Abrir la imagen ampliada_

**Distinguir mayúsculas** distingue mayúsculas y minúsculas. **Solo palabras completas** evita coincidencias dentro de palabras más largas. Ambas opciones están desactivadas inicialmente para búsquedas adicionales. Repita la búsqueda tras cambiarlas. No modifican los detectores automáticos.

### Preparar reemplazos

Revise las propuestas. Edite el texto, vacíe la celda para ocultar o desmarque la fila para omitirla. Pulse **Preparar reemplazos** y compruebe todas las vistas previas. Si falta un dato, dibuje una zona manual.

[![Preparar reemplazos](es-ES-Apercu-OCR.png)](es-ES-Apercu-OCR.png)

_Preparar reemplazos · Abrir la imagen ampliada_

<a name="profiles"></a>

## Perfiles y reglas OCR

### Idioma del OCR por perfil

Abra **Perfiles y reglas OCR…** y seleccione un perfil. Elija un **Idioma del OCR** instalado en Windows y pulse **Guardar perfil**. Seleccione **Ajuste general** para seguir la configuración de la aplicación, como hacen los perfiles sin idioma asignado.

ClickBadge selecciona el perfil de cada captura antes de leer el texto. Por ejemplo, puede combinar francés e inglés británico en una sesión. Al cambiar de perfil, solo se vuelven a leer las capturas cuyo idioma de reconocimiento cambia. Sin perfil se aplica el ajuste general.

[![Idioma del OCR por perfil](es-ES-Langue-profil.png)](es-ES-Langue-profil.png)

_Idioma del OCR por perfil_

Si falta el idioma, ClickBadge avisa y utiliza el ajuste general sin cambiar el perfil. El idioma se conserva al renombrar, duplicar o compartir el perfil cifrado. Al fusionar se mantiene la elección del perfil inicial. Para abrir perfiles con un idioma explícito, use ClickBadge 1.44.0 o posterior.

### Nuevo perfil

Tras el análisis, marque las filas que desea conservar y elija **Nuevo perfil**. Use un nombre sin información sensible. El nombre es visible aunque las reglas estén protegidas por su cuenta de Windows.

[![Nuevo perfil](es-ES-Profil-creation.png)](es-ES-Profil-creation.png)

_Nuevo perfil · Abrir la imagen ampliada_

### Perfil OCR

Elija un perfil tras el análisis para recuperar los reemplazos. **Actualizar** guarda las reglas marcadas, retira las desmarcadas y conserva las ausentes de la sesión.

[![Perfil OCR](es-ES-Profil-OCR.png)](es-ES-Profil-OCR.png)

_Perfil OCR · Abrir la imagen ampliada_

### Predeterminar

En **Perfiles y reglas OCR** seleccione el perfil y pulse **Predeterminar**. Para dejar de usarlo automáticamente sin borrarlo, pulse **Quitar predeterminado**.

[![Predeterminar](es-ES-Profil-defaut.png)](es-ES-Profil-defaut.png)

_Predeterminar · Abrir la imagen ampliada_

### Perfil predeterminado

El perfil predeterminado se usa si no hay una asociación más precisa. Revise el perfil antes de confirmar. Si no está disponible, elija otro o continúe sin perfil.

[![Perfil predeterminado](es-ES-OCR-defaut.png)](es-ES-OCR-defaut.png)

_Perfil predeterminado · Abrir la imagen ampliada_

### Perfiles y reglas OCR

También puede gestionar perfiles desde la ventana principal sin grabar. Guarde o deshaga las reglas pendientes antes de cambiar de perfil. **Eliminar perfil** elimina el perfil local tras la confirmación.

[![Perfiles y reglas OCR](es-ES-Gestion-profils.png)](es-ES-Gestion-profils.png)

_Perfiles y reglas OCR · Abrir la imagen ampliada_

### Cambiar nombre

Asigne un nombre libre. Se conservan las reglas, el estado predeterminado y las selecciones manuales de las capturas.

[![Cambiar nombre](es-ES-Renommage-profil.png)](es-ES-Renommage-profil.png)

_Cambiar nombre · Abrir la imagen ampliada_

### Duplicar

La copia es independiente y conserva las reglas. Duplicar el perfil predeterminado no cambia la selección automática.

[![Duplicar](es-ES-Duplication-profil.png)](es-ES-Duplication-profil.png)

_Duplicar · Abrir la imagen ampliada_

### Filtrar reglas

Filtre por tipo o reemplazo. **Origen exacto** permite buscar el valor completo aunque solo quede su huella. Muestre las búsquedas personalizadas únicamente si puede hacerlo sin revelar datos.

[![Filtrar reglas](es-ES-Regles-OCR.png)](es-ES-Regles-OCR.png)

_Filtrar reglas · Abrir la imagen ampliada_

### Añadir

Indique el origen y el texto ficticio o marque **Máscara opaca**. Para texto libre use **Forzar búsqueda literal**. Confirme y pulse **Guardar perfil**. Quien reciba el perfil podrá leer los términos literales.

[![Añadir](es-ES-Regle-ajout.png)](es-ES-Regle-ajout.png)

_Añadir · Abrir la imagen ampliada_

<a name="links"></a>

## Sitios, aplicaciones y capturas

### Asociaciones

Elija **Sitio web** o **Aplicación**. Introduzca el host exacto, por ejemplo portal.example.org, o el ejecutable, por ejemplo mstsc.exe. Elija un perfil y pulse **Asociar**.

[![Asociaciones](es-ES-Associations-OCR.png)](es-ES-Associations-OCR.png)

_Asociaciones · Abrir la imagen ampliada_

### Perfil automático

El sitio exacto tiene prioridad sobre la aplicación y luego se usa el perfil predeterminado. Sin coincidencia se trabaja sin perfil. En áreas fijas no se identifica sitio ni aplicación.

[![Perfil automático](es-ES-OCR-associe.png)](es-ES-OCR-associe.png)

_Perfil automático · Abrir la imagen ampliada_

### Automático • por captura

En sesiones con varios sitios, compare el perfil y los números de captura de cada fila. Un mismo dato puede tener reemplazos distintos según el perfil.

[![Automático • por captura](es-ES-OCR-multisite.png)](es-ES-OCR-multisite.png)

_Automático • por captura · Abrir la imagen ampliada_

### Perfiles por captura

Seleccione una o varias filas. Aplique otro perfil, seleccione **(Sin perfil)** o pulse **Restablecer modo automático**. Confirme, prepare los reemplazos y guarde la sesión ordenada. Las asociaciones generales no cambian.

[![Perfiles por captura](es-ES-OCR-choix.png)](es-ES-OCR-choix.png)

_Perfiles por captura · Abrir la imagen ampliada_

<a name="share"></a>

## Compartir perfiles protegidos

### Exportar perfil

Abra **Compartir perfil OCR**, elija el perfil y una ruta .cgocrx. Confirme una contraseña única de al menos 15 caracteres. Pulse **Exportar**. Envíe el archivo y la contraseña por canales distintos. No se incluyen capturas.

[![Exportar perfil](es-ES-Partage-export.png)](es-ES-Partage-export.png)

_Exportar perfil · Abrir la imagen ampliada_

### Importar perfil

Abra solo archivos de confianza. Elija otro nombre local e introduzca la contraseña recibida. Los perfiles existentes no se sobrescriben.

[![Importar perfil](es-ES-Partage-import.png)](es-ES-Partage-import.png)

_Importar perfil · Abrir la imagen ampliada_

### Combinar

Seleccione el perfil base y un segundo perfil local o un archivo protegido. Pulse **Comparar**. Se conservarán ambos originales.

[![Combinar](es-ES-Fusion-source.png)](es-ES-Fusion-source.png)

_Combinar · Abrir la imagen ampliada_

### Solo conflictos

Revise las diferencias. Elija el valor local, el importado, otro texto o una máscara. Compruebe las repeticiones en naranja, resuelva los conflictos y pulse **Crear perfil combinado**.

[![Solo conflictos](es-ES-Fusion-OCR.png)](es-ES-Fusion-OCR.png)

_Solo conflictos · Abrir la imagen ampliada_

<a name="files"></a>

## Guardar y verificar

### Crear copia ordenada

Elija esta opción para conservar la sesión original. Es obligatoria si hay archivos adicionales. Se renumeran las imágenes, las marcas y las filas de Etapes.csv.

### Aplicar orden

Esta opción reemplaza la sesión tras crear una copia de seguridad completa en una carpeta contigua. Revise las cantidades antes de confirmar.

> Las zonas ocultas o reemplazadas modifican de forma permanente los píxeles de los PNG de salida en Originaux y Annotes. El original y la copia de seguridad pueden conservar los datos sensibles. Revise imagen por imagen y comparta solo los archivos necesarios.

<a name="cli"></a>

## Línea de comandos y ayuda

Desde la carpeta extraída, abra cmd.exe y ejecute estas órdenes en líneas separadas. Use una sola opción por ejecución. Sin opciones se abre la ventana principal.

`start "" /b /wait ".\ClickBadge.exe" -check`

`echo %ERRORLEVEL%`

| Opción | Acción |
| --- | --- |
| -check | Comprobar los requisitos locales sin hacer capturas. |
| -version | Mostrar la versión. |
| -help | Mostrar esta ayuda. |

| Código de salida | Resultado |
| --- | --- |
| 0 | Correcto |
| 1 | Aviso |
| 2 | Falta un requisito obligatorio |
| 3 | Comando incorrecto o error de diagnóstico |

El diagnóstico comprueba los 11 requisitos locales, incluido el idioma de OCR seleccionado. Si una combinación está ocupada, detenga la sesión o cambie el atajo. Si faltan imágenes del manual, vuelva a extraer el ZIP completo.

Si la vista previa está negra, restaure la ventana y compruebe el controlador gráfico y los permisos. Respete las restricciones de captura. Si falta el OCR, instale el reconocimiento óptico en las opciones de idioma de Windows o use zonas manuales.

### Licencia GPL v3

En **Configuración** → **Acerca de** abra **Licencia GPL v3** para leer la licencia sin conexión. Use datos ficticios al informar de errores y el canal privado de GitHub para vulnerabilidades.

[![Licencia GPL v3](es-ES-Licence.png)](es-ES-Licence.png)

_Licencia GPL v3 · Abrir la imagen ampliada_

---

ClickBadge 1.51.0 · © 2026 lambda-it-mu · Windows 11 x64
