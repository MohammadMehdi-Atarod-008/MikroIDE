#include <Arduino.h>
#include <ESP8266WiFi.h>
#include <PubSubClient.h>

const char* WIFI_SSID = "YOUR_WIFI_NAME";
const char* WIFI_PASSWORD = "YOUR_WIFI_PASSWORD";
const char* MQTT_HOST = "192.168.1.10";
const uint16_t MQTT_PORT = 1883;

WiFiClient wifiClient;
PubSubClient mqtt(wifiClient);
unsigned long lastPublish = 0;

void connectMqtt()
{
    while (!mqtt.connected())
    {
        String clientId = "MikroIDE-ESP8266-" + String(ESP.getChipId(), HEX);
        if (mqtt.connect(clientId.c_str())) mqtt.publish("mikroide/status", "online", true);
        else delay(2000);
    }
}

void setup()
{
    Serial.begin(115200);
    WiFi.begin(WIFI_SSID, WIFI_PASSWORD);
    while (WiFi.status() != WL_CONNECTED) delay(300);
    mqtt.setServer(MQTT_HOST, MQTT_PORT);
}

void loop()
{
    if (!mqtt.connected()) connectMqtt();
    mqtt.loop();
    if (millis() - lastPublish >= 5000)
    {
        lastPublish = millis();
        mqtt.publish("mikroide/uptime", String(millis() / 1000).c_str());
    }
}
