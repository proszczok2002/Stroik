# Stroik Android 1.14

- Stroik enthält eine neue Werkskalibrierung der Stimmgabel für alle 88 Töne von A0 bis C8. Lautstärke und Obertöne sind für jeden Ton eingestellt. Eigene Kalibrierungen haben weiterhin Vorrang.
- Überschreitet ein lauter Ton oder ein Tonpaar den verfügbaren Signalbereich, senkt Stroik den Pegel des gesamten Signals. Das Verhältnis der Töne und ihrer Obertöne bleibt erhalten.

## 1.12

- Der Tonregler bewegt sich mit Bedienungshilfen oder Pfeiltasten in beide Richtungen jeweils um einen Ton. Die gewählte Stimmreihenfolge bleibt erhalten.

- Neue Profile starten im Lautsprecher-Hybridmodus. Ein aufsteigender Klavierplan beginnt bei A0. Bestehende Einstellungen bleiben erhalten.
- Ansagen können Cent, Hertz oder beide Einheiten in beliebiger Reihenfolge enthalten. An jeder fünften Position lässt sich eine Quinte prüfen.
- Für 71 Töne gibt es eine Werkskalibrierung. Hohe Bass-Obertöne sind gedämpft. Im Stimmgabelmodus wechseln zwei kurze, durch Stille getrennte Klopfzeichen zum nächsten Ton.
- Der Schalter zeigt, ob Instrumentenkarte oder Standardstimmung aktiv ist. Messwerte bleiben beim Wechsel erhalten.
- Der Windows-Kalibrator 1.0.2 bietet automatische Wiedergabe und einen Regler für hohe Bass-Obertöne. Strg+O öffnet eine JSON-Datei, Strg+S speichert Änderungen in derselben Datei. Beide Stroik-Versionen lesen alte und neue Kalibrierdateien.
- Im Tonregler können Sie etwa C4 eingeben oder TalkBack-Aktionen zum Oktavwechsel verwenden. Bei aktiviertem Wachhalten verstummt die Ergebnisansage nach manuellem Ausschalten des Displays. Andernfalls sind Ansagen auch bei ausgeschaltetem Display möglich.

- Aktivieren Sie im Lautsprecher-Hybrid die Zwei-Klopfzeichen-Option. Nach einem korrekt gestimmten Ergebnis bleibt die Referenz kurz stumm. Zwei Klopfzeichen genügen. Ohne Geste wird derselbe Ton wiederholt. Bei verstimmtem Ton gilt die eingestellte Pause von 0–60 Sekunden.
- Für Nachkriegsklaviere ist A4 = 440 Hz üblich. Vorkriegsinstrumente können für niedrigere Stimmung gebaut sein. Vor einer Erhöhung ein altes Klavier von einem Techniker beurteilen lassen.
- Unter **Instrumentenstimmung erfassen** wählen Sie Oktave, Ton und 1–10 Anschläge. Starten, jeden Ton ausklingen lassen und die Ansage abwarten. Der Mittelwert in Hertz wird dem ausgewählten Ton zugeordnet. Weiter über Liste, Taste oder nach dem Speichern mit zwei Klopfzeichen. Beenden stoppt das Mikrofon. Strg+S speichert die JSON-Datei. Aktivieren Sie die Stimmung für Messung und Referenz. Nicht erfasste Töne verwenden die Standardstimmung. Die Datei funktioniert auf beiden Plattformen.
- Der Windows-Kalibrator bietet 88 Töne in einer Liste, Obertöne 0–200 % und Lautstärke 0–150 % je Ton. 100 % entspricht Stroik. Alt+U spielt, Strg+S speichert JSON. Öffnen Sie die Datei in den Stroik-Einstellungen beider Plattformen. Sie ändert Klangfarbe und Pegel.
- Getrennte Regler für Stimmgabel und Mikrofon-Mithören sind in den Einstellungen. Windows führt aktive Quellen auch getrennt im Systemmixer. Das Standard-Ausgabegerät wird verwendet. Mithören nur mit Kopfhörern.

- Kontra-A erhält dieselbe Obertonstütze wie tiefere Töne. Beide Plattformen verwenden dieselbe Klangfarbe ohne Oktavverschiebung. Die Basswiedergabe hängt vom Lautsprecher ab.
- Der klassische Hybrid startet sofort ohne Anleitung. Für Anfänger werden zuerst Hinweise gelesen. Das Windows-Verhalten bleibt erhalten und wurde für Android ergänzt.
- Die Ergebnispause erlaubt 0–60 Sekunden, auch 1 und 2. Bei 0 beginnt die Referenz sofort nach dem tatsächlichen Sprachende. Neuer Standard ist 0; gespeicherte Windows-Pausen bleiben erhalten. Android bietet Schieberegler und Zahleneingabe.
- Android zeigt klassisch keine Tastenpositionen mehr. Methodenhinweise für Anfänger und schwarze Tasten mit Links/Rechts wurden ergänzt. Ergebnisse und Anleitung spricht die App auch mit TalkBack selbst; TalkBack steuert weiter die Navigation.

Zugängliches Android-Stimmgerät für blinde, sehbehinderte und sehende Musiker.
Sprache und dunkles Design stehen in Einstellungen. Sprachen: Polski, English,
Deutsch, Русский, Français, Español. Die Auswahl bleibt in JSON-Profilen erhalten.

## Methoden

Stimmgabel: Referenz zum Stimmen nach Gehör, manuell oder automatisch. Elektronisch: Mikrofon einschalten, einen Ton spielen und verklingen lassen; das Ergebnis nennt Richtung und Abweichung. Lautsprecher-Hybrid: Referenz abspielen, abklingen lassen, Instrument messen und das Ergebnis vorlesen; dann wiederholen. Kopfhörer-Hybrid: Referenz und Mikrofon gleichzeitig. Mikrofon-Mithören nur mit Kopfhörern aktivieren, um Rückkopplung zu vermeiden.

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

Auf der Stimmgerät-Seite kann SandFlys Doppeltippen mit zwei Fingern das
Mikrofon im elektronischen und im Hybridmodus direkt starten, wenn die Geste
Wiedergabe/Pause auslöst. Beim ersten Start fragt Android nach der Mikrofonberechtigung.

Zu schwache oder starke Anschläge verfälschen Ergebnisse. Gleichmäßig spielen,
Übersteuerung vermeiden und Empfindlichkeit anpassen. 440 Hz ist Standard;
alte Instrumente vor Erhöhung der Spannung fachlich prüfen lassen. Manuelle
Mikrofonkorrektur nur gegen bekannte Referenz. Audio wird nicht gespeichert.
Obertöne helfen tiefen Referenztönen; kleine Lautsprecher bleiben begrenzt.
Rot bedeutet verstimmt, Grün innerhalb der Toleranz; Text bleibt verfügbar.

## Profile, Updates und Projekt

JSON speichert Methode, Instrument, Ziel, Sprache, Design und Update-Optionen.
Automatische Prüfung ist abschaltbar, ihr Intervall einstellbar. Neue Versionen
zeigen Änderungen; Download und SHA-256 werden geprüft. Android zeigt vor jeder Installation eine Systembestätigung.

Erstellt von Proszczok mit Codex. Idee: Witold. MIT-Lizenz.

https://github.com/proszczok2002/Stroik · https://proszczok.pl/

Unterstützung: https://paypal.me/proszczok · https://revolut.me/r_rosiejka


## Android / TalkBack

TalkBack dient zur Navigation. Die drei Seitenknöpfe stehen unten in einer Reihe. Schieberegler ändern Zahlen; Doppeltippen öffnet die numerische Eingabe. Ein Mikrofonknopf wechselt zwischen Start und Stopp. Bei ausgeschaltetem Bildschirm kann die Systemstimme Ergebnisse vorlesen; Geschwindigkeit und Bildschirm-Wachhalten stehen in Einstellungen. Die passende Stimme muss im Android-Sprachsystem installiert sein. Der Lautsprecher-Hybrid wartet auf die eigene Sprachausgabe. Updates öffnen immer die Android-Installationsbestätigung; keine stille Installation.
