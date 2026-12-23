<p align="center">
  <img src="docs/img/pulso-1.1.png" width="100%" alt="Pulso · Controla Windows desde tu Android. Vista del panel de doce botones.">
</p>

<p align="center">
  <a href="https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.4.0/Pulso.exe"><img src="docs/img/windows.png" width="296" alt="Descargar Pulso.exe para Windows x64"></a>
  &nbsp;
  <a href="https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.4.0/Pulso.apk"><img src="docs/img/android.png" width="296" alt="Descargar Pulso.apk para Android 4.4 o posterior"></a>
</p>

<p align="center">
  <a href="https://github.com/SergioCarboFerreiro/Pulso/releases/tag/v1.4.0">v1.4.0</a> &nbsp; · &nbsp;
  <a href="docs/ENGLISH.md">English guide</a> &nbsp; · &nbsp;
  <a href="#galería">Galería</a> &nbsp; · &nbsp;
  <a href="docs/GUIA.md">Guía visual</a> &nbsp; · &nbsp;
  <a href="#preguntas-frecuentes">Ayuda</a> &nbsp; · &nbsp;
  <a href="docs/SDK.md">SDK .NET</a>
</p>

**Pulso convierte un móvil o una tableta Android en un panel de atajos para Windows.** Deja el móvil al lado del teclado y toca un botón para abrir una carpeta, pausar la música o hacer un recorte de pantalla. Edita los botones en el PC y verás los cambios en el móvil.

**Español o inglés.** Elige el idioma en la barra superior de Windows y en la rueda dentada de Android. Cada dispositivo recuerda tu elección. [Cómo cambiar el idioma](docs/GUIA.md#idioma) · [Switch to English](docs/ENGLISH.md#choose-your-language)

**Nuevo en Windows 1.4** · [Mueve botones entre páginas](#mueve-botones-entre-páginas) sin volver a crearlos. Si ya tienes el APK 1.2.0, [solo tienes que actualizar el EXE](docs/GUIA.md#actualizar-pulso).

## Conecta tu móvil

<a href="https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.4.0/Pulso.apk"><img align="right" width="135" src="docs/img/qr-android-1.4.png" alt="Escanea este QR para descargar Pulso.apk desde GitHub"></a>

1. **En el PC**, abre [Pulso.exe](https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.4.0/Pulso.exe) y pulsa **Vincular móvil**.
2. **En Android**, escanea el QR o descarga [Pulso.apk](https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.4.0/Pulso.apk). Instálalo y abre Pulso.
3. Conecta ambos a **la misma red**. En el móvil, escribe la IP que muestra Windows y pulsa **Conectar**.
4. **Compara los ocho caracteres** de ambas pantallas. Si coinciden, pulsa **Coincide, vincular** en el PC.

Prueba el botón **Calculadora** de la página **Inicio**. Si se abre la calculadora de Windows, ya puedes usar el panel.

> [!NOTE]
> El QR descarga la aplicación de Android. La vinculación se hace dentro de Pulso. El EXE incluye .NET y puede aparecer como «Editor desconocido». Consulta los [requisitos y avisos de instalación](docs/GUIA.md#instalación).

## Mueve botones entre páginas

En el editor de Windows, **arrastra un botón hasta otra pestaña** y espera un instante sin soltarlo. Cuando aparezca la página, suéltalo en un hueco libre o encima de otro botón para intercambiarlos. También puedes pasar de página con las flechas laterales.

| 1. Lleva Explorador a la página Edición | 2. Suéltalo sobre Guardar |
| :---: | :---: |
| [![En Edición, Guardar se resalta en ámbar al arrastrar Explorador](docs/img/mover.png)](docs/img/mover.png) | [![Explorador ocupa su sitio y Guardar pasa a Inicio](docs/img/intercambio.png)](docs/img/intercambio.png) |

**¿Te vale cualquier hueco?** Suelta el botón directamente en el nombre de la página. Si está llena, Pulso te deja elegir qué botón intercambiar. [Ver todas las opciones](docs/GUIA.md#mover-botones-entre-páginas)

## Arrastra un acceso directo

Arrastra un juego o programa desde el escritorio hasta un **+** vacío del editor. Pulso guarda el botón automáticamente. En este ejemplo, **League of Legends** aparece en la cuarta posición del móvil.

| 1. Suelta el acceso en Windows | 2. Toca el botón en Android |
| :---: | :---: |
| [![El cuarto hueco de la primera fila muestra Soltar aquí](docs/img/soltar.png)](docs/img/soltar.png) | [![El botón de League of Legends aparece con el logotipo del juego](docs/img/soltar-android.png)](docs/img/soltar-android.png) |

También puedes soltar hasta **12 accesos** sobre el **+** junto a las pestañas. Conserva los accesos originales en su ubicación. [Cómo se colocan los botones](docs/GUIA.md#arrastrar-accesos)

## Galería

Estas capturas muestran las cinco páginas de un panel de ejemplo y su editor en Windows. **Pulsa una imagen para ampliarla.**

| Inicio | Accesos |
| :---: | :---: |
| [![Inicio con Steam, VS Code y Calculadora](docs/pulso-android.png)](docs/pulso-android.png) | [![Accesos a programas, carpetas y servicios web](docs/img/accesos.png)](docs/img/accesos.png) |
| Abre **Steam** o haz un **Recorte**. | Entra en **Drive** o abre **Documentos**. |
| **Multimedia** | **Edición** |
| [![Multimedia con Spotify y YouTube](docs/img/multimedia.png)](docs/img/multimedia.png) | [![Atajos de copiar, pegar, deshacer y guardar](docs/img/edicion.png)](docs/img/edicion.png) |
| Mantén pulsado **Bajar volumen**. | Toca **Deshacer** en la aplicación activa. |
| **Ventanas** | **Editor de Windows** |
| [![Mover, maximizar y cambiar de ventana](docs/img/ventanas.png)](docs/img/ventanas.png) | [![Editor de Windows con el atajo de Recorte](docs/img/inicio-pc.png)](docs/img/inicio-pc.png) |
| Acopla la ventana con **Izquierda**. | Asigna **Win + Shift + S** a **Recorte**. |

[Ver el panel en vertical](docs/GUIA.md#el-móvil-en-vertical) · [Cambiar un icono](docs/GUIA.md#iconos) · [Comparar los códigos de vinculación](docs/GUIA.md#vinculación)

## Personaliza el panel

Empiezas con **5 páginas y 60 botones**. Desliza el dedo para cambiar de página. En Windows, arrastra los botones para ordenarlos o pulsa **+** para crear una página nueva.

| Acción en el editor | Qué puedes hacer con un toque |
| --- | --- |
| Programa, archivo o carpeta | Abrir un juego, un documento o la carpeta Descargas. |
| Atajo de teclado | Hacer un recorte con <kbd>Win</kbd> + <kbd>Shift</kbd> + <kbd>S</kbd>. |
| Página web | Ir al calendario o a una lista de reproducción. |
| Control multimedia | Pausar, silenciar o pasar a la pista siguiente. |

### Reconoce tus aplicaciones de un vistazo

En el editor, elige **Programa, archivo o carpeta → Buscar en Inicio y Escritorio**. Al seleccionar un programa, Pulso lee su icono en tu PC. Pulsa **Guardar** y aparecerá también en el móvil.

Puedes [elegir un símbolo o recuperar el icono original](docs/GUIA.md#iconos). Los programas y sus iconos dependen de cada equipo.

### Un botón para reabrir una pestaña cerrada

1. En Windows, selecciona un botón y escribe **Reabrir pestaña** en **Nombre**.
2. En **Acción**, elige **Atajo de teclado**. Escribe `Ctrl+Shift+T` en **Combinación**.
3. Selecciona un icono y un color. Pulsa **Guardar**.
4. Vuelve al navegador en el PC y toca el nuevo botón en Android. El atajo se envía a la ventana activa.

![Editor de Windows con el botón Reabrir pestaña seleccionado y la combinación Ctrl+Shift+T](docs/img/editor.png)

<details>
<summary><strong>Ver el mismo botón en Android</strong></summary>

El nuevo botón aparece arriba a la derecha, en la misma posición que elegiste en el editor.

![Panel de Android con Reabrir pestaña en la primera fila](docs/img/atajo.png)

</details>

## Preguntas frecuentes

<details>
<summary><strong>¿De dónde salen los programas del panel?</strong></summary>

Pulso busca accesos directos en el menú Inicio y en el escritorio de cada PC. Algunos botones cambian según los programas que encuentra. Elige **Programa, archivo o carpeta → Buscar en Inicio y Escritorio** para escoger otro. Si no aparece, pulsa **Archivo** y selecciónalo manualmente.

</details>

<details>
<summary><strong>¿Qué hago si el móvil no conecta?</strong></summary>

Comprueba que ambos dispositivos están en la misma red de confianza, que no usas una red de invitados y que la IP coincide. Si han pasado tres minutos, vuelve a pulsar **Vincular móvil**. Consulta la [guía de conexión](docs/GUIA.md#si-no-conecta) para revisar el cortafuegos o un cambio de IP.

</details>

<details>
<summary><strong>¿Tengo que dejar el editor abierto?</strong></summary>

Puedes cerrar la ventana y seguir usando los botones. Pulso se queda junto al reloj de Windows. El PC debe permanecer encendido y desbloqueado. Para salir del todo, haz clic derecho en el icono y selecciona **Salir**.

</details>

<details>
<summary><strong>¿Puedo cambiar de móvil o guardar mis botones?</strong></summary>

Pulso admite un móvil a la vez. Usa **Desvincular** en el PC y **Olvidar equipo** en Android. Para conservar tus botones, guarda una copia de `%LOCALAPPDATA%\Pulso\panel.json`. [Cómo cambiar de equipo y restaurar el panel](docs/GUIA.md#cambiar-de-equipo).

</details>

## Para desarrolladores

El repositorio contiene **Pulso SDK para .NET 8 y .NET 10** y un contador que funciona sin teléfono. Las dos aplicaciones listas para usar se descargan desde [Releases](https://github.com/SergioCarboFerreiro/Pulso/releases/tag/v1.4.0).

[Guía del SDK](docs/SDK.md) · [Paquete NuGet](https://github.com/SergioCarboFerreiro/Pulso/releases/tag/v0.1.0) · [Ejemplo en C#](examples/Contador) · [Protocolo](docs/PROTOCOLO.md) · [182 iconos](docs/ICONOS.md)

El SDK y el ejemplo se ofrecen bajo [licencia MIT](LICENSE). Consulta los [avisos de terceros](docs/THIRD-PARTY-NOTICES.txt) de las aplicaciones.
