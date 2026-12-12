namespace MikroIDE.Models;

public sealed record BoardProfile(string Id, string Name, string Fqbn, string Family, string? DefaultPortSpeed = null)
{
    public override string ToString() => Name;

    public static IReadOnlyList<BoardProfile> All { get; } = new[]
    {
        new BoardProfile("nodemcu", "NodeMCU ESP8266", "esp8266:esp8266:nodemcuv2", "ESP8266", "115200"),
        new BoardProfile("d1mini", "Wemos D1 Mini", "esp8266:esp8266:d1_mini", "ESP8266", "115200"),
        new BoardProfile("generic8266", "Generic ESP8266 Module", "esp8266:esp8266:generic", "ESP8266", "115200"),
        new BoardProfile("esp01", "ESP-01 (1MB)", "esp8266:esp8266:esp01_1m", "ESP8266", "115200"),
        new BoardProfile("esp32", "ESP32 DevKit", "esp32:esp32:esp32", "ESP32", "115200"),
        new BoardProfile("uno", "Arduino Uno", "arduino:avr:uno", "AVR", "115200"),
        new BoardProfile("nano", "Arduino Nano", "arduino:avr:nano", "AVR", "115200"),
        new BoardProfile("mega", "Arduino Mega 2560", "arduino:avr:mega", "AVR", "115200"),
        new BoardProfile("pico", "Raspberry Pi Pico", "rp2040:rp2040:rpipico", "RP2040", "115200")
    };
}
