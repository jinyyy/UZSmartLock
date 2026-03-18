# 🏢 UZ Smart Lock - Architecture Proof of Concept

Dieses Projekt ist eine technische Machbarkeitsstudie. Es zeigt ein modernes, entkoppeltes Softwaredesign für die Verwaltung von elektronischen Schließanlagen und IoT-Geräten.

## 🎯 Architektur-Highlights

* **Clean Architecture:** Strikte Trennung zwischen der reinen Geschäftslogik (`UZSmartLock.Core`) und der Präsentationsschicht (`UZSmartLock.BlazorWeb`). Das "Gehirn" der Anwendung hat keinerlei Abhängigkeiten zu UI-Frameworks.
* **IoT Pub/Sub Pattern:** Implementierung eines simulierten Message Brokers (ähnlich MQTT). Das Gateway empfängt Telemetriedaten (Akkustand) über asynchrone Callbacks (`Action`) und sendet JSON-Befehle (z.B. Unlock) an die Hardware.
* **Sichere Zugriffskontrolle:** Rollenbasierte Autorisierung (`Standard` vs. `Admin`) inklusive intelligenter Edge-Case-Behandlung (z. B. Notöffnungen bei unter 5% Batteriestand).
* **TDD & AAA-Pattern:** Die Geschäftslogik ist vollständig isoliert testbar (demonstriert im ConsoleTests-Projekt nach dem Arrange-Act-Assert Muster).

## 🛠️ Technologien & Konzepte

* **C# / .NET**
* **Blazor Server** (Interaktives Web-Dashboard)
* **System.Text.Json** für standardisierte Hardware-Kommunikation

## 🚀 Projekt starten

### 1. Architektur-Tests ausführen (Simulation & Logik)
```bash
cd UZSmartLock.ConsoleTests
dotnet run