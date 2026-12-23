[Pulso](../README.md) · [Guía en español](GUIA.md) · [Release notes and checksums](https://github.com/SergioCarboFerreiro/Pulso/releases/tag/v1.4.0)

# Pulso for Windows and Android

Turn an Android phone or tablet into a shortcut panel for your PC. Tap a button to open an app, run a keyboard shortcut or control playback. Windows runs the action. The phone displays the buttons.

[**Download for Windows x64**](https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.4.0/Pulso.exe) &nbsp; · &nbsp; [**Download for Android 4.4 or later**](https://github.com/SergioCarboFerreiro/Pulso/releases/download/v1.4.0/Pulso.apk)

[![Pulso on Android with app icons and media controls](img/android-en.png)](img/android-en.png)

## Choose your language

Pulso starts in Spanish. You can switch each device independently. Each remembers your choice.

- **Windows** — Select **English** from the globe menu at the top right.
- **Android** — Tap **English** below **Conectar** on the pairing screen. Already connected? Tap the gear, then **Idioma → English**.

Your custom names stay as you wrote them. Use version 1.2.0 or later on both devices for English names on the built-in pages and buttons.

| Windows editor | Android pairing screen |
| :---: | :---: |
| [![Language menu in the top bar](img/editor-en.png)](img/editor-en.png) | [![English selected below Connect](img/setup-en.png)](img/setup-en.png) |

## Connect your phone

1. Open **Pulso.exe** on your PC. The app includes .NET. If needed, install [Microsoft WebView2 Runtime](https://developer.microsoft.com/en-us/microsoft-edge/webview2/#download). Windows may show “Unknown publisher” because the EXE is unsigned.
2. Install **Pulso.apk** on Android. You may need to allow your browser or file manager to install the APK. You can turn that permission off afterwards.
3. Connect both devices to the same trusted network. Your PC can use Ethernet. Select **Pair phone** in Windows.
4. Enter the IP address shown by Pulso on your PC and tap **Connect** on Android. Check that the eight characters on both screens match before confirming on the PC.
5. On the **Home** page, tap **Calculator**. Windows should open the calculator.

## Move buttons between pages

In the Windows editor, **drag a button over another page tab** and hold it there briefly. When the grid changes, drop it in an empty slot to move it, or onto another button to swap them. Hold over a side arrow to browse several pages. Press **Esc** before dropping to cancel.

[![File Explorer hovers over Save on the Editing page](img/move-en.png)](img/move-en.png)

- Drop directly on a tab to use its first free slot. If the page is full, choose a button to swap or click **Cancel**.
- Drop on the **+** next to the tabs to move the button to a new page. A panel can have up to 12 pages.
- Pulso keeps the name, icon, color and action, then saves the layout and sends it to your paired phone.

## Drag a shortcut onto the panel

Drag a Windows desktop shortcut onto an empty **+** in the editor. Release it when you see **Drop here**. Pulso saves the name, icon and shortcut automatically. Tap the new button on Android to open the app.

[![Drop a Windows shortcut onto the highlighted slot](img/drop-en.png)](img/drop-en.png)

Hold a shortcut over another tab or a side arrow to switch pages before dropping it. Drop up to 12 items onto the **+** next to the page tabs to fill available slots. Pulso creates another page if needed and asks before replacing an occupied button. Keep the original shortcuts in place so Windows can use their launch settings.

## Customize your panel

In Windows, select a button, choose **Program, file or folder** and click **Search Start and Desktop**. Pick an app and click **Save**. Its Windows icon will appear on your phone if available. To pick a different symbol, click the icon next to **Name**.

[![Windows editor showing the Snipping Tool shortcut](img/editor-en.png)](img/editor-en.png)

For a keyboard shortcut, choose **Keyboard shortcut** and click **Record shortcut**. For example, assign **Ctrl+Shift+T** to a button, save it and return to your browser. Tap the button on Android to reopen a closed tab.

Swipe on the phone to switch pages. Drag buttons in Windows to rearrange them. Closing the editor leaves Pulso running in the system tray. Your PC must stay on and unlocked.

## Update an existing installation

Save your changes, right-click Pulso in the Windows system tray and choose **Exit** or **Salir**. Replace the EXE and reopen it. If you already have Android 1.2.0, you are done. Otherwise, install the APK over the previous version on the same phone. Keep the existing app data to preserve pairing.

If you cannot connect, check that both devices are on the same network, that the IP address is current and that the Windows firewall allows Pulso on your trusted network. Guest Wi-Fi may prevent devices from communicating.
