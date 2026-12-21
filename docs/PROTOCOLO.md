# Protocolo de Pulso v1

El cliente envía solicitudes y espera una respuesta antes de enviar la siguiente. La conexión es TCP sobre TLS 1.2 o 1.3. El cliente Android usa TLS 1.2 y el puerto 42573. Cada mensaje es un objeto JSON UTF-8 terminado en un salto de línea LF. El servidor admite hasta 1024 bytes por solicitud, incluido el salto. El diseño enviado al móvil se limita a 98 304 bytes.

El servidor escucha en la IPv4 privada seleccionada y admite conexiones de su subred. Para pruebas locales se puede usar 127.0.0.1. El puerto cero solicita un puerto temporal al sistema. La aplicación Android requiere el puerto predeterminado.

## Primera conexión

1. El programa anfitrión define una función de aprobación local y llama a `OpenPairing()`. La ventana predeterminada dura tres minutos.
2. El cliente comprueba la validez y la firma del certificado autofirmado. En esta primera sesión obtiene una copia del certificado en formato DER, genera 32 bytes aleatorios y envía el mensaje `pair`.
3. El servidor responde con `compare`. Ambos calculan SHA-256 sobre el certificado DER seguido de los 32 bytes del nonce. Muestran los cuatro primeros bytes en hexadecimal, en mayúsculas. El cliente calcula este código de forma independiente.
4. La persona compara ambos códigos y acepta o rechaza en el servidor. La aprobación dura como máximo 75 segundos, dentro de la ventana de vinculación.
5. Tras la aprobación, el servidor emite un token aleatorio de 32 bytes en Base64. El cliente almacena el token y la huella SHA-256 del certificado en almacenamiento privado, y confirma con `saved`.
6. El servidor registra el resumen del token y envía el panel. Si se rechaza la vinculación, responde con `denied` y cierra la sesión.

Los valores entre ángulos representan datos que debe producir cada extremo.

```json
{"type":"pair","name":"Cliente","nonce":"<32 bytes en Base64>"}
{"type":"compare"}
{"type":"approved","token":"<token en Base64>"}
{"type":"saved"}
```

## Reconexión

El cliente verifica la huella guardada antes de enviar el token. Ante un cambio de certificado debe interrumpir la conexión y solicitar una nueva vinculación manual. El servidor responde con `deck` si la sesión es válida o `denied` si el token no está autorizado.

```json
{"type":"login","token":"<token guardado>"}
```

## Panel y pulsaciones

El mensaje `deck` contiene `version`, `pc` y `pages`. Cada página tiene `name` y un array `tiles` de doce posiciones en orden de lectura. Cada posición describe una tecla visual. Los índices de color, de 0 a 7, corresponden a Lime, Blue, Amber, Coral, Violet, Teal, Pink y Silver.

```json
{"label":"Sumar 1","icon":"plus","color":0,"empty":false,"repeat":true}
```

Para enviar una pulsación el cliente utiliza los índices de página y posición empezando en cero, junto con la versión recibida. Cuando está inactivo, el cliente Android envía un `ping` cada 1,8 segundos. Diez segundos sin una línea completa cierran la sesión.

```json
{"type":"tap","version":"<versión actual>","page":0,"index":0}
{"type":"ping","version":"<versión actual>"}
```

- `ok` confirma la recepción. Los huecos, índices fuera del panel y pulsaciones separadas por menos de 60 ms se ignoran.
- `deck` reemplaza la vista si la versión ha cambiado. Una pulsación con una versión antigua no ejecuta la acción.
- `error` incluye un mensaje genérico si falla el manejador. La excepción completa se comunica localmente mediante el evento `Error`.

El cliente no decide qué comando ejecutar. El servidor resuelve la posición en su propia copia del panel. Consulta [las pruebas de integración](../tests/Pulso.Tests/ServerTests.cs) para ver una implementación mínima de un cliente de prueba local.

## Nombres en inglés en la aplicación 1.2

El editor de Windows puede enviar un campo opcional `nameEn` en cada página y `labelEn` en cada botón de serie. Un cliente configurado en inglés usa ese texto cuando existe. Si el campo falta o es nulo, conserva `name` o `label`. Los nombres personalizados se muestran tal como los escribió el usuario. Cambiar el idioma de la interfaz no cambia la versión del panel ni los índices de las pulsaciones.

## Iconos opcionales en la aplicación 1.1

El editor de Windows puede añadir el campo `art` a una tecla. Si contiene 64 dígitos hexadecimales en mayúsculas, identifica un PNG por su SHA-256. Los clientes que solo admiten `icon` pueden ignorarlo. El SDK 0.1.0 sigue enviando únicamente los símbolos de su catálogo.

Un cliente vinculado puede pedir una imagen que falte en su caché. Entrega la versión vigente del panel y el identificador de la tecla. Espera la respuesta antes de pedir la siguiente imagen y da prioridad a las pulsaciones.

```json
{"type":"icon","version":"<versión actual>","id":"<identificador art>"}
{"type":"icon","id":"<identificador art>","png":"<PNG en base64>"}
```

El editor acepta únicamente identificadores de imágenes del panel actual. Si la versión cambia, responde con el nuevo `deck`. El cliente de Android comprueba la huella y limita cada PNG a 40 KiB y a 96 × 96 píxeles. Mientras carga la imagen o si la descarta, utiliza el símbolo de `icon`.
