# Fireworks Mania – Territory Wars

**Territory Wars** ist eine inoffizielle PvP-Mod für [Fireworks Mania](https://store.steampowered.com/app/1079260/) in Entwicklung. In einer Runde mit **zwei bis vier Spielern** soll jeder ein freies Startgebiet wählen. Wer die eigene Flagge verlässt, um eine fremde zu erobern, riskiert einen Gegenangriff mit Feuerwerk.

> **Version 0.1.0 · Technischer Prototyp**
>
> Der erste Mod-Export ist gelungen. Der Test im Spiel und die Prüfung mit mehreren Spielern stehen noch aus. Dieses Repository enthält den Quellcode. Eine spielbare PvP-Version oder eine fertige `.mod` zum Herunterladen gibt es hier noch nicht.

## Was der Prototyp testet

Ein einzelner Testböller namens **Territory Wars – Netzwerktest** soll zeigen, ob alle Teilnehmer denselben Zustand sehen. Die Test-HP gehören dem Objekt. Die Lebenspunkte der Spieler bleiben unverändert.

| Test | Erwartete Anzeige |
| --- | --- |
| Ein Spieler platziert das Objekt | Eine Objekt-ID und 100 Test-HP. Auch nach zehn Sekunden bleibt der Wert bei 100. |
| Mindestens zwei Spieler sind fünf Sekunden lang verbunden | Der Host simuliert einmal einen Treffer aus fünf Metern Entfernung. Alle sehen dieselbe ID und den Wechsel von 100 auf 70 Test-HP. |
| Das Objekt wird nach der Zündung entfernt | Die Anzeige verschwindet. |

Für den Vergleich platziert der Host das Objekt erst, wenn alle auf der Karte sind. Lasst es ungezündet, bis ihr die Anzeigen verglichen habt. Der simulierte Treffer wird durch die Wartezeit ausgelöst.

## Geplanter Spielmodus

- **Gebietswahl** · Bis zu vier Teilnehmer einschließlich Host wählen jeweils ein eigenes freies Gebiet. Die Runde beginnt, sobald alle gewählt haben.
- **Eroberung** · Bleib an einer gegnerischen Flagge, um sie zu übernehmen. Verteidiger können den Fortschritt anhalten. Verlässt du den Bereich, beginnst du beim nächsten Angriff von vorn.
- **Feuerwerksschaden** · Jeder startet mit 100 HP. Je weiter du von einer gegnerischen Explosion entfernt bist, desto weniger Schaden nimmst du.
- **Gemeinsamer Spielstand** · Der Host entscheidet über Gebietsbesitz, Eroberungszeit und HP. Alle Spieler sollen dieselben Werte sehen.

Die Vierergrenze, Gebietskämpfe und echter Spielerschaden sind noch offen.

## Logik lokal testen

Mit dem **.NET 8 SDK** genügt im Projektordner ein Befehl. Für diesen Test brauchst du weder Unity noch das Spiel.

```sh
dotnet run --project Tests/Logic
```

Der Test prüft Schadensberechnung, HP-Grenzen, Wartezeit und Verbindungsabbrüche. In Version 0.1.0 lautet die erwartete Ausgabe `27 Prüfungen bestanden.`

## Test-Mod unter Windows bauen

Der Export verwendet Unity **6000.2.10f1**, die [offiziellen Mod Tools 2025.12.8](https://github.com/Laumania/FireworksMania.ModTools/tree/7dd760feba9530ea9c15cd7fc74434b767c9ca7e) und Netcode for GameObjects **2.7.0**. Für den Spieltest wird Fireworks Mania benötigt.

1. Klone dieses Repository in einen kurzen Pfad ohne Sonderzeichen. So vermeidest du ein bekanntes Problem mit der Zeichencodierung beim Export.
2. Erstelle mit Unity Hub im Projektstamm den Unterordner `Unity` als neues **3D (Built-in Render Pipeline)**-Projekt. Stelle den Farbraum auf **Linear**. Das Build-Skript nutzt das Unity-Paket **JetBrains Rider Editor** zur Erzeugung der C#-Projektdateien. Im Testprojekt ist Version 3.0.38 installiert.
3. Füge im Unity Package Manager über **Install package from git URL** die folgende Paketversion hinzu. Verwende für das Input System Version 1.16.0.

   ```text
   https://github.com/Laumania/FireworksMania.ModTools.git#7dd760feba9530ea9c15cd7fc74434b767c9ca7e
   ```

4. Warte den Import ab, starte den Editor neu und prüfe die Konsole auf Fehler. Schließe den Editor vor dem Export.
5. Führe in PowerShell 7 im Projektstamm den Build aus.

   ```powershell
   New-Item -ItemType Directory -Force .local | Out-Null
   pwsh -NoProfile -File Tools/BuildProbe.ps1
   ```

Das Skript kopiert die Skripte aus [Mod/Scripts](Mod/Scripts) und [Tools/Editor](Tools/Editor) in das lokale Unity-Projekt. Bearbeite die Originale in diesen beiden Ordnern. Der Export landet unter `.local/Builds/Timo_TerritoryWars.mod`.

Für einen lokalen Einzelspielertest kannst du die erzeugte Datei bei geschlossenem Spiel direkt in den folgenden Ordner kopieren. Sichere vorher dein Spielprofil.

```text
%USERPROFILE%\AppData\LocalLow\Laumania ApS\Fireworks Mania\Mods
```

Starte eine Einzelspielerkarte und suche im Inventar nach **Territory Wars – Netzwerktest**. Für die spätere gemeinsame Nutzung beschreibt die [Anleitung der Mod Tools](https://laumania.github.io/FireworksMania.ModTools/guides/publishing/) den Weg über mod.io. Dieser Prototyp ist dort noch nicht veröffentlicht.

## Fehler melden

Beschreibe in einem [Issue](https://github.com/CyborneNyan/Fireworks-Mania-Territory-Wars/issues) die Spiel- und Mod-Version, Spielerzahl, deine Rolle als Host oder Client und den ersten Schritt, bei dem die Anzeige abweicht. Entferne private Beitrittscodes und persönliche Daten aus Screenshots.

---

Territory Wars ist ein unabhängiges Community-Projekt für Fireworks Mania. Die Entwicklung erfolgt mit Unterstützung von OpenAI Codex. Spielinhalte und die offiziellen Mod Tools beziehst du separat.
