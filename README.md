# Fireworks Mania – Territory Wars

In **Territory Wars**, meiner PvP-Mod für [Fireworks Mania](https://store.steampowered.com/app/1079260/), wollen wir mit Feuerwerk um Gebiete kämpfen. Bleibe ich bei meiner Flagge, um sie zu verteidigen, oder riskiere ich einen Angriff auf die nächste?

> **Version 0.2.0 · Menü- und Netzwerktest · 20. Dezember 2026**
>
> Auf der Karte „Town“ konnte ich das Testmenü mit **F8** öffnen und den Test mit 100 Test-HP starten. Die Gebietskämpfe sind noch in Entwicklung. Hier findet ihr den Quellcode. Eine fertige `.mod` habe ich bisher nicht veröffentlicht.

## Funktionen und Entwicklungsstand

| Funktion | Stand |
| --- | --- |
| Testmenü auf der Karte mit F8 öffnen | ✅ Im Einzelspieler getestet |
| Anzeigetest als Host mit 100 Test-HP starten | ✅ Im Spielprotokoll bestätigt |
| Allein nach zehn Sekunden weiterhin 100 Test-HP sehen | 🧪 Eingebaut, Test offen |
| Menü schließen, Test beenden und erneut starten | 🧪 Eingebaut, Test offen |
| Gemeinsame Testnummer und Wechsel von 100 auf 70 Test-HP | 🧪 Multiplayer-Test offen |
| Zusammenspiel mit einer weiteren Workshop-Mod | 🧪 Test offen |
| Host-Menü automatisch öffnen und per Maus ohne F8 bedienen | 📐 Entwurf bestätigt |
| Spielmodus wählen, Regeln einstellen und Runde starten | 📐 Entwurf bestätigt |
| Spieler manuell oder zufällig auf Team Rot und Team Blau verteilen | 📐 Entwurf bestätigt |
| Freie Startgebiete wählen und fremde Flaggen erobern | ⏳ Geplant |
| Schaden nach Entfernung zur Explosion berechnen | 🧮 Logik getestet, Spielanbindung offen |
| Runde beenden und auf derselben Karte neu starten | ⏳ Geplant |

## So soll eine Runde ablaufen

Für den Prototyp plane ich mit **zwei bis vier Spielern einschließlich Host**. Die Obergrenze stelle ich derzeit in der Lobby ein. Version 0.2.0 begrenzt die Spielerzahl selbst noch nicht.

1. **Runde einrichten.** Wir betreten die Karte über die normale Lobby. Als Host wähle ich den Spielmodus und teile die Teams ein. Wir sehen alle dieselbe Aufteilung.
2. **Gebiet wählen.** Auch im Team wählt jeder ein eigenes freies Startgebiet. Sobald alle ein Gebiet haben, starten wir mit jeweils **100 HP**.
3. **Flagge erobern.** Bleibe ich lange genug allein an einer gegnerischen Flagge, übernehme ich das Gebiet. Kommt ein Verteidiger dazu, pausiert die Eroberung. Verlasse ich den Kreis, verliere ich meinen Fortschritt.
4. **Gebiet verteidigen.** Je näher eine gegnerische Rakete bei mir explodiert, desto mehr Schaden nehme ich. Der Host verwaltet die Lebenspunkte, die Eroberungszeit und den Flaggenbesitz für alle.

Für die ersten Runden möchte ich einen **Flaggenradius von 5 Metern** und eine **Eroberungszeit von 20 Sekunden** ausprobieren.

## Weitere Spielarten und Erweiterungen

| Funktion | Stand |
| --- | --- |
| **Alle gegen alle** – Jeder kämpft für sich, die Teamwahl entfällt. | ⏳ Geplant |
| **Hide & Seek** – Ein Team versteckt sich, das andere sucht von außerhalb der Stadt. Vorab legen wir den Feuerwerksvorrat fest. | ⏳ Geplant |
| **Rundenstatistik** – Auf Tastendruck seht ihr die Kills und Tode aller Spieler. | ⏳ Geplant |
| **Lebensanzeige** – Ein Balken mit dem genauen HP-Wert im Stil von Fireworks Mania. | ⏳ Geplant |
| **Größere Runden** – Mehr als vier Spieler einschließlich Host. | ⏳ Zum Release geplant |
| **Raketenversorgung** – Regelmäßiger Nachschub, ein fester Vorrat oder ein Shop mit Spielgeld. | 💭 Noch offen |

Bei den Raketen möchte ich zuerst einen persönlichen Vorrat ausprobieren. Jeder hätte zu Beginn drei Raketen. Alle 15 Sekunden käme eine zurück, bis der Vorrat wieder voll ist. So könnte auch ein Team, das gerade zurückliegt, wieder angreifen.

## Was wir mit Version 0.2.0 testen

Die **Test-HP** gehören zur gemeinsamen Anzeige. Eure eigenen Lebenspunkte bleiben unverändert. Für diesen Test braucht ihr keinen Böller aus dem Inventar.

1. Ladet mit der Testversion eine Karte und wartet, bis ihr euch bewegen könnt. Schließt Inventar und Pausenmenü. Mit **F8** seht ihr eure Rolle und die Spielerzahl.
2. Klickt als Host auf **Test starten**. Vergleicht die Testnummer und die 100 Test-HP. Allein sollte der Wert auch nach zehn Sekunden bei 100 bleiben.
3. Bleiben ab Teststart mindestens zwei Spieler verbunden, sollte der Wert nach fünf Sekunden einmal auf **70 Test-HP** sinken und dort bleiben. Alle sollten dieselbe Nummer und denselben Wert sehen.
4. Öffnet das Menü erneut. **Schließen** lässt den Test weiterlaufen. Mit **Test beenden** entfernt der Host die Anzeige bei allen. Prüft anschließend die Steuerung und startet den Test ein zweites Mal.

Den gemeinsamen Test in Fireworks Mania **2026.12.2** plane ich zuerst zu zweit und dann zu viert. Wir verwenden auf allen PCs dieselbe lokale Testdatei. Ob die Synchronisierung damit funktioniert, ist noch offen.

### Zusammenspiel mit Workshop-Mods

Nach dem ersten Vergleich aktiviere ich eine zusätzliche Workshop-Mod, die mindestens einem Gast fehlt. Vor der Einladung teile ich die Mod-Liste mit meinen Freunden. Wir prüfen, ob das Spiel vor dem Download nachfragt, ob beide Mods funktionieren und ob der Gast nach der Runde weiterhin kein Abo für die Zusatzmod hat.

## Logiktests

Mit dem **.NET 8 SDK** könnt ihr die Tests im Projektordner ohne Unity und ohne Spielstart ausführen.

```sh
dotnet run --project Tests/Logic
```

Die Tests prüfen unter anderem die Schadensberechnung, die Wartezeit und das Verhalten bei Verbindungsabbrüchen. Für zwei und vier simulierte Verbindungen erwarten wir nach fünf Sekunden jeweils 70 Test-HP. Am Ende solltet ihr `42 Prüfungen bestanden.` sehen.

## Fehler melden

Wenn euch etwas auffällt, [erstellt ein Issue](https://github.com/CyborneNyan/Fireworks-Mania-Territory-Wars/issues). Beschreibt bitte, was ihr erwartet habt und was stattdessen passiert ist. Nennt die Spiel- und Mod-Version, die Karte, die Spielerzahl und eure Rolle als Host oder Gast. Verdeckt auf Screenshots private Beitrittscodes und persönliche Daten.
