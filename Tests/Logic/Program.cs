using System;
using Timo.TerritoryWars;

int checks = 0;
void Check(bool condition, string description)
{
    if (!condition)
        throw new Exception(description);
    checks++;
}

foreach (var (distance, expectedDamage, expectedHp) in new[]
{
    (0, 60, 40), (2, 48, 52), (5, 30, 70), (10, 0, 100), (12, 0, 100)
})
{
    int damage = ExplosionDamage.Calculate(distance, 10, 60);
    Check(damage == expectedDamage, $"Schaden bei {distance} m");
    Check(ExplosionDamage.RemainingHp(ExplosionDamage.StartingHp, damage) == expectedHp,
        $"HP bei {distance} m");
}

Check(ExplosionDamage.RemainingHp(10, 60) == 0, "Überzähliger Schaden");
Check(ExplosionDamage.RemainingHp(-5, 60) == 0, "Negative HP");
Check(ExplosionDamage.RemainingHp(50, -10) == 50, "Keine Heilung durch Schaden");
Check(ExplosionDamage.Calculate(double.NaN, 10, 60) == 0, "Fehlende Position");
Check(ExplosionDamage.Calculate(1, 2, 5) == 3, "Halbe Punkte aufrunden");
foreach (double radius in new[] { -1, 0, double.NaN, double.PositiveInfinity })
{
    try
    {
        ExplosionDamage.Calculate(0, radius, 60);
        throw new Exception("Ungültiger Radius akzeptiert");
    }
    catch (ArgumentOutOfRangeException error)
    {
        Check(error.ParamName == "radius", "Fehlerhafte Konfiguration melden");
    }
}
var hit = new ProbeHit();
Check(hit.Tick(0, 1) == 0 && hit.Tick(100, 1) == 0, "Host wartet allein");
Check(hit.Tick(101, 2) == 0 && hit.Tick(105.99, 2) == 0, "Keine vorzeitige Änderung");
Check(hit.Tick(106, 1) == 0, "Abbruch bei Verbindungsverlust");
Check(hit.Tick(120, 2) == 0 && hit.Tick(124.99, 2) == 0, "Neue Wartezeit nach Beitritt");
Check(hit.Tick(125, 2) == 30, "Testtreffer nach fünf Sekunden");
Check(hit.Tick(125, 2) == 0 && hit.Tick(130, 2) == 0, "Keine Wiederholung");
Check(hit.Tick(135, 1) == 0 && hit.Tick(145, 2) == 0, "Kein Treffer bei erneutem Beitritt");
Check(new ProbeHit().Tick(150, 2) == 0, "Neues Objekt beginnt bei null Sekunden");

foreach (int players in new[] { 2, 4 })
{
    var probe = new ProbeSession();
    probe.Start();
    foreach (var (time, expectedHp) in new[] { (0d, 100), (4.99, 100), (5d, 70), (10d, 70) })
    {
        probe.Tick(time, players);
        Check(probe.Hp == expectedHp, $"{players} Verbindungen nach {time} s: {probe.Hp} statt {expectedHp} Test-HP");
    }
}
var menuTest = new ProbeSession();
menuTest.Tick(0, 4);
Check(menuTest.Hp == 0, "Ohne Start keine Anzeige");
menuTest.Start();
menuTest.Tick(0, 1);
menuTest.Tick(10, 1);
Check(menuTest.Hp == 100, "Allein bleibt der Test bei 100 HP");
menuTest.Tick(11, 2);
menuTest.Stop();
menuTest.Tick(16, 2);
Check(menuTest.Hp == 0, "Beenden verwirft den Timer und die Anzeige");
menuTest.Start();
menuTest.Tick(17, 4);
Check(menuTest.Hp == 100, "Neustart beginnt mit 100 HP");
menuTest.Tick(22, 4);
menuTest.Start();
Check(menuTest.Hp == 70, "Doppelter Start setzt die HP nicht zurück");
menuTest.Stop();
menuTest.Stop();
Check(menuTest.Hp == 0, "Doppeltes Beenden bleibt ohne Anzeige");
menuTest.Start();
menuTest.Tick(40, 2);
menuTest.Tick(45, 2);
Check(menuTest.Hp == 70, "Erneuter Treffer nach einem vollständigen Test");
Console.WriteLine($"{checks} Prüfungen bestanden.");
