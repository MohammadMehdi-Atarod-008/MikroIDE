#include <Arduino.h>
#include <ESP8266WiFi.h>
#include <ESP8266WebServer.h>

const char* WIFI_SSID = "YOUR_WIFI_NAME";
const char* WIFI_PASSWORD = "YOUR_WIFI_PASSWORD";
ESP8266WebServer server(80);

void handleRoot()
{
    server.send(200, "text/html; charset=utf-8",
        "<!doctype html><html><meta charset='utf-8'><title>MikroIDE</title>"
        "<body><h1>MikroIDE ESP8266</h1><p>Web server is running.</p></body></html>");
}

void setup()
{
    Serial.begin(115200);
    WiFi.mode(WIFI_STA);
    WiFi.begin(WIFI_SSID, WIFI_PASSWORD);
    Serial.print("Connecting");
    while (WiFi.status() != WL_CONNECTED) { delay(300); Serial.print('.'); }
    Serial.println();
    Serial.print("IP: "); Serial.println(WiFi.localIP());
    server.on("/", HTTP_GET, handleRoot);
    server.begin();
}

void loop() { server.handleClient(); }
