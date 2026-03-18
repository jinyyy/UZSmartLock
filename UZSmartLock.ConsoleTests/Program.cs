using System;
using System.Collections.Generic;
using UZSmartLock.Core;

Console.WriteLine("Starte UZSmartLock Architektur-Tests (AAA-Pattern)...");
Console.WriteLine("--------------------------------------------------\n");

var service = new AccessControlService();
int passed = 0;
int failed = 0;

// =========================================================
// TEST 1: Standard-Nutzer öffnet Tür bei vollem Akku
// =========================================================

// 1. ARRANGE (Vorbereiten der Testdaten)
var schloss1 = new SmartLock { Id = "L1", BatteryLevel = 80 };
var nutzer1 = new User { Id = "U1", Role = UserRole.Standard };

// 2. ACT (Ausführen der eigentlichen Logik)
var result1 = service.TryUnlock(schloss1, nutzer1);

// 3. ASSERT (Prüfen, ob das Ergebnis wie erwartet ist)
if (result1.IsSuccess == true)
{
    Console.WriteLine("✅ Test 1 Bestanden: Zugriff gewährt.");
    passed++;
}
else
{
    Console.WriteLine("❌ Test 1 Fehlgeschlagen!");
    failed++;
}


// =========================================================
// TEST 2: Standard-Nutzer wird bei kritischem Akku blockiert
// =========================================================

// 1. ARRANGE
var schloss2 = new SmartLock { Id = "L2", BatteryLevel = 4 };
var nutzer2 = new User { Id = "U2", Role = UserRole.Standard };

// 2. ACT
var result2 = service.TryUnlock(schloss2, nutzer2);

// 3. ASSERT
if (result2.IsSuccess == false && result2.ErrorMessage.Contains("Akku kritisch"))
{
    Console.WriteLine("✅ Test 2 Bestanden: Schutz vor Einsperrung greift.");
    passed++;
}
else
{
    Console.WriteLine("❌ Test 2 Fehlgeschlagen!");
    failed++;
}


// =========================================================
// TEST 3: Admin-Nutzer darf bei kritischem Akku (Notöffnung) rein
// =========================================================

// 1. ARRANGE
var schloss3 = new SmartLock { Id = "L3", BatteryLevel = 2 };
var admin = new User { Id = "A1", Role = UserRole.Admin };

// 2. ACT
var result3 = service.TryUnlock(schloss3, admin);

// 3. ASSERT
if (result3.IsSuccess == true)
{
    Console.WriteLine("✅ Test 3 Bestanden: Admin-Notöffnung erfolgreich.");
    passed++;
}
else
{
    Console.WriteLine("❌ Test 3 Fehlgeschlagen!");
    failed++;
}


// =========================================================
// TEST 4: Pub/Sub Gateway empfängt Batterie-Update
// =========================================================
Console.WriteLine("\n--- Starte Pub/Sub IoT Tests ---");

// 1. ARRANGE
var fakeBroker = new FakeBroker();
var gateway = new IoTGatewayService(fakeBroker);
string topic = "uz/locks/L-999/telemetry";
string payload = "{\"battery\": 15}";

// 2. ACT
fakeBroker.SimulateHardwareMessage(topic, payload);

// 3. ASSERT
if (gateway.KnownLocks.ContainsKey("L-999") && gateway.KnownLocks["L-999"].BatteryLevel == 15)
{
    Console.WriteLine("✅ Test 4 Bestanden: Gateway hat Akku auf 15% aktualisiert.");
    passed++;
}
else
{
    Console.WriteLine("❌ Test 4 Fehlgeschlagen!");
    failed++;
}

Console.WriteLine("\n--------------------------------------------------");
Console.WriteLine($"Ergebnis: {passed} von {passed + failed} Tests bestanden.");


class FakeBroker : IMessageBroker
{
    private Action<string, string>? _onMessageCallback;

    public void Subscribe(string topicFilter, Action<string, string> onMessageReceived)
    {
        _onMessageCallback = onMessageReceived;
    }

    public void Publish(string topic, string payload)
    {
        // Für diesen Test ignorieren wir Publish
    }

    public void SimulateHardwareMessage(string topic, string payload)
    {
        _onMessageCallback?.Invoke(topic, payload);
    }
}