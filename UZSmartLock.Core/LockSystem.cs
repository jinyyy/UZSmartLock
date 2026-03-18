using System;
using System.Collections.Generic;
using System.Text.Json;

namespace UZSmartLock.Core;

[Flags]
public enum AccessMethod { None = 0, Bluetooth = 1, NfcChip = 2, RfidCard = 4, PinCode = 8 }
public enum UserRole { Standard, Admin }

public class User
{
    public string Id { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public AccessMethod AllowedMethods { get; set; }
}

public class SmartLock
{
    public string Id { get; set; } = string.Empty;
    public int BatteryLevel { get; set; }
}

public class UnlockResult
{
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}

public class AccessControlService
{
    public UnlockResult TryUnlock(SmartLock lockItem, User user)
    {
        if (lockItem.BatteryLevel <= 5 && user.Role != UserRole.Admin)
        {
            return new UnlockResult { IsSuccess = false, ErrorMessage = "Akku kritisch. Nur Admin-Zugriff erlaubt." };
        }
        return new UnlockResult { IsSuccess = true };
    }
}

public interface IMessageBroker
{
    void Publish(string topic, string payload);
    void Subscribe(string topicFilter, Action<string, string> onMessageReceived);
}

public class IoTGatewayService
{
    private readonly IMessageBroker _broker;
    public Dictionary<string, SmartLock> KnownLocks { get; private set; } = new();

    public IoTGatewayService(IMessageBroker broker)
    {
        _broker = broker;
        // SUBSCRIBER: Das Gateway abonniert alle Telemetrie-Daten der Schlösser
        _broker.Subscribe("uz/locks/+/telemetry", HandleIncomingTelemetry);
    }

    public void SendUnlockCommand(string lockId)
    {
        var topic = $"uz/locks/{lockId}/commands";
        var payload = JsonSerializer.Serialize(new { action = "unlock", timestamp = DateTime.UtcNow });

        // PUBLISHER: Das Gateway sendet einen Öffnungsbefehl ans Schloss
        _broker.Publish(topic, payload);
    }

    private void HandleIncomingTelemetry(string topic, string payload)
    {
        var parts = topic.Split('/');
        if (parts.Length != 4) return;
        var lockId = parts[2]; // Holt sich z.B. "L-001" aus dem Topic

        using var doc = JsonDocument.Parse(payload);
        if (doc.RootElement.TryGetProperty("battery", out var batteryProp))
        {
            if (!KnownLocks.ContainsKey(lockId))
            {
                KnownLocks[lockId] = new SmartLock { Id = lockId };
            }
            KnownLocks[lockId].BatteryLevel = batteryProp.GetInt32();
        }
    }
}