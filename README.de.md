# Stroik 1.32

- Stroik enthält eine neue Werkskalibrierung der Stimmgabel für alle 88 Töne von A0 bis C8. Lautstärke und Obertöne sind für jeden Ton eingestellt. Eigene Kalibrierungen haben weiterhin Vorrang.
- Überschreitet ein lauter Ton oder ein Tonpaar den verfügbaren Signalbereich, senkt Stroik den Pegel des gesamten Signals. Das Verhältnis der Töne und ihrer Obertöne bleibt erhalten.
- Das Windows-Paket enthält Kalibrator 1.0.4 mit derselben Werkskalibrierung und demselben Übersteuerungsschutz.

## Stroik 1.31

- Beim Klavier lässt sich aufsteigend oder von der Mitte aus in Quinten oder mit einem eigenen Intervall von 1 bis 87 Halbtönen stimmen. Die Quintenfolge erfasst alle Halbtöne, zuerst nach links und dann nach rechts. Sie beginnt bei 85 Tasten auf G4 und bei 88 Tasten auf A4.
- Für die Prüfung des Zusammenklangs stehen Aus, Quinte, Oktave, die Folge aus großer Terz, Quarte, Quinte und Oktave sowie eigene, durch Kommas getrennte Noten zur Wahl. Beim Stimmen von der Mitte sind Quinten voreingestellt.
- Der Regler für die Sprachlautstärke in den Einstellungen steuert Stroiks Ansagen von 0 bis 100 %. Bei 0 % bleiben sie stumm und der Hybridmodus wartet nicht auf die Sprachausgabe.
- Das Windows-Paket enthält Kalibrator 1.0.3.

## Stroik 1.30

- In der Einsteigeransicht gelangen Sie mit **Tab** zu den Hinweisen zur Stimmmethode oder zum gewählten Instrument. NVDA liest die Zeile am Cursor vor. Mit **Pfeil nach unten** wechseln Sie zur nächsten Zeile. **Einfg+A** startet im Laptop-Tastaturlayout von NVDA das fortlaufende Lesen.
- Wenn Sie zum Hinweisfeld zurückkehren, bleibt die manuell markierte Textstelle ausgewählt. Das Windows-Paket enthält Kalibrator 1.0.3.

## Stroik 1.29

- Wählen Sie unter **Einstellungen** die Schaltfläche **Kalibrator öffnen**. Stroik startet `Stroik-Kalibrator.exe` aus seinem eigenen Ordner. Wenn die Datei fehlt, bietet Stroik den Download an.
- Beim Start aus Stroik lädt der Kalibrator die aktive Stimmgabelkalibrierung oder die integrierte Werksvorgabe für 71 Töne. **In Stroik anwenden** übernimmt die Änderungen ins Stimmgerät und schließt das Fenster des Kalibrators. Wenn Sie zusätzlich eine eigene JSON-Datei möchten, speichern Sie sie zuerst mit **Strg+S**. **Strg+O** öffnet eine Kalibrierdatei.
- Kalibrator 1.0.3 verwendet das Erscheinungsbild von Stroik. Als Design stehen **Wie in Stroik**, **Hell** und **Dunkel** zur Wahl. Die Einstellung wird im Programmordner getrennt von den Kalibrierdateien gespeichert.

## Stroik 1.28

- In der Tonliste geht Strg+Pfeil hoch eine Oktave tiefer, Strg+Pfeil runter eine höher. I oder S wählt den nächsten Kreuzton, mit Umschalt den vorherigen.
- Die klassische Ansicht zeigt kurze Tonnamen und weniger Bedienelemente. Die Einsteigeransicht behält Oktavliste, Tastenbeschreibung und Schaltflächen für Alt+N und Strg+Umschalt+N. Das Frequenzfeld erläutert die direkte Eingabe, etwa 435.
- Der visuelle Modus zeigt Saiten und Mechaniken für Ukulele, Gitarre, Bass und Violine. Beide Ukulelenstimmungen zeigen die Drehrichtung für den abgebildeten Kopf. Saite und Mechanik verwenden dieselben Farben wie die Klaviertasten.
- Die Einsteigerhilfe erläutert Stimmwirbel bei Klavier und Flügel sowie die Mechaniken der abgebildeten Ukulele.

## Stroik 1.27

- Neue Profile starten im Lautsprecher-Hybridmodus. Ein aufsteigender Klavierplan beginnt bei A0. Bestehende Einstellungen bleiben erhalten.
- Ansagen können Cent, Hertz oder beide Einheiten in beliebiger Reihenfolge enthalten. An jeder fünften Position lässt sich eine Quinte prüfen.
- Für 71 Töne gibt es eine Werkskalibrierung. Hohe Bass-Obertöne sind gedämpft. Im Stimmgabelmodus wechseln zwei kurze, durch Stille getrennte Klopfzeichen zum nächsten Ton.
- Der Schalter zeigt, ob Instrumentenkarte oder Standardstimmung aktiv ist. Messwerte bleiben beim Wechsel erhalten.
- Der Windows-Kalibrator 1.0.2 bietet automatische Wiedergabe und einen Regler für hohe Bass-Obertöne. Strg+O öffnet eine JSON-Datei, Strg+S speichert Änderungen in derselben Datei. Beide Stroik-Versionen lesen alte und neue Kalibrierdateien.
- Geben Sie z. B. C4 in der Tonliste ein. Strg+Pfeil hoch/runter wechselt die Oktave. Alt+M schaltet das Mikrofon.

- Für den ersten Download wählen Sie das vollständige Windows-ZIP. Entpacken Sie es in einen Ordner, um Stroik.exe, Stroik-Kalibrator.exe, Anleitungen und Prüfsummen zusammen zu erhalten.
- Fehlt der Kalibrator oder ist er veraltet, fragt Stroik beim Start nach dem Download. Bei Ablehnung wird für das fehlende Programm oder dieselbe Version nicht erneut gefragt. In den Einstellungen können Sie die Startprüfung abschalten und den Kalibrator weiterhin manuell prüfen.
- Nach Bestätigung prüft Stroik Größe, SHA-256 und Version und speichert den Kalibrator neben seiner EXE. Kalibrator 1.0.1 zeigt die Version im Fenstertitel.

- Stroik speichert Einstellungen in `Stroik.settings.json` neben `Stroik.exe`. Protokolle, Aktualisierungsdateien und die NVDA-Bibliothek liegen unter `Stroik-data`. Kopieren Sie zum Umzug den gesamten Ordner.
- Beim ersten Start behält Stroik das Profil, die Instrumentenstimmung und die Stimmgabelkalibrierung bei. Es sichert `%LOCALAPPDATA%\Stroik` unter `Stroik-data\migracja-*`. Vorhandene Einstellungen neben der EXE haben Vorrang. Der alte Ordner wird nach der Prüfung der Sicherung entfernt.
- Entpacken Sie die ZIP-Datei in einen beschreibbaren Ordner. Bei einer Dateisperre oder fehlenden Rechten bleiben die noch zu übertragenden Quelldaten erhalten. Stroik versucht die Migration beim nächsten Start erneut.
- Wenn die alte Einstellungsdatei selbst vorübergehend gesperrt ist, wartet Stroik mit dem Anlegen eines Profils. Nach dem Entsperren werden beim nächsten Start die vorhandenen Einstellungen übernommen.

- Aktivieren Sie im Lautsprecher-Hybrid die Zwei-Klopfzeichen-Option. Nach einem korrekt gestimmten Ergebnis bleibt die Referenz kurz stumm. Zwei Klopfzeichen genügen. Ohne Geste wird derselbe Ton wiederholt. Bei verstimmtem Ton gilt die eingestellte Pause von 0–60 Sekunden.
- Für Nachkriegsklaviere ist A4 = 440 Hz üblich. Vorkriegsinstrumente können für niedrigere Stimmung gebaut sein. Vor einer Erhöhung ein altes Klavier von einem Techniker beurteilen lassen.
- Unter **Instrumentenstimmung erfassen** wählen Sie Oktave, Ton und 1–10 Anschläge. Starten, jeden Ton ausklingen lassen und die Ansage abwarten. Der Mittelwert in Hertz wird dem ausgewählten Ton zugeordnet. Weiter über Liste, Taste oder nach dem Speichern mit zwei Klopfzeichen. Beenden stoppt das Mikrofon. Strg+S speichert die JSON-Datei. Aktivieren Sie die Stimmung für Messung und Referenz. Nicht erfasste Töne verwenden die Standardstimmung. Die Datei funktioniert auf beiden Plattformen.
- Der Windows-Kalibrator bietet 88 Töne in einer Liste, Obertöne 0–200 % und Lautstärke 0–150 % je Ton. 100 % entspricht Stroik. Alt+U spielt, Strg+S speichert JSON. Öffnen Sie die Datei in den Stroik-Einstellungen beider Plattformen. Sie ändert Klangfarbe und Pegel.
- Getrennte Regler für Stimmgabel und Mikrofon-Mithören sind in den Einstellungen. Windows führt aktive Quellen auch getrennt im Systemmixer. Das Standard-Ausgabegerät wird verwendet. Mithören nur mit Kopfhörern.

- Kontra-A erhält dieselbe Obertonstütze wie tiefere Töne. Beide Plattformen verwenden dieselbe Klangfarbe ohne Oktavverschiebung. Die Basswiedergabe hängt vom Lautsprecher ab.
- Der klassische Hybrid startet sofort ohne Anleitung. Für Anfänger werden zuerst Hinweise gelesen. Das Windows-Verhalten bleibt erhalten und wurde für Android ergänzt.
- Die Ergebnispause erlaubt 0–60 Sekunden, auch 1 und 2. Bei 0 beginnt die Referenz sofort nach dem tatsächlichen Sprachende. Neuer Standard ist 0; gespeicherte Windows-Pausen bleiben erhalten. Android bietet Schieberegler und Zahleneingabe.
- Android zeigt klassisch keine Tastenpositionen mehr. Methodenhinweise für Anfänger und schwarze Tasten mit Links/Rechts wurden ergänzt. Ergebnisse und Anleitung spricht die App auch mit TalkBack selbst; TalkBack steuert weiter die Navigation.

Zugängliches Windows-Stimmgerät für blinde, sehbehinderte und sehende Musiker.
Sprache und dunkles Design stehen in Einstellungen. Sprachen: Polski, English,
Deutsch, Русский, Français, Español. Die Auswahl bleibt in JSON-Profilen erhalten.

## Methoden

- Stimmgabel: Referenz zum Stimmen nach Gehör, manuell oder automatisch.
- Elektronisch: Mikrofon einschalten, einen Ton spielen und verklingen lassen.
  Das Ergebnis nennt Richtung und Abweichung.
- Lautsprecher-Hybrid: Referenz und Mikrofon wechseln sich ab. Nach dem Ergebnis
  wartet die Referenz auf Sprache und eine einstellbare Pause von 0–60 Sekunden
  (Standard 0). Die Anfängeransicht liest zuerst die Hinweise.
- Kopfhörer-Hybrid: Referenz und Mikrofon gleichzeitig. Optionales Mithören
  nur mit Kopfhörern einschalten, um Rückkopplung zu vermeiden.

## Bedienung

Alt+N oder Strg+N wählt den nächsten geplanten Ton, mit Umschalt den vorherigen.
In der Tonliste wählen Auf/Ab weiße, Links/Rechts nur schwarze Tasten. I/S wählt
erhöhte Töne. Alt+U schlägt manuell einmal an oder pausiert/setzt die Automatik
fort. Zahlenfelder akzeptieren Punkt und Komma; Auf/Ab ändert ihren Wert.
Strg+S speichert ein Profil, Strg+Q beendet. F1 öffnet Hinweise mit Tastaturzugang.
Die klassische Ansicht verzichtet auf Tastenbeschreibungen; die Anfängeransicht
enthält Erklärungen und Tastenpositionen.

Bei der Stimmgabel steuert allein das Kontrollkästchen für zwei Anschläge das
Mikrofon. Es braucht zuerst eine Ruhephase; Referenztöne zählen nicht als Geste.
Mit dieser Option beträgt das automatische Intervall mindestens 6,5 Sekunden.
Für NVDA unterstützt der Controller ab 2024.1 das Ende der Anfangshinweise;
Sprechstatus benötigt 2026.3. Andere Leser erhalten einen Startknopf nach den
Hinweisen. Details zur LGPL-Bibliothek: THIRD_PARTY_NOTICES.md.

## Instrumente und Messung

Flügel, Gitarre, Ukulele, Geige, Bass und chromatischer Modus stehen zur Wahl.
Der Klavierplan kann aufsteigend laufen oder von der Mitte aus zuerst nach links
und dann nach rechts. Bei 85 Tasten beginnt er auf G4, bei 88 Tasten auf A4.
Die Quintenfolge umfasst sieben Halbtöne pro Seite. Für die eigene Folge sind
1–87 Halbtöne möglich. In beiden Fällen werden alle Zwischentöne berücksichtigt.

Für die Intervallprüfung stehen Aus, Quinte, Oktave, die Folge große Terz,
Quarte, Quinte und Oktave sowie eigene Töne zur Wahl. Beim Stimmen von der Mitte
aus sind Quinten voreingestellt. Die Eingabe `c4,g4,a4` prüft nacheinander C4–G4
und C4–A4. Gleichzeitige Messungen sind experimentell, da Obertöne einen zweiten
Ton vortäuschen können. Auch getrennt prüfen. Gleichstufige Quinten dürfen
schweben. Klaviere können gestreckte Oktaven brauchen.

Die Lautstärke der Stroik-Ansagen lässt sich in den Einstellungen von 0 bis 100 %
regeln. Bei 0 % überspringt der Hybridmodus die Wartezeit für die Sprachausgabe.

Zu schwache oder starke Anschläge verfälschen Ergebnisse. Gleichmäßig spielen,
Übersteuerung vermeiden und Empfindlichkeit anpassen. 440 Hz ist Standard;
alte Instrumente vor Erhöhung der Spannung fachlich prüfen lassen. Manuelle
Mikrofonkorrektur nur gegen bekannte Referenz. Audio wird nicht gespeichert.
Obertöne helfen tiefen Referenztönen; kleine Lautsprecher bleiben begrenzt.
Rot bedeutet verstimmt, Grün innerhalb der Toleranz; Text bleibt verfügbar.

## Profile, Updates und Projekt

JSON speichert Methode, Instrument, Ziel, Sprache, Design und Update-Optionen.
Automatische Prüfung ist abschaltbar, ihr Intervall einstellbar. Neue Versionen
zeigen Änderungen; Download und SHA-256 werden geprüft. Die EXE wird ersetzt
und neu gestartet. Den Download in einem beschreibbaren Ordner aufbewahren.

Erstellt von Proszczok mit Codex. Idee: Witold. MIT-Lizenz.

https://github.com/proszczok2002/Stroik · https://proszczok.pl/

Unterstützung: https://paypal.me/proszczok · https://revolut.me/r_rosiejka

[Android](android/README.de.md) · [English](README.en.md) · [Polski](README.md)
