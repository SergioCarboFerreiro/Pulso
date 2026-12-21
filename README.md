# Pulso

Convierte un móvil o una tableta Android en un panel de atajos para Windows. Con un toque puedes abrir programas y carpetas, controlar la música o enviar una combinación de teclas a la ventana activa.

**[Descargar para Windows x64](https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.0.0/Pulso.exe)** · **[Descargar para Android](https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.0.0/Pulso.apk)** · [Versión 1.0.0](https://github.com/SergioCarboFerreiro/Pulso/releases/tag/v1.0.0)

![Panel de Pulso en Android con doce botones y cinco páginas](docs/pulso-android.png)

## Cómo empezar

1. **En Windows**, descarga y abre [Pulso.exe](https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.0.0/Pulso.exe). Pulsa **Vincular móvil**.
2. **En Android 4.4 o posterior**, descarga e instala [Pulso.apk](https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.0.0/Pulso.apk). Abre la aplicación.
3. **Conecta los dos equipos a la misma red de confianza**. El PC puede usar un cable de red. Escribe en el móvil la IP que aparece en el editor de Windows y pulsa **Conectar**.
4. **Compara los ocho caracteres** de ambas pantallas. Si coinciden, acepta la vinculación en Windows.

Pulso incluye cinco páginas con 60 botones. Los accesos a programas se buscan en el escritorio y el menú Inicio de cada PC. Para personalizar un botón, selecciónalo en Windows, elige el nombre, icono, color y acción y pulsa **Guardar**. Los cambios se reflejan en el móvil. Arrastra los botones para ordenarlos y desliza en el móvil para cambiar de página.

### Requisitos y ayuda

- El EXE para Windows x64 incluye .NET. Si el editor no se abre por falta de WebView2, instala [WebView2 Runtime de Microsoft](https://developer.microsoft.com/en-us/microsoft-edge/webview2/#download).
- Windows puede mostrar «Editor desconocido» porque el EXE no tiene firma de editor. El APK está firmado con la clave del proyecto y se instala fuera de Google Play. Puedes comprobar las sumas SHA-256 en la [página de descarga](https://github.com/SergioCarboFerreiro/Pulso/releases/tag/v1.0.0).
- Si el móvil no conecta, revisa la IP y el permiso del cortafuegos para Pulso en tu red de confianza. Evita las redes de invitados que aíslan los dispositivos. Vuelve a pulsar **Vincular móvil** si han pasado tres minutos.
- El PC debe permanecer encendido y desbloqueado. Cerrar la ventana deja Pulso en la bandeja del sistema. Para cerrarlo del todo, haz clic derecho en el icono junto al reloj y elige **Salir**.
- Solo se puede vincular un móvil a la vez. Para cambiarlo, usa **Desvincular** en Windows y **Olvidar equipo** en Android.

## Pulso SDK para desarrolladores

Crea un panel de botones desde C# y conecta cada pulsación con una función de tu aplicación. Pulso ofrece diseños de hasta 12 páginas, 12 posiciones por página, ocho colores y 182 identificadores de iconos. Puedes probar la lógica localmente o conectar un cliente compatible por la red local.

**.NET 8 y .NET 10** · **MIT** · [Descargar SDK](https://github.com/SergioCarboFerreiro/Pulso/releases/tag/v0.1.0) · [Ejemplo](examples/Contador) · [Protocolo](docs/PROTOCOLO.md) · [Iconos](docs/ICONOS.md)

El código del repositorio corresponde a la librería y al ejemplo de consola. Las aplicaciones de Windows y Android están en [GitHub Releases](https://github.com/SergioCarboFerreiro/Pulso/releases). Para usar los botones del móvil con el editor de Windows basta con las dos descargas del inicio.

## Prueba el contador en un minuto

Con el SDK de .NET 10 y Git instalados, ejecuta estos comandos.

```sh
git clone https://github.com/SergioCarboFerreiro/Pulso.git
cd Pulso
dotnet run --project examples/Contador
```

Escribe un número y pulsa **Enter**. La simulación funciona sin móvil ni conexión de red.

| Tecla | Acción | Total si sigues este orden |
| --- | --- | --- |
| 1 | Sumar uno | 1 |
| 3 | Sumar diez | 11 |
| 2 | Restar uno | 10 |
| 4 | Reiniciar | 0 |
| q | Salir | |

## Añade la librería a tu proyecto

Descarga `Pulso.Sdk.0.1.0.nupkg` desde [GitHub Releases](https://github.com/SergioCarboFerreiro/Pulso/releases/tag/v0.1.0). Guarda el archivo en una carpeta llamada `paquetes` dentro del proyecto que vaya a usarlo. Ejecuta este comando desde la carpeta que contiene el archivo de proyecto.

```sh
dotnet add package Pulso.Sdk --version 0.1.0 --source ./paquetes
```

Si has clonado el repositorio, también puedes añadir una referencia directa a [Pulso.Sdk.csproj](src/Pulso.Sdk/Pulso.Sdk.csproj). La librería solo depende de las API incluidas en .NET.

## Crea un panel

En este ejemplo el botón tiene un identificador local fijo. Puedes cambiar el texto, el color y el icono sin tener que cambiar la función que lo recibe.

```csharp
using Pulso.Sdk;

var deck = new PulsoDeck(
    new PulsoPage("Audio",
        new PulsoButton("play", "Reproducir", "play", PulsoColor.Lime),
        new PulsoButton("pause", "Pausa", "pause", PulsoColor.Amber),
        null,
        new PulsoButton("next", "Siguiente", "skip-forward", PulsoColor.Blue)));

if (deck.Resolve(page: 0, index: 1) is { } press)
    Console.WriteLine(press.Id); // pause

string json = deck.ToJson();
var copy = PulsoDeck.FromJson(json);
```

Los índices empiezan en cero. Las posiciones vacías se representan con `null`. Cada página se completa hasta doce posiciones y `Resolve` devuelve `null` cuando el índice está fuera del panel. El JSON de diseño conserva los identificadores. No contiene información de vinculación ni código ejecutable.

## Conecta un cliente

Con un cliente Pulso v1 disponible, ejecuta el mismo ejemplo en modo servidor. El primer comando muestra las IPv4 privadas detectadas. En el segundo, sustituye la IP de ejemplo por la del equipo que ejecuta la consola.

```sh
dotnet run --project examples/Contador -- --help
dotnet run --project examples/Contador -- --listen 192.168.1.20
```

1. Usa una red local de confianza. Si la dirección y el puerto ya están ocupados por otro servidor Pulso, cierra ese servidor o utiliza otra interfaz.
2. En un cliente de prueba sin vincular, introduce la IP del equipo. Dispones de tres minutos para iniciar la vinculación.
3. Comprueba los ocho caracteres en ambas pantallas. Si coinciden, introduce el código en la consola.
4. Toca un botón. El ejemplo imprime el total y actualiza la pestaña del cliente. Para cerrar la sesión, escribe `q` en la consola.

El ejemplo crea una identidad temporal. Tras cerrarlo, olvida ese equipo en el cliente de prueba antes de volver a vincularlo. Si ya tienes un dispositivo vinculado a otra aplicación, usa la simulación local o un cliente de pruebas independiente.

### Integración en tu aplicación

En [Program.cs](examples/Contador/Program.cs) encontrarás un ejemplo completo de aprobación manual. Estas son las operaciones principales.

| API | Uso |
| --- | --- |
| `PulsoServer.LocalAddresses()` | Enumerar direcciones privadas disponibles. |
| `new PulsoServer(deck, "Nombre")` | Crear la identidad y el diseño inicial. |
| `ConfirmPairingAsync` y `OpenPairing()` | Pedir autorización local y limitar el tiempo de vinculación. |
| `Start(address)` | Escuchar en una interfaz concreta, en el puerto TCP 42573. |
| `ButtonPressed` | Recibir el ID y la posición validados por el servidor. |
| `UpdateDeck(deck)` | Cambiar el diseño sin interrumpir la sesión. |
| `Paired`, `ExportState(password)` y `PulsoServer.Restore(...)` | Recordar la identidad del servidor y el dispositivo vinculado. |
| `ForgetDevice()` | Revocar el acceso del cliente actual. |
| `DisposeAsync()` | Desconectar al cliente y liberar el puerto. Usa `await using`. |

Los eventos se ejecutan en segundo plano. Los manejadores de pulsaciones deben ser breves. En aplicaciones gráficas, envía los cambios al hilo de la interfaz. Si usas `repeat: true`, el cliente puede repetir la pulsación mientras se mantiene el botón.

### Datos y límites

- Usa una lista de acciones conocidas en tu aplicación. Trata los identificadores de un diseño importado como datos y evita pasarlos a una consola de comandos.
- El servidor admite un cliente vinculado por identidad. La aprobación requiere comparar el código en las dos pantallas. No aceptes solicitudes automáticamente.
- Si guardas el estado, protégelo con los permisos de tu usuario y guarda la contraseña por separado. El certificado privado se exporta como PFX protegido por contraseña. El estado incluye también un resumen del token. No lo compartas ni lo subas a Git.
- Tras `ForgetDevice()`, elimina o reemplaza el estado guardado. Restaurar una copia anterior puede volver a autorizar a un dispositivo revocado.
- El panel admite títulos de hasta 20 caracteres y etiquetas de hasta 24. Los archivos del SDK se crean con `ToJson()`. El formato interno del editor de escritorio es distinto.

## Compila, prueba y empaqueta

Usa el SDK de .NET 10 desde la raíz del repositorio. La compilación genera la librería para .NET 8 y .NET 10. Las pruebas y el ejemplo se ejecutan en .NET 10.

```sh
dotnet build Pulso.sln -c Release
dotnet test tests/Pulso.Tests -c Release
dotnet pack src/Pulso.Sdk -c Release -o artifacts
```

Las pruebas usan una conexión TLS de bucle local con puertos temporales. No necesitan un teléfono ni una configuración de usuario.

## Licencia

El SDK y el ejemplo se ofrecen bajo [licencia MIT](LICENSE). Consulta los [avisos de componentes de terceros](docs/THIRD-PARTY-NOTICES.txt) de las aplicaciones.
