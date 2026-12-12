#include <Arduino.h>

// NodeMCU / Wemos D1 mini: built-in LED is usually active-low.
void setup()
{
    pinMode(LED_BUILTIN, OUTPUT);
    Serial.begin(115200);
    Serial.println("MikroIDE ESP8266 Blink");
}

void loop()
{
    digitalWrite(LED_BUILTIN, LOW);
    Serial.println("LED ON");
    delay(500);

    digitalWrite(LED_BUILTIN, HIGH);
    Serial.println("LED OFF");
    delay(500);
}
