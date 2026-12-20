# Fireworks Mania – Territory Wars

Mit **Territory Wars** möchte ich in [Fireworks Mania](https://store.steampowered.com/app/1079260/) mit meinen Freunden um Gebiete kämpfen. Dabei muss ich immer wieder entscheiden, ob ich meine Flagge verteidige oder sie für einen Angriff allein lasse.

Meine Idee für die PvP-Mod ist einfach. Wir wählen auf der Karte jeweils ein freies Gebiet, erobern die Flaggen der anderen und verteidigen unsere eigenen mit Feuerwerk.

> **Version 0.2.0 · Mein erster Menütest**
>
> Den Einzeltest mit dem Böller habe ich in 0.1.0 bestanden. In 0.2.0 konnte ich das Menü auf der Karte mit **F8** öffnen. Der vollständige Menütest und die gemeinsame Prüfung mit Freunden stehen noch aus. Hier teile ich den Quellcode. Eine fertige `.mod` gibt es bisher nicht zum Herunterladen.

## So stelle ich mir eine Runde vor

- **Gebiet wählen** · Für den Prototyp plane ich mit höchstens vier Spielern einschließlich Host. Auch im Team wählt jeder sein eigenes freies Gebiet. Erst dann beginnt der Kampf.
- **Flagge erobern** · Bleibe ich lange genug allein an einer fremden Flagge, gehört das Gebiet mir. Kommt der Verteidiger zurück, pausiert mein Fortschritt. Laufe ich weg, fange ich beim nächsten Versuch wieder bei null an.
- **Mit Feuerwerk verteidigen** · Wir starten mit je 100 HP. Je näher ich an einer gegnerischen Explosion stehe, desto mehr Schaden nehme ich.
- **Den Überblick behalten** · Der Host soll Besitz, Eroberungszeit und HP verwalten, damit wir alle denselben Stand sehen.

Die Gebietskämpfe, den Schaden an Spielern und die Begrenzung auf vier aktive Teilnehmer muss ich noch einbauen. Zum Release möchte ich größere Runden unterstützen.

## Wie möchte ich die Runde einrichten?

Wir betreten die Karte über die normale Lobby. Dort soll sich für mich als Host ein kleines Menü automatisch öffnen. Mit der Maus wähle ich Spielmodus und Spielart, teile meine Freunde und mich Rot oder Blau zu oder lasse die Teams zufällig aufteilen. Alle sehen die Aufteilung. Ich kann die Einstellungen prüfen, abbrechen oder die Runde starten. Nach der Runde möchten wir die Teams wechseln können, ohne die Karte zu verlassen.

## Was plane ich für später?

- **Alle gegen alle** · Jeder spielt für sich. Die Teamauswahl entfällt.
- **Rundenstatistik** · Auf Tastendruck möchte ich die Kills und Tode aller Spieler sehen.
- **Lebensanzeige** · Ein Balken mit HP-Wert soll zur Oberfläche von Fireworks Mania passen.
- **Raketen** · Als ersten Versuch überlege ich, jedem einen kleinen Vorrat mit regelmäßigem Nachschub zu geben. Ob ein Shop mit Spielgeld mehr Spaß macht, ist noch offen.

Für die Zeit nach dem ersten spielbaren Prototyp plane ich außerdem **Hide & Seek**.

Ein Team versteckt sich, das andere sucht. Wer sucht, darf die Stadt nicht betreten und muss von außerhalb nach den Versteckten suchen. Vor der Runde legen wir fest, wie viele Feuerwerkskörper zur Verfügung stehen. Wie wir den Vorrat aufteilen und wann jemand als gefunden gilt, ist noch offen.

## Kann ich andere Mods mitbenutzen?

Ich möchte Territory Wars auch zusammen mit anderen Workshop-Mods spielen. Beim ersten gemeinsamen Test probieren wir eine zusätzliche Mod aus und vergleichen, ob wir alle dieselbe Testnummer und dieselben Test-HP sehen.

Laut den [Hinweisen zum Spielupdate vom 17. Dezember 2026](https://steamdb.info/patchnotes/27439976/) lädt Fireworks Mania fehlende Workshop-Mods für die Sitzung, ohne sie zu abonnieren. Meine lokale Testdatei wird dabei nicht mitgeschickt. Ich teile die Mod-Liste vor der Einladung mit meinen Freunden. Eine eigene Abfrage vor dem Download kann ich mit den [offiziellen Mod Tools](https://laumania.github.io/FireworksMania.ModTools/scripting/entry-points/) bisher nicht anzeigen.

## So funktioniert das Menü in Version 0.2.0

Erstellt wie gewohnt eine Lobby in Fireworks Mania oder ladet allein eine Karte. Schließt das Inventar und das Pausenmenü. Mit **F8** öffnet ihr **Territory Wars**. Das Menü zeigt eure Rolle und wie viele Spieler verbunden sind. Ich verwende dafür ein [Start-Prefab der Mod Tools](https://laumania.github.io/FireworksMania.ModTools/scripting/entry-points/), das mit der Karte geladen wird.

| Bedienung | Erwartetes Ergebnis |
| --- | --- |
| Als Host auf „Test starten“ klicken | Das Menü schließt sich. Alle sehen dieselbe Testnummer und 100 Test-HP. |
| Allein zehn Sekunden warten | Die Anzeige bleibt bei 100 Test-HP. |
| Mit mindestens zwei Spielern warten | Nach etwa fünf Sekunden sinkt der Wert einmal auf 70 Test-HP. |
| F8 drücken oder „Schließen“ wählen, während das Menü geöffnet ist | Ihr könnt wieder spielen. Ein laufender Test bleibt sichtbar. |
| Als Host über F8 „Test beenden“ wählen | Die Anzeige verschwindet bei allen. Ein neuer Test beginnt wieder bei 100. |

Gäste können den Stand ansehen. Nur der Host steuert den Test. Die Test-HP gehören dem Netzwerkobjekt der Karte. Eure Lebenspunkte bleiben unverändert. Für diesen Test braucht ihr keinen Gegenstand aus dem Inventar.

### So plane ich den privaten Test unter Windows

Ich wähle in den Host-Einstellungen **Nur auf Einladung** und stelle die maximale Spielerzahl zuerst auf **2**, dann auf **4**. Der Host zählt mit. In Fireworks Mania 2026.12.2 prüft das Spiel diese Grenze beim Beitritt. Die Mod selbst begrenzt die Spielerzahl noch nicht.

Für den ersten Versuch verwenden wir auf jedem PC dieselbe lokale Datei. Die Windows-Version liest den lokalen Mods-Ordner beim Kartenladen auch auf dem beitretenden PC ein. Ob die Anzeige damit bei uns allen funktioniert, müssen wir noch ausprobieren. Für die Verteilung über den Workshop ist [mod.io](https://laumania.github.io/FireworksMania.ModTools/guides/publishing/) vorgesehen.

Wir testen zuerst nur Territory Wars. Danach aktiviere ich als Host zusätzlich eine Workshop-Mod, die mindestens einem Gast fehlt. Wir halten fest, was das Spiel vor dem Download anzeigt, ob beide Mods funktionieren und ob der Gast nach der Runde weiterhin kein Abo für die zusätzliche Mod hat.

## So könnt ihr die Logik testen

Für die Logiktests verwende ich das **.NET 8 SDK**. Öffnet im Projektordner ein Terminal und führt diesen Befehl aus. Unity und das Spiel braucht ihr dafür nicht.

```sh
dotnet run --project Tests/Logic
```

Damit prüfe ich die Schadensberechnung, die HP-Grenzen, die Wartezeit und das Verhalten bei Verbindungsabbrüchen. Für zwei und vier simulierte Verbindungen prüfe ich die Test-HP nach 0, 4,99, 5 und 10 Sekunden. Am Ende solltet ihr `42 Prüfungen bestanden.` sehen.

## So baut ihr die Test-Mod unter Windows

Für den Export verwende ich Unity **6000.2.10f1**, die [offiziellen Mod Tools 2025.12.8](https://github.com/Laumania/FireworksMania.ModTools/tree/7dd760feba9530ea9c15cd7fc74434b767c9ca7e) und Netcode for GameObjects **2.7.0**. Für den Spieltest braucht ihr Fireworks Mania.

1. Klont dieses Repository in einen kurzen Pfad ohne Sonderzeichen. So vermeidet ihr ein bekanntes Problem mit der Zeichencodierung beim Export.
2. Erstellt mit Unity Hub im Projektstamm den Unterordner `Unity` als neues **3D (Built-in Render Pipeline)**-Projekt. Stellt den Farbraum auf **Linear**. Das Build-Skript nutzt das Unity-Paket **JetBrains Rider Editor** zur Erzeugung der C#-Projektdateien. Ich verwende Version 3.0.38.
3. Fügt im Unity Package Manager über **Install package from git URL** die folgende Paketversion hinzu. Verwendet für das Input System Version 1.16.0.

   ```text
   https://github.com/Laumania/FireworksMania.ModTools.git#7dd760feba9530ea9c15cd7fc74434b767c9ca7e
   ```

4. Wartet den Import ab, startet den Editor neu und prüft die Konsole auf Fehler. Schließt den Editor vor dem Export.
5. Führt in PowerShell 7 im Projektstamm den Build aus.

   ```powershell
   New-Item -ItemType Directory -Force .local | Out-Null
   pwsh -NoProfile -File Tools/BuildProbe.ps1
   ```

Mein Build-Skript kopiert die Dateien aus [Mod/Scripts](Mod/Scripts) und [Tools/Editor](Tools/Editor) in das lokale Unity-Projekt. Bearbeitet die Originale in diesen beiden Ordnern. Der Export landet unter `.local/Builds/Timo_TerritoryWars.mod`.

Für einen lokalen Einzelspielertest könnt ihr die erzeugte Datei bei geschlossenem Spiel direkt in den folgenden Ordner kopieren. Sichert vorher euer Spielprofil.

```text
%USERPROFILE%\AppData\LocalLow\Laumania ApS\Fireworks Mania\Mods
```

Startet eine Einzelspielerkarte und drückt **F8**. Wenn ihr noch 0.1.0 installiert habt, sichert die ältere Datei vor dem Kopieren außerhalb des Mods-Ordners. Für die spätere gemeinsame Nutzung beschreibt die [Anleitung der Mod Tools](https://laumania.github.io/FireworksMania.ModTools/guides/publishing/) den Weg über mod.io. Ich habe den Prototyp dort noch nicht veröffentlicht.

## Wenn euch etwas auffällt

Schreibt mir gern ein [Issue](https://github.com/CyborneNyan/Fireworks-Mania-Territory-Wars/issues). Am meisten hilft mir der erste Schritt, bei dem ihr etwas anderes seht als oben beschrieben. Nennt mir bitte auch die Spiel- und Mod-Version, die Spielerzahl und eure Rolle als Host oder Client. Macht private Beitrittscodes und persönliche Daten auf Screenshots unkenntlich.

---

Territory Wars ist mein inoffizielles Community-Projekt. Bei der Entwicklung nutze ich unter anderem OpenAI Codex. Das Spiel und die offiziellen Mod Tools bezieht ihr separat.
