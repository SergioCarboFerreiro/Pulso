[← Volver a Pulso](../README.md) · [English guide](ENGLISH.md) · [Descargas y sumas SHA-256](https://github.com/SergioCarboFerreiro/Pulso/releases/tag/v1.4.0)

# Guía de Pulso

El móvil muestra el panel y envía la posición del botón que tocas. El PC busca la acción que le asignaste y la ejecuta. Por eso puedes usar un Android antiguo aunque el programa que quieras abrir solo funcione en Windows.

[Instalación](#instalación) · [Actualizar](#actualizar-pulso) · [Idioma](#idioma) · [Vinculación](#vinculación) · [Botones](#botones) · [Mover entre páginas](#mover-botones-entre-páginas) · [Cambiar de equipo](#cambiar-de-equipo) · [Si no conecta](#si-no-conecta)

## Instalación

### En Windows x64

1. Descarga [Pulso.exe](https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.4.0/Pulso.exe) y guárdalo en una carpeta donde lo puedas dejar.
2. Ábrelo con doble clic. El ejecutable incluye .NET. Si aparece un error de WebView2, instala [WebView2 Runtime de Microsoft](https://developer.microsoft.com/en-us/microsoft-edge/webview2/#download) y vuelve a abrir Pulso.
3. Pulsa **Vincular móvil** en la esquina superior derecha.

El EXE no tiene firma de editor. Windows puede mostrar «Editor desconocido». Puedes comparar la suma SHA-256 de tu archivo con la publicada en [GitHub Releases](https://github.com/SergioCarboFerreiro/Pulso/releases/tag/v1.4.0). Si lo descargaste en la carpeta Descargas, abre PowerShell allí y ejecuta el siguiente comando.

```powershell
Get-FileHash -Algorithm SHA256 .\Pulso.exe
```

### En Android 4.4 o posterior

<a href="https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.4.0/Pulso.apk"><img align="right" width="135" src="img/qr-android-1.4.png" alt="QR para descargar el APK de Pulso"></a>

1. Abre [Pulso.apk](https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.4.0/Pulso.apk) en el móvil o escanea el QR con la cámara. También puedes copiar el archivo desde el PC por USB.
2. Abre el APK desde **Descargas** o **Archivos** e instálalo. Android puede pedir permiso para instalar aplicaciones desde ese origen. Puedes retirarlo después.
3. Abre **Pulso**. Verás una casilla para la IP del PC.

El APK está firmado con la clave del proyecto y se distribuye fuera de Google Play. El QR lleva al mismo archivo de GitHub que el enlace de descarga.

## Actualizar Pulso

1. Guarda los cambios en el PC. Junto al reloj de Windows, haz clic derecho en el icono de Pulso y elige **Salir**.
2. Sustituye el EXE anterior por [Pulso.exe 1.4.0](https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.4.0/Pulso.exe) y ábrelo.
3. Si ya tienes el APK 1.2.0, sáltate este paso. Si usas un APK anterior, instala [Pulso.apk 1.2.0](https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.4.0/Pulso.apk) sobre la versión anterior. Si Android te pregunta, elige **Actualizar**. No desinstales Pulso ni borres sus datos.
4. Abre Pulso en Android. Se conserva la vinculación y el móvil recibe los iconos de los botones que ya tenías.

Si todavía usas la versión 1.0 en uno de los dispositivos, seguirás viendo los símbolos en el móvil.

## Idioma

Pulso empieza en español. Puedes usar el editor en español y el móvil en inglés, o al revés. El cambio es inmediato y se recuerda en cada dispositivo.

- **En Windows**, abre el selector del globo junto al botón de conexión y elige **English** o **Español**.
- **En Android**, elige el idioma debajo de **Conectar**. Si ya estás conectado, toca la rueda dentada y elige **Idioma → English**. Para volver, pulsa **Language → Español**.

| Windows | Android |
| :---: | :---: |
| [![Selector de idioma arriba a la derecha, en el editor](img/inicio-pc.png)](img/inicio-pc.png) | [![Selector de idioma en los ajustes de Android](img/idioma.png)](img/idioma.png) |

Al cambiar a inglés, **Inicio** pasa a llamarse **Home** y **Recorte** se muestra como **Snipping Tool**. Tu panel, tus nombres personalizados y los atajos se mantienen. En paneles antiguos, Pulso reconoce los botones de serie por su nombre y su acción. Para ver los nombres traducidos en el móvil, usa la versión 1.2.0 o posterior en ambos dispositivos.

## Vinculación

1. Conecta el móvil al wifi de casa. El PC puede usar ese wifi o un cable conectado al mismo router.
2. En la ventana **Vincular móvil** de Windows, busca la IP. Si aparecen varias redes, elige la que comparte el móvil.
3. Escribe esa IP en Android, incluidos los puntos, y toca **Conectar**. No añadas un puerto ni el prefijo `http://`.
4. Compara los ocho caracteres en ambos dispositivos. Solo si coinciden y has iniciado tú la conexión, pulsa **Coincide, vincular** en Windows.

| Pantalla del PC | Pantalla de Android |
| :---: | :---: |
| [![Windows muestra el código de prueba y los botones para aceptar o rechazar](img/vincular-pc.png)](img/vincular-pc.png) | [![Android muestra los mismos ocho caracteres](img/vincular-android.png)](img/vincular-android.png) |

*Capturas de una sesión de prueba ya cerrada. Tu código será distinto. Pulsa una imagen para ampliarla.*

Cuando aparezca **Conectado**, toca **Calculadora** en la página **Inicio** del móvil. La calculadora se abrirá en Windows. Pulso recuerda el equipo para la próxima vez.

[![Inicio en Android con los iconos de Steam, VS Code, Calculadora y Recorte](pulso-android.png)](pulso-android.png)

## Botones

### Mover botones entre páginas

En Windows, arrastra un botón de tu panel y mantenlo un instante sobre el nombre de otra página. Cuando cambie la cuadrícula, sigue arrastrando hasta la posición que quieras. También puedes mantener el botón sobre una flecha lateral para recorrer varias páginas. Pulsa **Esc** antes de soltar para cancelar.

| Dónde sueltas el botón | Qué hace Pulso |
| --- | --- |
| Un hueco libre | Mueve el botón y deja vacío su sitio anterior. |
| Otro botón | Intercambia los dos botones, aunque estén en páginas distintas. |
| El nombre de una página | Ocupa el primer hueco libre. Si está llena, te deja elegir el intercambio o cancelar. |
| El **+** de las pestañas | Crea una página y coloca el botón en la primera posición. El límite es de 12 páginas. |

En este ejemplo, arrastras **Explorador** desde **Inicio** hasta la pestaña **Edición**. Al soltarlo sobre **Guardar**, los dos cambian de sitio.

| Antes de soltar | Después del intercambio |
| :---: | :---: |
| [![Guardar aparece resaltado en ámbar](img/mover.png)](img/mover.png) | [![Explorador en la segunda fila de Edición](img/intercambio.png)](img/intercambio.png) |

El botón conserva su nombre, icono, color y acción. Pulso guarda la nueva distribución y la envía al móvil vinculado.

<details>
<summary><strong>¿Qué veo si suelto el botón en una pestaña llena?</strong></summary>

Al soltar **Explorador** en la pestaña **Accesos**, Pulso muestra sus doce botones. Haz clic en el que quieras enviar a **Inicio** a cambio de **Explorador**. Si prefieres dejar el panel como estaba, pulsa **Cancelar**.

[![Selector para intercambiar Explorador con un botón de la página Accesos](img/pagina-llena.png)](img/pagina-llena.png)

</details>

### Arrastrar accesos

Abre el editor de Windows y deja a la vista el escritorio o el Explorador de archivos. Arrastra un acceso directo hasta el panel. Cuando aparezca **Soltar aquí**, suelta el ratón. El botón se guarda y se sincroniza automáticamente.

[![Arrastrar el acceso de un juego al cuarto hueco de la primera fila](img/soltar.png)](img/soltar.png)

| Dónde sueltas el acceso | Qué hace Pulso |
| --- | --- |
| Un **+** vacío del panel | Coloca el botón en esa posición. |
| El **+** junto a las páginas | Usa el primer hueco libre de la página actual. Si está llena, crea una página de aplicaciones. |
| Un botón ocupado | Te muestra los dos nombres y te pide confirmación antes de reemplazarlo. |

También puedes mantener un acceso de Windows sobre una pestaña o una flecha lateral para ir a otra página antes de soltarlo.

Puedes arrastrar hasta doce elementos juntos. El primero va a la posición elegida y el resto ocupa huecos libres. Si no caben y se ha alcanzado el límite de doce páginas, el grupo se queda sin añadir. Puedes volver a intentarlo en otra página.

[![Android muestra League of Legends en la cuarta posición con su icono](img/soltar-android.png)](img/soltar-android.png)

**Para juegos con lanzador**, arrastra el acceso directo del juego, por ejemplo `League of Legends.lnk`. Pulso conserva la ruta de ese acceso para que Windows aplique los argumentos del lanzador. El juego se abre cuando tocas el botón. Si mueves o borras el acceso, vuelve a elegirlo en el editor.

También puedes arrastrar accesos `.url`, ejecutables, archivos y carpetas locales. Pulso acorta los nombres de más de 24 caracteres para que quepan en el botón. Puedes cambiarlos después.

### Abrir un programa instalado

1. En Windows, selecciona el botón que quieras cambiar. Para conservar los que ya tienes, pulsa **+** junto a las pestañas, crea una página y elige una posición vacía.
2. En **Acción**, selecciona **Programa, archivo o carpeta**.
3. Pulsa **Buscar en Inicio y Escritorio**. Escribe el nombre del programa y elígelo. Si no aparece, usa **Archivo** para seleccionar el ejecutable o un acceso directo. Para abrir una carpeta, pulsa **Carpeta**.
4. Revisa el nombre y el icono que ha encontrado Windows, elige un color y pulsa **Guardar**. Prueba el botón en el móvil.

En este panel, **Unity Hub** y **Git Bash** abren programas del PC, **Documentos** abre una carpeta y **Drive** abre la web en el navegador.

[![Página Accesos con programas del PC, carpetas y webs](img/accesos.png)](img/accesos.png)

Los accesos dependen del equipo. Si mueves o desinstalas un programa, tendrás que volver a elegir la ruta de ese botón.

### Iconos

El editor y el móvil muestran el icono que Pulso encuentra en el PC. Al cambiar el color, cambia el fondo del botón y el logotipo mantiene sus colores. Si Windows no proporciona una imagen, se muestra un símbolo.

- Para elegir otro dibujo, pulsa el icono junto a **Nombre**, selecciona un símbolo y pulsa **Guardar**.
- Para recuperar el original, abre el mismo selector, pulsa **Usar el icono de Windows** y guarda. En los accesos web compatibles aparece **Usar el icono del sitio**.

![Selector del editor con la opción Usar el icono de Windows y la colección de símbolos](img/iconos.png)

Pulso incluye los logotipos de YouTube, Spotify, GitHub, Gmail, Google Calendar, Google Drive y ChatGPT. Las demás webs pueden usar un símbolo de la colección. El botón **Navegador** de Inicio usa el icono del navegador predeterminado cuando está disponible.

Las imágenes de los botones se envían al móvil vinculado por la red local. Las rutas de los programas se quedan en Windows. Pulso puede mostrar estos iconos sin consultar las páginas web.

### Enviar una combinación de teclas

En **Atajo de teclado**, escribe la combinación o usa **Capturar atajo**. Por ejemplo, con `Ctrl+Shift+T` puedes volver a abrir la última pestaña cerrada en navegadores compatibles.

![Editor de Windows al configurar Reabrir pestaña](img/editor.png)

Pulsa **Guardar**. El móvil recibirá el cambio en unos segundos. Deja activa en el PC la ventana que debe recibir las teclas. Al pulsar **Probar** en Windows, Pulso se minimiza para enviar la combinación a la ventana anterior.

![Botón Reabrir pestaña sincronizado en la primera fila del móvil](img/atajo.png)

### Controlar el audio

Desliza hasta **Multimedia**. Puedes mantener pulsados **Subir volumen** y **Bajar volumen** para repetir la acción. Para llevar un control a otra página, elige una tecla en esa página y selecciona **Control multimedia**.

![Página Multimedia con controles de reproducción y volumen](img/multimedia.png)

### Organizar el panel

- **Orden.** Arrastra un botón sobre otro en el editor para intercambiar sus posiciones.
- **Páginas.** Pulsa **+** para crear una página. Usa **Editar página** para cambiarle el nombre o eliminarla. Cada página contiene 12 posiciones y puedes tener hasta 12 páginas.
- **Pantalla.** En Android, abre la rueda dentada para cambiar la vibración o mantener la pantalla encendida. El panel se adapta a la orientación del móvil.
- **Cierre.** Cerrar la ventana de Windows deja Pulso en la bandeja del sistema. Haz doble clic en el icono para volver al editor o clic derecho y **Salir** para cerrar la aplicación.

### El móvil en vertical

Al girar el móvil, los doce botones pasan de cuatro columnas a tres. Se conserva el orden de lectura. Por ejemplo, **Steam** pasa del final de la primera fila al principio de la segunda. Toca las flechas para cambiar de página o el nombre de la página para ver la lista.

<p align="center">
  <a href="pulso-android.png"><img src="pulso-android.png" width="70%" alt="Inicio en horizontal, con cuatro columnas"></a>
  &nbsp;
  <a href="img/vertical.png"><img src="img/vertical.png" width="22%" alt="Inicio en vertical, con tres columnas"></a>
</p>

[Ver las cinco páginas y el editor de Windows](../README.md#galería)

## Cambiar de equipo

**Para cambiar de móvil**, pulsa el estado de conexión en Windows y luego **Desvincular**. En el móvil antiguo, abre la rueda dentada y elige **Olvidar equipo**. Vuelve a [vincular](#vinculación) el nuevo Android. Pulso admite un móvil a la vez.

**Para cambiar de PC**, guarda primero tus cambios y sal de Pulso desde la bandeja. Copia `%LOCALAPPDATA%\Pulso\panel.json` como respaldo. En el nuevo PC abre Pulso una vez y ciérralo del todo. Si ya hay un panel, guarda una copia antes de colocar tu archivo en la misma ruta. Vuelve a abrir la aplicación, revisa los accesos a archivos y vincula el móvil de nuevo.

El panel puede contener rutas de archivos y direcciones web privadas. No lo publiques en incidencias. Deja los archivos `.dat` de identidad y vinculación en su equipo de origen.

## Si no conecta

| Síntoma | Qué revisar |
| --- | --- |
| No aparece una IP | Comprueba que el PC esté conectado al router. Vuelve a pulsar **Vincular móvil**. |
| La conexión caduca | Inicia de nuevo la vinculación. Dispones de tres minutos para conectarte. |
| El móvil no encuentra el PC | Comprueba la IP y evita el wifi de invitados. Revisa el permiso del cortafuegos para Pulso en tu red de confianza. Pulso usa TCP 42573 en la subred local. No hace falta abrir puertos en el router. |
| Ha cambiado la IP | Pulsa **Pausar** y **Reanudar** desde el estado de conexión de Windows. En Android usa **Cambiar IP** e introduce la nueva dirección. |
| No se puede verificar el PC | Revisa la hora y la fecha del móvil. Si cambiaste de PC, vuelve a vincular ambos dispositivos. |
| El móvil conecta, pero el atajo no responde | Desbloquea el PC y activa la ventana correcta. Comprueba el atajo con el teclado. Algunos programas ejecutados como administrador pueden ignorarlo. |

Si el problema continúa, [abre una incidencia](https://github.com/SergioCarboFerreiro/Pulso/issues/new) e indica la versión de Windows y Android, el botón que intentaste usar y el mensaje de error. Oculta las IP, los códigos de vinculación y las rutas personales de cualquier captura.
