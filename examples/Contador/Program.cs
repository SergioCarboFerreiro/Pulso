using System.Net;
using Pulso.Sdk;

int total = 0;
PulsoDeck Layout() => new(new PulsoPage($"Total {total}",
    new PulsoButton("plus1", "Sumar 1", "plus", PulsoColor.Lime, repeat: true),
    new PulsoButton("minus1", "Restar 1", "minus", PulsoColor.Coral, repeat: true),
    new PulsoButton("plus10", "Sumar 10", "arrow-up", PulsoColor.Blue),
    new PulsoButton("reset", "Reiniciar", "rotate-ccw", PulsoColor.Amber)));

void OnPress(PulsoPress press)
{
    total = press.Id switch
    {
        "plus1" => total + 1,
        "minus1" => total - 1,
        "plus10" => total + 10,
        "reset" => 0,
        _ => total
    };
    Console.WriteLine($"{press.Button.Label} → {total}");
}

// Run exactly the same application logic locally, without a phone or an open port.
if (args.Length == 0)
{
    Console.WriteLine("Simulación local · 1 sumar · 2 restar · 3 sumar diez · 4 reiniciar · q salir");
    while (Console.ReadLine() is { } line && line != "q")
    {
        if (int.TryParse(line, out int key) && Layout().Resolve(0, key - 1) is { } press)
            OnPress(press);
    }
    return;
}

if (args is not ["--listen", var ip] || !IPAddress.TryParse(ip, out var address))
{
    Console.WriteLine("Uso: dotnet run --project examples/Contador -- --listen <IPv4>");
    foreach (var local in PulsoServer.LocalAddresses()) Console.WriteLine(local);
    return;
}

await using var server = new PulsoServer(Layout(), "Contador");
TaskCompletionSource<string>? input = null;
server.ConfirmPairingAsync = async (request, cancel) =>
{
    var answer = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
    Interlocked.Exchange(ref input, answer);
    try
    {
        Console.WriteLine($"Código del servidor: {request.Code}. Comprueba que coincide y escribe el código del móvil.");
        var entered = await answer.Task.WaitAsync(cancel);
        return string.Equals(entered.Replace(" ", ""), request.Code, StringComparison.OrdinalIgnoreCase);
    }
    finally { Interlocked.CompareExchange(ref input, null, answer); }
};
server.Paired += () => Console.WriteLine("Dispositivo vinculado.");
server.Error += ex => Console.Error.WriteLine(ex.Message);
server.ButtonPressed += press =>
{
    OnPress(press);
    server.UpdateDeck(Layout());
};
server.OpenPairing();
var endpoint = server.Start(address);
Console.WriteLine($"Escuchando en {endpoint}. Tienes 3 minutos para vincular. Pulsa q y Enter para salir.");
Console.WriteLine("Esta demostración usa una identidad temporal. Al terminar, olvida el equipo en el cliente de prueba.");
while (Console.ReadLine() is { } line && line != "q")
{
    Volatile.Read(ref input)?.TrySetResult(line.Trim());
}
