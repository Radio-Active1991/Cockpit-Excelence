# Cockpit Excelence 0.4.5 — Hilfe

## Installation und Update

Cockpit Excelence 0.4.5 für Flyout unter Windows x64. Flyout schließen. Bei einem im Mod Manager verwalteten Einzelpaket wie 0.4.4 zuerst Helper-Migration und direkt danach Manager-2.1 installieren. Bei Neuinstallation nur Manager-2.1 wählen. Für die manuelle Installation die Verzeichnisse aus 1-Game ins Spielverzeichnis und den Inhalt aus 2-LocalLow nach %USERPROFILE%/AppData/LocalLow/Stonext Games/Flyout kopieren. Aktiviere die benötigten Teile vor dem Öffnen eines Flugzeugs.

## Inhalt

- Start & Überblick
- Cockpit · Sitz und Hebel
- Jammer, Datentabelle und Druckknöpfe
- Rotary Pointer & Runddisplay
- Rundanzeigen glätten
- Nullpunkt, Warnfarben und Rundskalen
- Triebwerksschalter, Schutz und Pilztaster
- Slider, Bogenhebel & Handrad
- Seiten & Editor
- Messwerte & Einheiten
- Farben & Schriften
- Module & Zusatzinstrumente
- Tasten & Achsen
- HUD & Horizont
- Reflektor- und Gyrovisiere
- HUD-Modi & Waffen
- Ballistikdateien & CCIP
- Radar & Locks
- Datalink & RWR
- Kameras (WIP), optischer Pod & Jammer
- Tankgruppen, Droptanks & Abwurfgruppen
- Stores & Konturen
- Navigation & UFC
- Warnungen & PULL UP
- Schalter & Drehknöpfe
- Mini-LED-Anzeige
- Editor-Einstellungen
- Speichern & Updates
- Leistung & Speicher
- Probleme & Grenzen
- Flugzeugsets & F-35-Panorama
- Pages exportieren & importieren
- Listen scrollen
- Warntöne & Lautsprecher
- Rollenanzeige, Slider & Rändelknopf

## Start & Überblick

Cockpit Excelence erweitert Flyout um frei konfigurierbare Cockpit-Anzeigen und Bedienelemente. Der Mod entsteht mit Unterstützung von ChatGPT/Codex (OpenAI), einschließlich Programmierung, Modellen und Dokumentation. Ideen, Referenzen und Rückmeldungen aus dem Spiel kommen von apfel.

1. Im Hangar unter CE ein Teil platzieren und auswählen. Falls der CE-Reiter fehlt, findest du die Teile unter Interior. Beim Skalieren bleiben die Schraubenköpfe rund.

Mini LED und Rollenzähler erlauben unter Typography bis zu 256 px für den Wert. Die automatische Anpassung kann die Ziffern verkleinern. Bei mechanischen Rollen begrenzt das Druckfeld die Größe. Die Bibliothek enthält 73 Teile: MFDs, HUDs, UFCs/UFCD, Radar- und RWR-Gehäuse, Warnleuchten, Schalter, Drehknöpfe sowie ein Mini-LED-Display.
2. Den Editor-Knopf am linken Rand oder im Stock-Menü des Teils verwenden. Standard-Tastenkombination: Ctrl+F8. Unter Einstellungen ist sie frei änderbar.
3. Unter Displays das Teil wählen, unter Pages/Seiten seine Seite und deren Widgets bearbeiten. In der Vorschau werden Daten und Symbole angezeigt; ohne Flug erscheinen Vorschaudaten.
4. Mit Save das Cockpit-Layout speichern. Das Flugzeug zusätzlich in Flyout speichern, insbesondere nach Änderungen an Teilen, Größe oder Achsen.

Die Gehäuse orientieren sich an F/A-18, Gripen, Eurofighter, Tornado, MiG-29/Su-30 und einem frühen F-16A. Hinzu kommen generische Formen, CRT-Radare und verschiedene RWR-Module. Es sind an Flyout angepasste Modelle und konfigurierbare Instrumente. Beschriftungen auf einem Gehäuse bedeuten nicht, dass alle Systeme des Vorbilds simuliert werden.

Neu in 0.4.0: Rafale-, F-22-, F-35- und JF-17-Stile, echte geteilte F-35-Seiten, Seitenübertragung, scrollbare Listen, erweiterte HUD-Werte, Warnklänge, Stallwarnung sowie Rollenanzeige, Slider und Rändelpotentiometer. Die Teileauswahl zeigt jetzt Vorschaubilder der tatsächlichen Modelle. Cockpit Excelence bleibt ein Cockpit-Mod; Flügel, Klappen und andere Flugzeugbauteile gehören nicht zu seinem Umfang.

Neu in 0.4.1: Der öffentliche Name lautet Cockpit Excelence. Die technischen Teile-, DLL- und Speicherpfade bleiben zur Kompatibilität erhalten. Überarbeitete flache UFC-/MFD-Ränder, hellere Modellvorschauen, ein lackierbares mechanisches Rollenanzeige-Gehäuse, Autopilot-Zielwerte und zusätzliche HUD-Sperrflächen ergänzen die bisherigen Funktionen. Interne Vergleichsschalter und Diagnoseanzeigen gehören nicht zur öffentlichen Oberfläche.

Ab 0.4.2: Ein External-mod-content-Widget nimmt registrierte RGBA-Bilder und begrenzte Zeichenbefehle anderer Mods an. Neue Stock-FLIR- und GPS-Zielaktionen schreiben ausschließlich bei einer ausdrücklichen Aktivierung. Diese Erweiterungen sind noch nicht Teil der öffentlichen 0.4.1. Kamera, native Zielbewegung und GPS-Positionierung müssen im Spiel geprüft werden.

## Cockpit · Sitz und Hebel

Öffne mit Strg+F8 den Reiter Cockpit. Wähle ein Set oder kombiniere Sitz, Steuerknüppel und Schubhebel. Unsichtbar blendet den jeweiligen Hebel samt Schaft aus. Das Schubhebelgehäuse bleibt sichtbar, die Steuerung bleibt aktiv. Ganzes Set → Original stellt die Flyout-Modelle und beide Handpositionen wieder her. Die Finger bleiben offen. Stelle für jeden Griff die Handposition in cm und die Drehung in Grad ein. Positive Werte verschieben die Hand nach rechts, oben oder vorne. Beim Griffwechsel wird die zugehörige Hand zurückgesetzt, beim Setwechsel werden beide zurückgesetzt. Speichern übernimmt die Auswahl für dieses Flugzeug. Die Standardvorlage behält das Original. Der Eurofighter hat zwei gemeinsam bewegte Schubhebel. Die Tasten am Griff sind optische Details. Die alten Sets Modern und Klassisch bleiben in gespeicherten Flugzeugen erhalten. Den Ledersitz findest du unter Airliner.

Wähle für F-16, F/A-18 und Eurofighter unter Cockpit → Montage zwischen Mittelknüppel und Sidestick. Die Sets starten bei der F-16 mit Sidestick, bei F/A-18 und Eurofighter mit Mittelknüppel. Beim Sidestick bleiben Sockel und Faltenbalg fest. Seiten tauschen und spiegeln legt den Schub nach rechts und den Knüppel in die linke Hand. Der Mittelknüppel bleibt mittig. Handkorrekturen wandern mit dem Griff. Die Schubumkehr links und rechts bezieht sich weiter auf die Seite aus Pilotensicht. Beim Steuerhorn dreht Rollen den Griff um bis zu 75° nach links oder rechts. Ziehen und Drücken schwenkt die Säule um bis zu 10°. Die Schubhebel der Mod schwenken im Flug um feste Drehpunkte. Im Hangar stehen sie mittig. Das Standardmodell von Flyout behält seine ursprüngliche Bewegung. Unter Cockpit → Schubhebelblock verschiebst du Gehäuse, Haupthebel, Zusatzhebel und die zugehörige Hand gemeinsam. Positive Werte gehen nach rechts (X), oben (Y) und vorne (Z). Pro Achse sind ±100 cm in 0,25-cm-Schritten und ±180° lokale Drehung in 1°-Schritten möglich. Speichere die Einstellung für dieses Flugzeug. Bei seitlicher Montage gibt es dieselben sechs Felder für den Sidestick. Sie verschieben und drehen Sockel, Drehpunkt, Griff und Hand gemeinsam. Den Abstand der Hand zum Griff stellst du separat ein. Der Mittelknüppel ignoriert die Werte für den Sidestick. Beim Modellwechsel bleiben beide Einbaupositionen gespeichert. Zurücksetzen löscht nur die sechs Werte in der gewählten Zeile. Ganzes Set → Original setzt beide Positionen und die Spiegelung zurück. Die Haupthebel teilen sich die Flyout-Schubachse. Für die Spitfire kannst du eine Achse für die Propellerverstellung wählen, bei der Bf 109 eine freie Zusatzachse. Beim Airliner belegt „Wie links“ beide Umkehrhebel mit derselben Achse. Für getrennte Schubumkehr wählst du rechts eine zweite Achse. Pro Achse kannst du die Richtung umkehren. Die Belegung bleibt beim Modellwechsel erhalten und ist anfangs leer.

Wähle im Reiter Cockpit unter den Händen eine beschreibbare Achse oder lege im Hangar mit + eine neue Achse von 0 bis 1 an. Verbinde die Achse im Flugzeug mit der gewünschten Funktion, etwa dem Umkehrschub. Speichere das Cockpit und das Flugzeug. Im Flug hältst du die Cockpit-Klicktaste (standardmäßig Alt) und ziehst den Zusatzgriff mit links oder benutzt das Mausrad. Ein kurzer Klick schaltet einen Schalter oder die Schubumkehr um. Die Hebel folgen auch Eingaben über andere Bedienelemente.

Unter Steuerknüppel gibt es für die Bf 109 den KG 12 A und den KG 13 B. Grifftasten und Auslösegriffe sind Modellmerkmale. Kamera und Kollision bleiben unverändert. Die Modelle orientieren sich an realen Vorbildern. Voraussetzung ist das Standardcockpit.

## Jammer, Datentabelle und Druckknöpfe

Im Seiteneditor Jammer oder Datentabelle hinzufügen. Beim Jammer 1–8 sichtbare Kanäle ab CH 1 wählen. CH−/+ wechselt die Auswahl, LO−/+ und HI−/+ ändern die Grenzen in MHz. Je Kanal sind bis zu 1500 MHz Abstand möglich; die jeweils andere Grenze bleibt stehen. Ausblenden schaltet keinen Kanal ab. Für einen Poti unter Flugzeugsystem-Ausgang den Jammer und CH low/high (MHz) wählen. Tasten können per Systemsteuerung einen Wert setzen, erhöhen oder verringern. In der Tabelle Zeile und Spalte wählen: Text eintragen oder Datenquelle, Teiler und Nachkommastellen einstellen. Bei Druckknöpfen unter Aussehen die Tastenkappe wählen.

## Rotary Pointer & Runddisplay

Unter Bedienteil beim Drehknopf die Skala aktivieren. Schriftgröße und Radius sind unabhängig; 100 % entspricht dem bisherigen Aussehen. Schalte einzelne Skalenstriche ab Position 0 aus. Die Beschriftung bleibt stehen. Das Teil Small Round Instrument Display startet mit einem klassischen Fahrtmesser. Wähle sein Rundinstrument-Widget im Seiteneditor, um Datenquelle, Skala und Farben zu ändern. Der Anzeigeteiler kürzt Messwert und Skalenbeschriftung. Bei ×100 zeigt das Instrument für 10 000 ft den Wert 100 an.

## Rundanzeigen glätten

Unter Seiten das Rundinstrument oder die Doppelzeigeranzeige auswählen. Im Bereich Inhalt die Glättung aktivieren und die Glättungsart wählen.

Exponentiell beruhigt schwankende Messwerte. Die Glättungszeit ist von 50 bis 2000 ms einstellbar. Bei 250 ms legt der Zeiger in einer Viertelsekunde etwa 63 % eines Sprungs zurück. Diese Einstellung bleibt in älteren Profilen erhalten.

Linear begrenzt die Geschwindigkeit in Prozent des gesamten Skalenbereichs pro Simulationssekunde. Bei einer Klappenstufe von 0 bis 4 und 60 %/s läuft der Zeiger in 1,67 s von 0 auf 4. Eine Stufe dauert 0,42 s. Das gilt auch beim Einfahren. Ist die tatsächliche, bereits bewegte Klappenposition die Datenquelle, kannst du die Glättung ausschalten.

Zahlen und Zeiger bewegen sich gemeinsam. Warnfarben und Steuerungen reagieren direkt auf den Messwert. Die Glättung ist standardmäßig aus.

## Nullpunkt, Warnfarben und Rundskalen

Im Seiteneditor das Balken- oder Rundinstrument wählen. Bei Balken, Bogen und Segmenten wächst die Füllung ab dem optionalen Nullpunkt in beide Richtungen. Jeder der drei Farbbereiche hat eigene Grenzen und eine Farbe. Bei Überschneidung gewinnt die höhere Bereichsnummer. Bei Zeigerinstrumenten lassen sich Breite und Dreieckspfeil einstellen. Vollkreis verteilt den Messbereich auf 1–100.000 Umdrehungen. Die drehbare Skala läuft an einem festen Zeiger auf 12, 3, 6 oder 9 Uhr vorbei. Ihre Zahlen stehen dort aufrecht. Teilstriche zwischen Hauptmarken sind bei allen Rundskalen einstellbar. 0 blendet sie aus.

## Triebwerksschalter, Schutz und Pilztaster

Beim Schalter unter Flugzeugsystem-Ausgang das Triebwerk und die Funktion wählen. Bei drei Stellungen mit getrennten Ausgängen lassen sich unten und oben jeweils eine Achse oder Triebwerksfunktion zuweisen. Die Mitte setzt beide Inaktivwerte. Auf einer Wippe mit drei Stellungen zeigt OFF|AUTO|ON den Text AUTO in der Mitte. OFF||ON lässt sie frei. Für einen Anlasser den Schalter in die Mitte zurückfedern lassen. Unter Bauteil-Aussehen können seitliche Schutzbügel, Klappdeckel, Flachpaddel und eine LED auf der Platte oder im Kopf gewählt werden. Die Platten-LED benötigt eine sichtbare Beschriftungsplatte. Im Flug mit der eingestellten Bedien-Modifikatortaste und Linksklick den Deckel öffnen, erneut klicken zum Schalten. Rechtsklick mit derselben Taste öffnet oder schließt den Deckel. Ein geschlossener Deckel sperrt die Betätigung. Der separate Pilztaster federt standardmäßig zurück. Beim Bogenhebel sind in Bauteil-Aussehen beide Endwinkel im Schlitz und die Länge vom Drehpunkt bis zur Griffmitte in cm einstellbar.

## Slider, Bogenhebel & Handrad

Für das Fahrwerk den Ausgang des Bogenhebels auf die Standardachse Landing gear setzen. Das gilt auch für RaycastLG. Slider Control, Arc Lever und Trim Handwheel sind Cockpit-/Interior-Teile. Unter Displays > PART APPEARANCE oder im Stock-Menü können Gehäuse, Griff/Rad, Frontplatte, Skala/Zeiger und Führung eingefärbt werden. Eine eigene Gehäusefarbe benötigt Housing override; sonst bleibt die normale Flyout-Lackierung maßgeblich. Schrauben sind standardmäßig ausgeblendet.

Den Bogenhebel mit Alt und linker Maustaste ziehen. Unter Darstellung die Winkelgrenzen zwischen −55° und +55° wählen. Unter Bedienteil → Skala anzeigen folgt die Skala dem tatsächlichen Hebelweg. Raststufen aktivieren und Anzahl der Schritte einstellen. Bei vier Schritten sind die Stellungen 0 bis 4 markiert. Stufe 0 liegt am unteren Anschlag, auch bei umgekehrtem Ausgang. Bei engen Abständen entfallen einzelne Zahlen, alle Striche bleiben erhalten. Ohne Raststufen bleibt die Skala unnummeriert. Unter Darstellung → Griff hat der Slider die Optionen Schieber und Rundkopf. Beim Bogenhebel wählst du zwischen Quergriff, Kugel, Scheibe, Klappenprofil, Fahrwerksrad mit glatter Felge und Spoiler.

Unter Bedienteil kannst du eine Sicherheitssperre in einer oder beiden Richtungen einstellen. Wähle den Übergang zwischen zwei Raststufen oder bei stufenlosem Weg die Position in Prozent. Stufe 0 liegt links oder unten. Der rote Riegel lässt sich mit Alt + Rechtsklick auf das Teil für den nächsten Zug lösen. Beginne innerhalb von vier Sekunden oder rechtsklicke beim Ziehen. Beim Loslassen verriegelt er wieder. Verwende bei geänderter Tastenbelegung deine Cockpit-Taste anstelle von Alt. Externe Achsen und Federrückstellung bleiben frei.

Unter Bedienteil → Mechanischer Zeiger läuft ein gelber Schieber auf einer eigenen Führung. Simulierte Bewegung folgt dem Sollwert mit der angegebenen Geschwindigkeit. 60 %/s entsprechen 1,67 s für den ganzen Weg. Für eine echte Rückmeldung wähle Datenquelle und trage die Messwerte für die beiden Ausgangsstellungen ein. Bei 0–37° beispielsweise 0 und 37, wenn die Quelle Grad liefert. Umkehren gilt auch für den Zeiger. Im Editor steht er zur Vorschau mittig. Bei fehlendem Signal oder identischen Grenzen ist er im Flug ausgeblendet. Beide Funktionen sind standardmäßig aus.

Es gibt keine untere LEVER-/Zahlenanzeige. Minimum/Maximum, Reverse, Rastschritte und Federrückstellung betreffen die vorhandene Slider-Ausgabe.

Trim Handwheel ist ein seitliches geschlossenes Handrad ohne Speichen mit Randmarkierung und optionaler Kurbel. Internal.5 übernimmt den freigegebenen Entwurf: geschlossene Rad- und Anzeigeseiten, glattere Rundungen, Markierung auf der äußeren Lauffläche und ein bis zur Metallstufe verlängerter, abgerundeter Griff. Der Anzeigedurchmesser ist halbiert und der Bogen umfasst insgesamt 65°. Die mitlaufende Anzeige sitzt direkt auf dem gebogenen Träger. Show handwheel curved indicator and bow blendet Anzeige, Bogen und Halterungen gemeinsam aus. Show handwheel crank handle schaltet die Kurbel unabhängig davon. Alt+Ziehen oder Mausrad bedient das Rad; Skala, Drehbereich, Schritte und Empfindlichkeit bleiben einstellbar.

Mirror handwheel for opposite cockpit side spiegelt die ganze Baugruppe für die andere Cockpitseite. Die Beschriftung der Anzeige bleibt lesbar. Die Ausgabeachse und ihr Wertebereich werden nicht umgekehrt; dafür steht weiterhin Reverse zur Verfügung. Die Option gilt einzeln pro Trimrad und bleibt beim Speichern/Laden erhalten.

Green band from und Green band to legen den grünen Bereich in den Werten des gewählten Ausgangs fest. Beispiel: Bei Minimum -1 und Maximum +1 markieren -0,2 bis +0,2 den Mittelbereich. Bei physikalischen Ausgängen gelten die angezeigten Einheiten. Die Grenzen werden für die Darstellung sortiert und auf den Ausgangsbereich begrenzt; liegt das Intervall ganz außerhalb, wird kein grüner Bereich angezeigt. Reset green band to middle 20% stellt den mittleren Fünftelbereich des aktuellen Ausgangs wieder her. Die Farbe bleibt separat einstellbar.

Alle drei Teile verwenden vorhandene Standard-/Custom-Achsen oder Aircraft system output, zum Beispiel Trimmung, Autopilot-Zielwerte oder EO-Kamerazoom. Quelle und Wertebereich zuerst konfigurieren; fehlende Custom-Achsen gegebenenfalls im Hangar erstellen. Die Anzeige allein sendet keine zusätzlichen fortlaufenden Steuerbefehle. Der gebogene Bildschirm wird bei normalen Wertänderungen nicht geometrisch neu aufgebaut. Native Darstellung und Bedienung müssen im Spiel geprüft werden; Kamera/FLIR bleiben WIP.

## Seiten & Editor

Unter Seiten oder Einstellungen zeigt Ungenutzte Seiten aufräumen die Löschvorschläge für das aktuelle Flugzeug. Nach dem Löschen stellt Rückgängig die Seiten wieder her.

Jedes Flugzeug speichert seine eigenen Seiten. Als Standard speichern legt eine Vorlage für neue Flugzeuge an. Wenn Flyout die Teilenummern ändert, folgen gespeicherte Datenquellen und Schalterausgänge ihrem Bauteil. Das gilt auch für beide Seiten eines Dreiwegeschalters. Unter Erscheinungsbild lässt sich die Hinterleuchtung für Skalen und Schalterbeschriftungen je Teil einschalten. Unter Einstellungen → Leistung steuert „Cockpit mit Displayfarben beleuchten“ das Licht der Bildschirmflächen. Bei 100 Prozent ist das Umgebungslicht so hell wie zuvor bei 300 Prozent. Gespeicherte Lichtstärken werden umgerechnet. Ein dunkler Bildschirm wirft entsprechend wenig Licht auf Rahmen und benachbarte Instrumente. Mit dem HUD-Dimmer lässt sich die Symbolik für Tageslicht heller stellen.

Im Menü Widget hinzufügen zuerst ein Thema und dann das Widget wählen. Unter Seiten hat jedes gewählte Widget die Bereiche Inhalt, Schrift, Farben und Anordnung. Die Suche über den Einstellungen findet Felder in allen vier Bereichen des Widgets. Mit den Pfeilen oder der Eingabetaste zwischen Treffern wechseln. Unter Displays liegen Bauteileinstellungen, Seitenfreigaben, Anzeige und die vorhandenen Bedienelemente in eigenen Bereichen. Tasten und Drehknöpfe lassen sich entsprechend der sichtbaren Ausstattung des gewählten Teils zuweisen.

Schalter, Taster, Drehregler, Hebel und Schalthebel öffnen den Reiter Bedienteil. Unter Erscheinungsbild passt du Gehäuse und Griff an. Bei Displays findest du die Seitenliste unter „Seitenfreigaben anzeigen“. Die Auswahl links bestimmt die Anzeige. Die Seitenwahl oberhalb der Vorschau bestimmt die Seite, die gerade bearbeitet wird. Ein Klick auf ein Widget öffnet rechts seine Optionen. Widgets ziehen; an der rechten unteren Ecke skalieren.

Verfügbare Inhalte: Horizont/PFD, HUD, Zahlen, Balken, Rundinstrumente, Text, Radar, RWR/MAW, Triebwerke, Kraftstoff, Waffen/Munition, Reichweiten-/Ausdauerabschätzung, Warnungen, UFC, Navigation, Zeichnungen, Stores-Diagramm, Waffenauswahl und 7-/14-Segment-Einzelwert. Einige Teile verwenden eine feste Spezialseite.

Rasterung auf Pages: deaktiviert, 1 %, 2,5 %, 5 % oder 10 %. Sie gilt für Widgets und Konturpunkte. Der Testmodus schaltet die Vorschau auf die zugewiesenen Tasten-/Regleraktionen um. Im Flug können dabei echte Stellbefehle ausgelöst werden.

Undo/Redo gilt für Layoutänderungen im Cockpit-Editor, nicht als Rückgängig-Funktion für bereits ausgeführte Flugzeugbefehle. Save sichert das aktuelle Layout; Save as default legt eine Vorlage für neue Layouts an. Reload verwirft ungespeicherte Layoutänderungen nach Bestätigung. Reset layout und Reset this part setzen das ganze Layout bzw. das gewählte Instrument zurück.

Displays enthält freigegebene oder gesperrte Seiten, feste Seiten, Helligkeit, Radar-Skala, Hardware- und Knopfbelegungen. Appearance/Erscheinungsbild enthält Bildschirmfarben und Schrift für Titel/Tasten. Gehäuseoptionen befinden sich unter Displays bei PART APPEARANCE. Settings/Einstellungen enthält die modweiten Editor-Optionen.

## Messwerte & Einheiten

Unter Quellengruppe Flight findest du die Datenquelle Hydraulikdruck. Sie liefert im Flug den Wert des serienmäßigen Hydraulikinstruments für das gesamte Flugzeug. Die Skala startet bei 0 bis 100 PSI und kann angepasst werden. Ohne Messwert erscheint ---. Die Pumpenleistung eines einzelnen Triebwerks findest du weiterhin bei den Triebwerksdaten.

Unter Anzeigeeinheit stehen für Druck Pa, kPa, bar und PSI und für Temperatur K, °C und °F zur Wahl. Die Auswahl gilt für das jeweilige Widget, die Zeile oder die Tabellenzelle. Zahlen, Balken, Rundinstrumente und weitere Widgets können Daten aus einzelnen Triebwerken, Tanks, Magazinen, Systemen und Achsen verwenden. In der Datenquellen-Auswahl das konkrete Bauteil und den Wert wählen. Eigene Namen helfen bei mehreren gleichen Komponenten.

Beispiele: IAS/TAS/Bodengeschwindigkeit, Mach, Höhe, Radarhöhe, Steig-/Sinkrate, Kurs, Nick-/Rollwinkel, g, Anstellwinkel, Drehzahl, Temperatur, Schub, Verbrauch, Kraftstoff, Munitionsstände, Navigation und Warnzustände. Verfügbar ist, was das eigene Flugzeug und Flyout bereitstellen.

Oben im Editor metrisch oder imperial wählen. Metrische Geschwindigkeiten lassen sich zusätzlich zwischen m/s und km/h umstellen. Physikalische Skalenbereiche bleiben beim Einheitenwechsel erhalten. Dezimalstellen, Wertebereich, Titel, Einheit, Beschriftungsgröße und Darstellung sind je nach Widget einstellbar.

Die Kraftstoffreserve-/Ausdaueranzeige schätzt verbleibende Zeit und Reichweite aus dem aktuellen Verbrauch und der Bewegung. Das ist keine Garantie für die spätere Flugstrecke. Fehlende Daten können als --- erscheinen; das ist nicht derselbe Zustand wie ein gemessener Wert 0. Eine Vorschau ohne gültige Flugdaten bestätigt noch keine funktionierende Sensorverbindung.

External mod content: Der liefernde Mod registriert eine stabile Kennung wie my-mod/status. Im Widget die Quelle wählen oder die Kennung eingeben, danach Contain/Stretch/Cover und die Zeit bis zur Veraltungsanzeige einstellen. 0 behält das letzte Bild unbegrenzt. Fehlende, noch nicht befüllte oder veraltete Quellen melden ihren Status und können wieder verbunden werden. Das Widget nutzt die normale MFD-/UFC-Rasterseite einschließlich Leistungsbudget und Einfrieren. Es projiziert keine externen Bilder auf ein kollimiertes HUD. Die v1-Schnittstelle verwendet den vorhandenen CPU-Rasterpfad zur GPU-Textur; sie ist kein neuer GPU-Renderer. Modder-Dokumentation und Beispiel liegen im getrennten Quellcodepaket.

Interne 0.4.2: Neue Quellen für elektrische Stock-Motoren, eigenständige Stock-Raketenmotoren sowie Airframe-Excelence-Raketen-, Druckluft- und Hydraulikantriebe. Diese erscheinen auch in der Triebwerksliste; über deren Spaltenwahl die gewünschten Werte aktivieren. Einzelwerte lassen sich ebenso in Zahlen, LED, Rollenanzeige, Balken und Warnungen verwenden. Getriebe erscheinen in der Quellen-Gruppe Gearboxes: nativer Gangindex, Gesamtübersetzung, Ein-/Ausgangsdrehzahl, Kupplungsbefehl und tatsächlicher Kraftschluss. Der Gangindex ist nullbasiert und ist keine automatisch behauptete Gangnummer. Fehlende oder ungültige Werte bleiben unbekannt statt als Null zu erscheinen. Airframe wird optional über seine bereits geladene öffentliche Schnittstelle gelesen; es ist keine Pflichtabhängigkeit.

## Farben & Schriften

Farbe, Schriftgröße, Beschriftung, Einheiten, Hintergrund, Rahmen und Skalen lassen sich je nach Widget getrennt bearbeiten. Auto fit passt geeignete Texte an den verfügbaren Platz an. Zeichnungen bieten einfache Formen, Linien und eigene Konturen.

Eingebaute Schriften umfassen Pixel, Condensed, Bold sowie 7- und 14-Segment. Die 14-Segment-Schrift ist eine für den Mod erstellte Zeichendarstellung und steht auch bei HUD- und Hardware-Texten zur Verfügung.

Use loaded game font / Use in-game font verwendet eine geladene Unity-Spielschrift, sofern sie für das Element verfügbar ist. TMP-Einträge sind aus dieser Auswahl ausgeblendet. Eine aktivierte Spielschrift hat Vorrang vor der eingebauten Schriftwahl; zum Verwenden der Segment-Schrift die Spielschrift ausschalten.

Unter Erscheinungsbild (Bedienteile) oder Displays → PART APPEARANCE (Anzeigen) lassen sich abhängig vom Teil Schrauben, Gehäusefarbe, Schalter-/Reglerkopf, Beschriftungsschild, Kunststoff, Gravur und Materialeigenschaften anpassen. Physische Größe und Platzierung im Hangar mit Flyouts Werkzeugen ändern. Bereits vorhandene Gehäuse behalten ihre modellierten Tastenpositionen.

Neue Teile blenden Montageschrauben standardmäßig aus. Eine ausdrücklich gespeicherte Schraubeneinstellung bleibt erhalten. Das native Gehäuse der mechanischen Rollenanzeige wird im Hangar wie das übrige Teil lackiert; die optionale Gehäuse-Farbüberschreibung im Cockpit-Editor hat Vorrang. Seine Schrauben sitzen am Gehäuse. Die Bildschirmränder der UFCs/MFDs und der Mini-LED-Anzeige liegen flach am Gehäuse. Sonnenschutz und Bedienelemente behalten ihre jeweilige Bauform.

Schalthebel-Fläche/Seite, Gassenmarkierungen und Gangbeschriftung sind getrennt einstellbar. Die drei Farbregler stehen unter Bedienteil bei den Schalthebeloptionen und unter Erscheinungsbild. Die Fläche nutzt jetzt den normalen gespeicherten Seitenhintergrund; Änderungen aktualisieren auch eine zuvor wiederverwendete Anzeige. Gehäusefarbe und Schraubensichtbarkeit bleiben unter PART APPEARANCE separat. Bisherige gespeicherte Seitenfarben werden übernommen, nicht durch neue Modellfarben ersetzt.

## Module & Zusatzinstrumente

Im Mod Manager unter Anzeigen & Navigation die Instrumente aktivieren. Unter Seiten findest du die Gruppen Fluginstrumente und Zusatzinstrumente. Farben für HSI und beide Zeiger unter Farben einstellen. Beim Doppelzeiger lassen sich unter Inhalt die Zahlen unten ausblenden und Form und Breite je Zeiger ändern. Unter Inhalt tauscht Skalenband spiegeln die Seiten von Skala und Wertfeld. Bei waagerechten Bändern wechseln sie zwischen oben und unten. Richtung umkehren ändert separat die Laufrichtung. Der Verlauf zeichnet bis zu fünf Minuten auf, während die Seite sichtbar ist. Die Checkliste hat bis zu zwölf Zeilen. Antippen oder die Aktion Checkliste weiter zuweisen. RESET löscht die Haken. Fahrwerk erkennt RaycastLG und LandingGear. DN bedeutet ausgefahren, MOV Zwischenstellung und UP eingefahren. Bei manuellen Quellen gilt 0 für DN und 1 für UP. THR zeigt den aktuellen Schubhebelwert pro Triebwerk, TT4 die Temperatur an Station 4 in Kelvin. ECAM und EICAS bieten Triebwerke, Kraftstoff und Systeme sowie eigene Rundanzeigenstile. Ein Strich steht für fehlende Daten.

## Tasten & Achsen

Standard im Cockpit: Alt+Linksklick für Tasten; Alt+ziehen oder Mausrad am Regler für Drehknöpfe. Unter Einstellungen lässt sich die Zusatztaste ändern oder vollständig abschalten. Die linke Maustaste bleibt dieselbe.

Randtasten, Widget-Tasten, UFC-Tasten und Regler können Aktionen erhalten: Seite direkt/weiter/zurück, Strom, Helligkeit, Kontrast, Radar-Skala/-Modus/-Filter, RWR-Stil, HUD-Modus, UFC-Eingabe, Navigation, Autopilot, Warnungsquittierung sowie unterstützte Triebwerks-, System- und Achsenbefehle. Bei Bedarf ein anderes Ziel-Display wählen.

Unter Inputs/Eingaben vorhandene Flyout-Achsen binden. Trigger löst beim Überschreiten der Schwelle einmal aus; vor dem nächsten Auslösen die Achse wieder zurücknehmen. Weitere Modi steuern Seite, Helligkeit, Radar-Skala oder Display-Strom kontinuierlich. Eingangsbereich und negative Richtung passend zur Achse einstellen.

Für einen externen HUD-Stromschalter die Achse als Display power an das HUD binden. Für einen externen Dimmer Brightness wählen: im üblichen Bereich 0…1 ergibt das 0…2 Anzeigehelligkeit; 0 ist dunkel. Normale Achsen- und Systembefehle wirken im Flug, nicht als Änderung des Hangar-Vorschaumodells.

Native Systemausgänge unterstützen unter anderem Batterie und Fuel dump; verfügbare Triebwerks-/Achsenfunktionen im jeweiligen Ziel auswählen. Fahrwerksachse: 0 = ausgefahren, 1 = eingefahren. Lights liest und schaltet das Stock-Licht (0 aus, 1 ein). Als Schalterausgang oder Eingang std:Lights auswählen. Nicht jede eingelesene Achse ist auch beschreibbar.

Für eine gemeinsame Seitennavigation eine Seitentaste in der Vorschau wählen und Diese Seitentaste auf allen Seiten anzeigen aktivieren. Beschriftung und Aktion gelten dann auf allen bestehenden und später angelegten Seiten dieses MFD. Auch die Zuweisung zu einer neuen Zielseite muss nur einmal vorgenommen werden. Abschalten stellt die vorherigen seitenspezifischen Tasten wieder her. Feste Gehäusebeschriftungen verwenden bereits gemeinsame Tasten.

Neue Aktionen: WeaponSelect mit select:Waffenname, next, previous oder none wählt über Flyouts Waffenverwaltung; leere Systeme werden beim Durchschalten übersprungen. SystemControl kann Stock-Smokepods ein-, aus- und umschalten. Eigenständige modulare Raketenmotoren können ausgelöst werden. Gehört ein Motor zu einer Missile, wird die Einzelzündung sowohl in der Auswahl als auch unmittelbar beim Auslösen gesperrt. Hardpoint-Montage hebt diese Sperre nicht auf. Einmal gezündete Motoren lassen sich dadurch nicht zurücksetzen; Null-/Aus-Kommandos zünden nicht. Stock-Aktionen stehen im Flug zur Verfügung.

System control → Gearboxes bietet Gangindex und manuelle Kupplung. Set wählt einen Index; Increase/Decrease schaltet nach nativer Eintragsreihenfolge weiter. Der Befehl schreibt Gangindex und Gesamtübersetzung einmal wie die Stock-Tastatursteuerung. Unbekannte Indizes werden nicht geschätzt. Kupplungsbefehl: 0 % offen, 100 % eingerückt; die Übersetzung zum nativen Eingang 0 = eingerückt / 1 = offen erfolgt intern. Bereits belegte Stock-Kupplungsachsen bleiben erhalten; dann den verbundenen Achskanal benutzen. Der separate Wert Actual clutch engagement zeigt den tatsächlichen Kraftschluss, der in Neutralstellung auch bei eingerücktem Kupplungsbefehl null sein kann. Slider, Drehknopf und Schalter können dieselben verfügbaren Getriebebefehle wählen. Airframe-CVTs bleiben hinsichtlich Gangindex schreibgeschützt.

## HUD & Horizont

Am Teil HUD Glass Only lässt sich das vertikale Sichtfeld pro Glas einstellen. HUD-Farben werden im Flug auch ohne Öffnen des Editors übernommen. Die physische HUD-Geometrie benötigt weiterhin eine aktuelle Farbpalette; diese wird beim ersten Flugbild, nach Farbänderungen und nach einem Wechsel aus der Editoransicht aktualisiert. Bei unveränderten Farben wird der Upload wiederverwendet. Die Lageleiter und ihre Zahlen werden hinter dem Kompassbereich unterbrochen, ohne die Außenansicht abzudecken. Abstand zwischen Kompasszahlen, Teilstrichen und Kurszeiger richtet sich nach der Schriftgröße; bei großen Schriften werden weniger Zahlen beschriftet. Die Palette unterstützt auch schmale HUD-Texturen.

Horizont und HUD bieten Fluglage, Kurs, Geschwindigkeit/Höhe und optionale Flight Path Marker, Lock-Markierungen und Warnungen. Verfügbare Stile orientieren sich an Hornet, Gripen, Eurofighter, Tornado, MiG-29/Su-30 und F-16A. Symbole und Anordnung lassen sich an das eigene Cockpit anpassen.

HUD Glass Only ist eine einzelne Scheibe für selbst gebaute Halterungen. Andere HUDs besitzen Gehäuse und Bedienelemente. Montagewinkel 0°, 90°, 180° und 270° erlauben auch Wand-/Deckenaufbauten. Die übrige Position, Neigung und Teilgröße im Hangar einstellen.

Neue HUDs starten mit 10° vertikaler FoV. Bereits gespeicherte Sichtwinkel bleiben unverändert. FoV, Schriftgröße, Symbolgröße, Strichstärke und Farbe beeinflussen die Lesbarkeit. Die optischen HUD-Symbole verwenden kontinuierliche Geometrie. Glas-Tönung und Deckkraft sind unabhängig vom Symbol-Dimmer.

Show built-in HUD knobs blendet eingebaute Regler einschließlich ihrer Klickflächen aus. Externe Regler über Achsen binden, siehe Tasten & Achsen. Beim Hornet-HUD ist kein zusätzlicher AOA-Indikator erforderlich; Fluglagestil und gewünschte Anzeigen im Widget konfigurieren.

Die Vorschau zeigt die Anordnung, ersetzt aber keine Sichtprüfung vom tatsächlichen Pilotenplatz. Wenn etwas abgeschnitten oder zu klein erscheint: FoV, Teilgröße, Augenposition, Widget-Bereich und Symbolgrößen gemeinsam prüfen.

Unter den HUD-Wertoptionen Höhe und Geschwindigkeit unabhängig durch 1, 10, 100 oder 1000 teilen. Beispiel: 555 ft wird bei Faktor 10 und Kürzen zu 55; die Einheit zeigt X10 ft. Dezimalstellen und Kürzen/Runden sind einstellbar. Die Telemetrie und Warnschwellen bleiben in echten Einheiten. Die Lageleiter wird hinter Kompass, Geschwindigkeits- und Höhenwerten einschließlich Rahmen und Einheiten unterbrochen; native Glyphenhöhen und Überhänge werden berücksichtigt.

Automatische Radarhöhe kann unter einer Schwelle in Metern als zusätzliche R-Zeile erscheinen oder die normale Höhe ersetzen. Eine Hysterese verhindert Flackern. Ungültige Radarhöhe blendet die Zusatzzeile aus beziehungsweise fällt auf normale Höhe zurück. Geschwindigkeit, Höhe und Steigrate haben einzeln zuschaltbare seitliche Skalen mit Position, Seite, Höhe, Spanne, Teilung, eigenem Zahlenfaktor und Dezimalstellen. Höhenskala: ASL, Radar oder automatisch. Die Skalen ändern keine Flugzeugdaten.

In 0.4.1: Radar altitude multiplier skaliert die Radarhöhe getrennt von der normalen Höhe: X1, X10, X100 oder X1000. Beispiel:555ft erscheint mit X10 als55 und der Beschriftung X10 FT. Inherit erhält bei älteren Layouts den bisherigen Höhenfaktor. Die eigene Radar-Skalierung gilt für Zusatzwert, ersetzte Höhenzahl und das Höhenband im Radarmodus. Jedes Band besitzt Additional outward spacing (% HUD width), unabhängig von den großen Zahlen;0 erhält die bisherige Position. Zu weit verschobene Bänder werden weiterhin an der HUD-Glasfläche abgeschnitten. Die Pitch-Ladder berücksichtigt die verschobenen Bänder als Sperrflächen. HUD vertical scale (deg) wird als gewählter Sichtwinkel gespeichert; explizite12° werden nicht mehr automatisch auf40° umgestellt. Glasneigung bleibt eine eigene Einstellung.

Die Lageleiter wird auch hinter Mach (M), g (G), Steigrate, AP-Werten, Radarentfernung und den konfigurierten Modus-/Waffen-/Statuszeilen ausgeblendet. Die Sperrflächen folgen deren tatsächlicher Schriftgröße, Position und Sichtbarkeit. Nur die Leiter wird dort unterbrochen; die Zahlen bleiben sichtbar.

Ab 0.4.3: Neu platzierte Cockpitteile sind auch ohne gespeicherte Teilnummer einstellbar. Layoutänderungen werden nach einer kurzen Bearbeitungspause, beim Schließen des Cockpit-Editors und unmittelbar vor dem Start automatisch gesichert. Beim Ordnerwechsel werden auch bereits automatisch gespeicherte Sitzungsänderungen übernommen. Die Flugzeugdatei selbst wird dadurch nicht gespeichert: Neue Teile und Änderungen am Flugzeug weiterhin mit Flyouts normaler Speicherfunktion dauerhaft sichern. Bei einem fehlgeschlagenen Layout-Schreibvorgang bleibt die Änderung offen und der Start wird zum Schutz des Layouts angehalten; Fehlermeldung prüfen und erneut versuchen.

## Reflektor- und Gyrovisiere

Am festen Spitfire Mk II ändern die beiden Gehäuseringe das Leuchtbild: RANGE steuert den Entfernungswert, BASE die Spannweite. Im festen Leuchtbild verändern sie den Ringdurchmesser und den Abstand der seitlichen Marken. Mit der eingestellten Cockpit-Bedientaste am Ring scrollen oder ziehen. Die Eingaben lassen sich unter Displays → Bedienelemente umbelegen. Das A6M Zero Type 98 hat ein festes, bernsteinfarbenes Ringabsehen. Der Knopf unter dem Stirnpolster regelt die Helligkeit. Unter Displays → Bedienelemente einen Drehknopf des Visiers auswählen. Knopfskala, Zwischenstriche und Skalenzahlen lassen sich für jeden Knopf separat speichern. 0, 5 und 10 markieren relative Drehstellungen. Die Bibliothek enthält feste Reflektorvisiere im Stil von Spitfire Mk II, F4U Mk 8, A-4E und UH-1 XM60 sowie ein zusätzliches Spitfire-Mk-II-Gyrovisier. Die Modelle sind eigene vereinfachte Nachbauten nach Bildvorlagen. Das Reflex sight-Widget kann auch auf anderen Anzeigen verwendet werden.

Unter Reticle pattern das Leuchtbild wählen. Farbe, Durchmesser in Milliradiant, Absenkung, Strichstärke und optisches Sichtfeld einstellen; Helligkeit am Display regeln. Die feste Marke benötigt keine Waffe und keinen Radar-Lock. Gun-/Rocket-Zielmarken sind separat zuschaltbar; dafür die entsprechende Visier-/Ballistikfunktion unter HUD / Waffen aktivieren.

Gyro oder FixedAndGyro ergänzt sechs bewegliche Rauten. Zielspannweite und Entfernung einstellen und das Ziel bei ruhiger Verfolgung zwischen die Rauten nehmen. Ringe und Rauten werden optisch kollimiert wie die übrigen HUDs. Die Spitfire-Gyroknöpfe steuern Helligkeit, Spannweite und Entfernung; externe Achsen oder ReflexControl-Aktionen sind ebenfalls möglich.

Die Gyro-Näherung nutzt Flugzeug-Drehraten, Entfernung und die native bzw. gespeicherte Mündungsgeschwindigkeit. Optional eine eigene Geschwindigkeit setzen, Schwerkraftkorrektur, Dämpfung und maximalen Ausschlag einstellen. Radarentfernung wird nur bei eingeschalteter Option verwendet. Ohne gültige Geschwindigkeit/Drehraten bleibt die berechnete Gyromarke aus. Dies ist eine Vorhalteschätzung und keine vollständige Simulation des mechanischen Originalrechners.

0.4.0 verfeinert Kragen, Polster, Montagebügel und Gehäusedetails aller fünf Modelle. Die Glaskontur wird weiterhin mit der tatsächlichen optischen Fläche geteilt. Gehäuseschrauben bleiben jetzt fest am Gehäuse, statt versehentlich mit der Scheibe geneigt zu werden. Die Modelle bleiben eigene vereinfachte Stilnachbauten; der Gyro ist eine berechnete Näherung.

## HUD-Modi & Waffen

Enable NAV / AA / AG HUD master modes schaltet konfigurierbare Anzeige-Modi frei. Pro Modus lassen sich Leiter, Ziele, Waffenmarken, Waffentext und Modusbeschriftung einstellen. AA berücksichtigt Luftziele und gültige Vorhalteanzeigen; AG Boden-Locks und berechnete Aufschlagmarken. Die Falllinie benötigt eine gültige CCIP-Lösung.

Mode input axis: 0 = NAV, 0,5 = AA, 1 = AG. Alternativ einer Taste HudModeControl mit NAV/AA/AG oder Cycle zuweisen. Diese Modi steuern die Darstellung; sie wählen keine Waffen und schalten Flyouts Radar nicht automatisch um.

Unter HUD / Weapons Gun sight, Rocket sight und Ballistic estimate nach Bedarf einschalten. Waffe/Pod und ballistischen Modus wählen: Auto, LockedTarget oder GroundImpact. Für Bodenaufschläge GroundImpact verwenden. Berücksichtigt werden nur vorhandene Daten und eine gültige Lösung; die berechnete Anzeige ist eine Abschätzung.

Unter HUD-Symbolik oder im Widget Selected weapon lässt sich der Lock-/GPS-Status des modularen Cores einschalten. Bei IR zeigt LOCK ein vorhandenes Suchkopfziel an, NO LOCK einen freien Suchkopf. Ein Koordinaten-Core zeigt GPS SET oder NO GPS für den Zielpunkt des Flugzeugs. Beim Abwählen oder Wechsel auf einen anderen Core-Typ verschwindet die Statuszeile. Die Option ist pro Widget anfangs ausgeschaltet.

Das Widget Selected weapon zeigt die aktuelle native Waffenauswahl. Name, Kategorie und Anzahl sind getrennt schaltbar. Kategorien oder einzelne Waffen filtern, eigene Anzeigenamen sowie Präfix/Suffix vergeben und für keine Auswahl z. B. SAFE oder Ausblenden wählen. Auch das Verhalten bei gefilterten oder leeren Waffen ist einstellbar. Dieses Widget ändert die Waffenauswahl nicht.

Stock weapon GPS target setzt in der internen 0.4.2 den nativen Koordinaten-Zielpunkt einmalig. Das ist eine eigene Aktion und wird nicht automatisch bei jeder FLIR-Bewegung ausgeführt. Navigation-/UFC-Koordinaten oder eigene Dezimalgradwerte sowie Gelände- oder ASL-Höhe wählen. Ungültige Werte, fehlende sphärische Weltkonvertierung oder ein fehlgeschlagener nativer Rückvergleich ändern den bisherigen Zielpunkt nicht. Stock-Zielauswahl bleibt anschließend benutzbar. Der Befehl aktiviert weder Waffen noch Autopilot und löst keinen Schuss aus.

## Ballistikdateien & CCIP

Unter HUD / Waffen lässt sich der dauerhafte Ballistik-Cache einschalten. Er speichert eine lesbare JSON-Datei pro Waffenname, Typ und Variante unter UserData/FlyoutMFD/Ballistics in der Spielinstallation. Dateinamen enthalten zusätzlich einen kurzen Identitätsschlüssel, damit beispielsweise unterschiedliche Kaliber nicht verwechselt werden.

Gespeichert werden Waffenparameter wie Mündungsgeschwindigkeit, Masse, Querschnitt/Widerstandsbeiwert und bei Raketen Schub/Brenndauer. Flugzeuggeschwindigkeit, Schwerkraftrichtung, Wind und die für Raketen benötigte aktuelle Luftdichte stammen weiterhin aus dem laufenden Flug. Die Datei ist keine zuvor aufgezeichnete, starr wiederholte Flugbahn.

Wenn Flyout die Parameter beim Start noch nicht bereitstellt, können passende gültige Dateien sofort verwendet werden. Neue vollständige native Werte aktualisieren die zugehörige Datei. Der Mod prüft im Betrieb und schreibt Änderungen gesammelt spätestens nach etwa 30 Sekunden bzw. beim Beenden; unveränderte Werte werden nicht immer neu geschrieben. Vorige Dateien erhalten eine .bak-Sicherung.

Reload ballistic files liest gespeicherte bzw. selbst bearbeitete Dateien erneut ein. Relearn installed weapons unterdrückt alte Ersatzwerte bis zur nächsten vollständigen Live-Messung, ohne die bisherigen Dateien zu löschen. Native gültige Daten haben Vorrang; automatisches Aktualisieren ist abschaltbar. Bei einem völlig unbekannten Waffentyp ohne Parameter und ohne Datei wird weiterhin zunächst eine gültige Messung benötigt. Beschädigte oder unpassende Dateien liefern keine erfundene Lösung. Der Cache verändert keine Waffe und schießt nicht selbst.

## Radar & Locks

Im C-Scope kann ein horizontaler Balken die Entfernung eines Kontakts darstellen. Nähere Kontakte haben breitere Balken. Ein Radar-Widget benötigt native Radardaten des eigenen Flugzeugs. Ansichten: B, C, L horizontal/vertikal, Fächer horizontal/vertikal, Doppler und PPI. Freigegebene Ansichten lassen sich auf Tasten/Regler legen. Sichtfeld, Skala, Beschriftungen, Farben, Richtung und Zielentfernung sind konfigurierbar.

Mehrere vom Spiel gemeldete Locks werden markiert. Show target distance blendet die Entfernung direkt am gelockten Kontakt ein, getrennt vom Richtungspfeil. In B/PPI/horizontalem Fächer ist die kleine Zahl am Kontakt die Zielhöhe in Tausend: metrisch 1,0 = 1000 m, imperial 1,0 = 1000 ft. Sie ist keine Zielnummer.

Unter Displays → RNG +/- behavior zwischen Verdoppeln/Halbieren, festem Schritt und frei definierten Reichweitenstufen wählen. Die Anzeige verwendet km oder NM passend zu den Einheiten. Reichweitenstufen mit Semikolon trennen, etwa 2,5; 5; 10. Punkt und Komma sind als Dezimalzeichen möglich. Enter oder Übernehmen speichert die ganze Liste. Azimuth/Elevation limit im Widget begrenzen den dargestellten Winkel.

Der zuschaltbare Zielfilter kann Luft-, Boden- und unbekannte Kontakte getrennt behandeln. Doppler zeigt ausschließlich als Luftziel klassifizierte Kontakte. RadarFilterControl kann den Filter bzw. Luft/Boden von einer Taste aus schalten. Der Filter verändert die Anzeige, nicht native Erfassung oder Locks.

Show native antenna steering / sweep liest die vom Spiel gemeldete Antennenrichtung. B zeigt eine Linie, C eine Winkelmarke, PPI/Fächer einen Strahl. Beim Tracking kann die Richtung auf dem Ziel bleiben. Es gibt keine erfundene Suchbewegung; ohne Richtungsdaten erscheint keine Linie.

TEST: override native radar seeker angles ist experimentell. Es setzt Such-/Lock-Halbwinkel der Radarsucher im Flug und stellt Originalwerte beim Abschalten, Flugzeugwechsel oder Eintritt in den Hangar wieder her. Flyout kann diese Werte intern überschreiben. Die Anzeige-Winkel des Widgets bleiben davon unabhängig. Unter Seiten → Radar-Widget → Inhalt den Modus PPI freigeben. RWR-Peilungen, Autopilot-Sollkurs und aktives NAV-Ziel sind einzeln zuschaltbar. Gelbe Winkel am Rand zeigen RWR-Peilungen. Die gestrichelte hellblaue Linie zeigt den Sollkurs bei aktiver Kurshaltung. Eine rosa Raute markiert das verfolgte GPS-Ziel oder den Zielflugplatz. Liegt das Ziel außerhalb der Reichweite, zeigt ein rosa Doppelwinkel seine Richtung. Die Flugzeugnase liegt oben. Die Einblendungen sind auch bei Radar-Standby verfügbar.

## Datalink & RWR

Show missile limits ergänzt in B-/C-Ansichten S-/D-Balken für die verfügbaren Sucher- und Datalink-Grenzen. Das sind native Parameter, keine berechnete dynamische maximale Abschussentfernung und keine garantierte Trefferzone. Fehlende Werte bleiben als --- erkennbar.

Show datalink missiles zeigt verfügbare Raketeninformationen. DL1 bezeichnet einseitigen Uplink, DL2 einen Zweiweg-Datalink. Raketenpositionen werden nur für verfügbare DL2-Rückmeldungen eingezeichnet; ein einseitiger Link liefert dem Flugzeug keine Positionsrückmeldung. Optionale Linien verbinden eine gemeldete Raketenposition mit ihrem Ziel.

Ein Fragezeichen kennzeichnet einen Kontakt aus der Stock-Empfängerliste ohne gemeldeten Signaltyp. RWR/MAW benötigt ein passendes System im Flugzeug. Widgets und eigene Gehäuse bieten runde/klassische Anzeigen, Sektoren, SPO-10, SPO-15 sowie westliche Stile. Die konkreten Informationen hängen von den empfangenen Daten ab: Richtung, Warn-/Trackingzustand, relative Signalstärke und ggf. oben/unten.

RWR liefert keine echte Entfernung; Positionen auf seinen Ringen sind keine Distanzmessung. Radar- und Raketenwarnungen sind von Radar-Lockanzeigen getrennt. Fehlende oder fehlerhafte Sensordaten werden als Status angezeigt, statt Kontakte zu erfinden.

## Kameras (WIP), optischer Pod & Jammer

Ab 0.3.9.2 muss zusätzlich unter Einstellungen > Leistung die globale Kamerafreigabe eingeschaltet sein. Sie ist bei neuen beziehungsweise bisherigen Editor-Einstellungen standardmäßig aus. Die eigenen Kamera-Grenzen gelten zusätzlich zu den Widget-Werten und begrenzen beide Bilddimensionen. Der neue Mi8Screen-Bildweg wird unten beschrieben und bleibt WIP.

WIP / experimentell: Die Kamerafunktion ist noch in Entwicklung. Es gibt Berichte über starkes Ruckeln und einen Absturz beim Einstellen. Die Änderungen in 0.3.8 begrenzen Last und vermeiden wiederholten Kameraaufbau; Stabilität, Bildausgabe und tatsächliche FPS-/RAM-/VRAM-Wirkung müssen weiterhin im Spiel geprüft werden. Bei Problemen Camera enabled ausschalten. Ein fehlerhafter EO-Feed wird nach einem abfangbaren Fehler angehalten; Restart camera erlaubt einen neuen Versuch.

Ein Camera-Widget zeigt ein Kamerabild auf dem MFD. OpticalPod verwendet die nativen Azimut-/Elevationswerte des optischen/FLIR-Pods, einschließlich seiner Schwenkbewegung beim Zielen. Follow native pod gimbal schaltet diese Nachführung. Die Blickrichtung wird aus den Sensorwinkeln berechnet, unabhängig von der Modellorientierung der sichtbaren Kugel. Position, zusätzliche Ausrichtung, Sichtfeld sowie Achsen für Schwenken/Zoom sind einstellbar. AircraftPart verwendet ein gewähltes Flugzeugteil als Träger. Native Zielsuche und Laser bleiben unter Flyout-Kontrolle; die Kamera erzeugt keinen zusätzlichen Sensor-Lock.

NativeFeed übernimmt das Renderziel einer vorhandenen aktiven Spielkamera und benötigt keine eigene zusätzliche Szenenansicht. Die native Kamera muss bereits aktiv sein und ein Renderziel besitzen. IR wird nur angezeigt, wenn die Spielkamera tatsächlich ein IR-Bild liefert. Eigene EO-Kameras berechnen keine Temperaturen und sind kein Wärmebildmodell.

Eigene EO-Ansichten verwenden ein reduziertes HDRP-Profil. Auflösung 128/256/512 Pixel, höchstens 512 Pixel je Bilddimension; Standard für neue Widgets: 128 Pixel bei 8 Hz. Einstellbar sind 2–15 Hz und 500–80000 m Sichtweite. Alle eigenen Ansichten teilen insgesamt höchstens 15 zusätzliche Szenenbilder pro Sekunde; höchstens eine EO-Kamera rendert pro Spielbild. Bei mehreren Ansichten kann die tatsächliche Bildrate je Ansicht niedriger sein. Identische Ansichten teilen ihr GPU-Bild; maximal vier EO-Ressourcen bleiben gleichzeitig vorhanden.

Beim Öffnen des Editors wird das eigene EO-Bild standardmäßig eingefroren. Änderungen übernehmen, Editor schließen und dann prüfen. Live camera while editing aktiviert die Vorschau ausdrücklich während des Einstellens und verursacht zusätzliche Renderlast. Eine Größenänderung wird dabei kurz verzögert. Blickwinkel- und Positionsänderungen verwenden dieselbe Kamera weiter; ausgeblendete oder unversorgte Seiten geben unbenutzte Ressourcen frei. Es gibt keine laufende CPU-Bildkopie.

Unter Datenquellen stehen native Jammer-Schaltzustände, Bänder und Leistungs-/Versorgungsparameter sowie Pod-Lock, Zielentfernung und Sensorreichweite bereit. SystemControl-Aktionen, Tasten und Hardware-Ausgänge können Jammer und Bänder schalten. Wirkung und Stromversorgung bleiben die des Stock-Jammers. Als native Rohwerte markierte Felder erhalten keine erfundenen Einheiten.

Ab 0.3.8 benötigt die EO-Kamera keine freie Unity-Ebene mehr. Die blockierende Meldung „No unused camera-visible layer“ aus 0.3.7 wird dadurch vermieden. Das MFD-Videobild bleibt auf der Ebene seiner Anzeige; eigene EO-Kameras lassen dessen Zeichenphase aus, um das eigene Bild nicht wieder aufzunehmen. Dabei werden auch transparente Glas- und Partikeleffekte im EO-Bild ausgelassen. Die normale Cockpitkamera und ihre Ebenen werden nicht verändert.

Mi8Screen ist ein zusätzlicher bevorzugter WIP-Bildweg: Zuerst Kamera und Bildschirm in der Mi8-Mod konfigurieren, dann im Camera-Widget Mi8Screen und das vorhandene Bild wählen. Mindestversion ist die installierte Nutzerversion 3.3.4-unstable; ältere Versionen werden abgewiesen. Neuere Versionen werden nur bei passender öffentlicher Bildschirm-Schnittstelle gelesen. Cockpit Excelence übernimmt ausschließlich deren vorhandene Bildtextur. Kameraauswahl, Schwenken, FOV, Auflösung und IR-Verarbeitung gehören zu Mi8; unser Widget steuert sie nicht. Ein fehlendes Bild zeigt einen Status, statt ungefragt eine Mi8-Kamera einzuschalten.

Beim Außenansicht-Einfrieren wird das letzte Fremdbild einmal in eine eigene, auf 512 Pixel begrenzte Kopie übernommen. Rückkehr ins Cockpit gibt nur diese Kopie frei. Kameras global aus oder Camera enabled aus blendet unsere Bildfläche aus; Mi8 kann für andere Bildschirme weiter rendern. Die fremde Kamera wird nicht abgeschaltet und ihre Textur nicht zerstört. Die eigene EO-Funktion bleibt bis zum bestätigten Praxistest der Anbindung erhalten. Alle Kamerafunktionen ausdrücklich WIP / experimentell; kontrollierte Offline-Prüfungen bestätigen keine GPU-Ausgabe oder FPS im Spiel.

Interne 0.4.2: Stock FLIR command bietet links/rechts/hoch/runter als einstellbaren Winkelschritt, GPS-Ausrichtung und Lock an/aus/umschalten. Als Aktion auf einer MFD-Taste oder einem Trigger verwenden; ein Druck löst einen Befehl aus. Die GPS-Zeile kann die gemeinsamen Navigation-/UFC-Koordinaten oder eigene Dezimalgradwerte nutzen, mit Geländehöhe oder ASL-Höhe. Ein fest gewählter fehlender Pod meldet einen Fehler. Die nativen Gimbalgrenzen und die native Geschwindigkeit gelten. Die Aktion schaltet keine Stock-Eingaben ab und setzt keine dauerhafte Kameraachse. Das ist unabhängig vom WIP-Videofeed; ein Zielbefehl garantiert kein Kamerabild. Native Bewegung und Koordinaten sind bis zum Praxistest WIP.

0.4.3: Eigene EO-/FLIR-Kameras bieten Camera image filter (WIP): None, BlackAndWhite und NightVision. Nachtsicht verwendet grüne Helligkeitsverstärkung; Gain in EV und Kontrast sind einstellbar. Es wird keine Wärmebildsensorik simuliert. Die Verarbeitung verwendet die Farbkorrektur der eigenen GPU-Kamera; keine zusätzlichen CPU-Bildrücklesungen und keine weiteren Szenenaufnahmen. Filter sind standardmäßig aus. Mi8-/Stock-Bilder werden nicht verändert. Die Kamera und ihre Filter bleiben WIP bis zur Sichtprüfung im Spiel. Bei eingefrorener Editorvorschau erscheinen Änderungen erst nach dem Schließen des Editors oder mit Live camera while editing.

Zoom direkt steuern: Auf MFD-Tasten Aircraft system control wählen, dann unter EO cameras die gewünschte Page / Kamera und Field of view (deg). Decrease mit 5 verkleinert den Winkel (Zoom hinein); Increase mit 5 vergrößert ihn (Zoom heraus); Set setzt einen festen Winkel. Zulässig sind 5–100°. Für Schalter, Taster, Drehknopf oder Slider Aircraft system output auf dieselbe Kamera setzen. Min/Max und Schalterwerte bestimmen die gewünschten Sichtwinkel. Eine geringere Gradzahl bedeutet stärkeren Zoom. Kamera zuerst als Widget anlegen, damit die Steuerquelle erscheint. Die FOV-Achse für direkte Befehle leer lassen; die bisherige externe Achsensteuerung bleibt als alternative Steuerart erhalten. Zoomwerte werden automatisch im Layout gespeichert.

Im Seiteneditor das gewünschte Widget wählen und In den Vordergrund drücken. Text, Rahmen und andere Widgets können das Kamerabild überlagern. Ein Widget mit aktiviertem Hintergrund deckt das Bild in seinem Rechteck ab.

## Tankgruppen, Droptanks & Abwurfgruppen

Im eigenen Tab Aircraft groups / Flugzeuggruppen richtest du Tankgruppen und Hardpoint-Abwurfgruppen ein. Sie gelten gemeinsam für alle Anzeigen dieses Flugzeugs und werden im Cockpit-Layout gespeichert. Sie gehören nicht zu einem einzelnen MFD.

Unter Flugzeuggruppen → Tankgruppen → Draufsicht kannst du eine Gruppe anlegen oder auswählen. Klicke auf eine Tanknummer, um den Tank hinzuzufügen oder wieder zu entfernen. Grün mit Haken bedeutet ausgewählt. Die Flugzeugnase zeigt nach oben. Linien verbinden die Nummern mit den Einbaupositionen, auch bei übereinanderliegenden Tanks. Die Liste rechts bearbeitet dieselbe Gruppe. Beim Öffnen erfasst die Karte einen eigenen, detaillierten Umriss. Verknüpfte Flügel und Klappen werden paarweise abgebildet. Mit Umriss erfassen kannst du die Kontur nach Änderungen erneuern. Die Ansicht lässt gespeicherte MFD-Konturen unverändert. Die Auswahl funktioniert auch ohne Umriss.

Die FS Editable Tanks 16, 32 und 64 von Airframe Excelence liefern Masse, Kapazität und Füllstand. Das AE Box Magazine findest du unter Drum magazines mit verfügbarem Munitionsbestand und Kapazität.

Tankgruppen: Unter Tank groups eine Gruppe anlegen, benennen und die einzelnen Tanks auswählen, etwa mehrere Zellen im linken Flügel. Verfügbare Datenquellen unter Tank groups: mass (Kraftstoffmasse), capacity (Kapazität als Kraftstoffmasse), percent (Füllstand), count (vorhandene Tanks) und missing (fehlende Mitglieder). Der Füllstand ist die Summe der Masse geteilt durch die Summe der Kapazität, kein Mittelwert der einzelnen Prozentwerte. Value-, Bar-, Round- und LED-Widgets können diese Quellen verwenden. Im Fuel-Widget wählst du unter Fuel list zwischen bisherigen Kraftstoffsystemen, einzelnen Tanks, Gruppen oder Gruppen mit ungruppierten Tanks. Tankgruppen verändern keine Leitungen, Pumpen oder Verbrauchsverteilung.

Fehlende oder abgeworfene Tanks verlassen die Summe und werden als fehlend gemeldet. Bei unbekannten Messwerten bleibt auch der Gruppenwert unbekannt; ohne vorhandene Tanks ist die Masse 0 und der Prozentwert unbekannt. Gruppen haben feste interne Kennungen: Umbenennen erhält die Datenquelle; Löschen und Neuanlegen erzeugt eine neue Quelle. Ein Tank kann bei Bedarf mehreren Auswertungsgruppen angehören. Gruppen werden dann unabhängig ausgewertet.

Stock-Droptanks erscheinen in der Stores-Liste und im Flugzeugdiagramm als TANK mit Anzahl 1, solange sie angebaut sind. Ein leerer Tank bleibt angebaut. Erst nach dem Abwurf wird die Station leer; dann gelten die bestehenden Regeln zum Ausblenden leerer Stationen. Eigene Stationsnamen und die Zusammenfassung im Stores-Widget sind weiterhin möglich.

Hardpoints: Im Stock-Menü eines Hardpoints steht Jettison group number (0 = none). Gleiche positive Nummern, zum Beispiel 2, bilden eine Abwurfgruppe. 0 oder ein leeres Feld hebt die Zuordnung auf. Im globalen Tab Hardpoint groups kannst du alle Zuordnungen gemeinsam bearbeiten. Zulässig sind ganze Zahlen von 1 bis 9999. Diese Abwurfgruppen sind unabhängig von den rein optischen Stationsgruppen im Stores-Widget.

Bei einem MFD-/Menü-/Bezel-Knopf oder einer Eingangsbindung die Aktion Jettison hardpoints und als Ziel eine Gruppe oder einen einzelnen Hardpoint wählen. Physische Taster und Schalter können unter Aircraft system output die passende Hardpoints-Quelle nutzen. On, Toggle oder ein Set-Wert über 0,5 fordert den Abwurf an; Off und die Rückkehr auf 0 lösen nichts aus. Die Rückmeldung 1 bedeutet angefordert, einschließlich einer noch laufenden Stock-Verzögerung. Wiederholte Befehle werfen denselben Hardpoint nicht erneut ab.

Der Befehl läuft nur im Flug über die native Hardpoint-/Connector-Funktion. Flyouts eingestellte Abwurfverzögerung und Kraft gelten; der Hardpoint und die daran befestigten Teile werden getrennt. Im Hangar wird nichts abgeworfen. Die native Bestandsliste wird regelmäßig aktualisiert, daher kann die Anzeige kurz nachlaufen.

Mit Save das Cockpit-Layout und nach Änderungen zusätzlich das Flugzeug in Flyout speichern. Zuordnungen verwenden Teil-ID plus Bauteildefinition. Gelöschte, ersetzte oder neu nummerierte Teile müssen gegebenenfalls neu zugeordnet werden; Namen allein werden nicht zum Wiederfinden verwendet. Fehlende Einträge lassen sich im globalen Tab entfernen. Save as default übernimmt keine flugzeugspezifischen Tank-/Hardpoint-Zuordnungen.

## Stores & Konturen

Stores zeigt Waffen-/Munitionsinformationen. Das Stores-Diagramm ordnet Stationen auf einem Flugzeugumriss an. Auto fit passt die Darstellung an die erkannte Größe an; eigene Stationsnamen, Abstände und Sichtbarkeit sind konfigurierbar.

Capture zeichnet sichtbare, lesbare Rumpf-/Flügel-Meshes nach und lässt Waffen aus. Nicht lesbare Meshes können nicht automatisch erfasst werden. Für solche Fälle oder eine gewünschte eigene Form Custom/Captured-Konturen manuell bearbeiten: Punkte hinzufügen, verschieben oder entfernen; links nach rechts bzw. rechts nach links spiegeln. Die gewählte Quellhälfte ersetzt die andere. Undo stellt die vorherige Kontur wieder her.

Station label layout → StackedCharacters stellt Buchstaben untereinander dar. Den Zeichenabstand und die separate Schriftgröße der gesamten Gun-Munition oben rechts einstellen. Mehrere Waffen einer Station lassen sich zusammenfassen; gemeinsame Gruppennamen erlauben eine ausdrückliche Zuordnung. Optional nahe identische Waffen gruppieren.

Leere Stationen können sichtbar bleiben, abgeschwächt werden, nur ihre Namen/Anzahlen zeigen oder ganz verschwinden. Eine fehlende Munitionsangabe bleibt --- und wird nicht als sichere Null ausgegeben. Ein Zeichnungs-Widget kann zusätzlich eigene Linien, Formen und Polygone anzeigen.

Capture wird jetzt über mehrere Spielbilder verteilt und erfasst auch verformbare SkinnedMesh-Flügel. Waffen, Drop-Tanks und Cockpit-Hilfsgeometrie werden getrennt ausgeschlossen. Ein unvollständiges oder unlesbares Ergebnis ersetzt keine brauchbare alte Kontur. Während der Erfassung auf den Status warten. Die einmaligen nativen Mesh-Abfragen und der Abschluss können weiterhin Arbeitsspitzen verursachen. Manuelle Kontur und Spiegelwerkzeuge bleiben als Alternative verfügbar.

Seit 0.4.1 wird das Waffenregister auch nach dem Laden regelmäßig erneuert. Modulare Raketen werden über native Modul-Eigentümer und die Registrierung dieses Flugzeugs zugeordnet, auch bei getrennten Transform-Wurzeln. Leere native Hardpoints erscheinen als leere Station; ein erkannter Nutzlast-Eintrag ersetzt den überlappenden leeren Hardpoint. Ein fehlerhafter Waffen-Eintrag unterdrückt andere Stationen nicht.

Capture airframe folgt zusätzlich den nativen ProcWing2-Grafikobjekten außerhalb des Part-Baums. Sind gebackene Flügelmeshes nicht lesbar, werden verfügbare native Vorder-/Hinterkanten als vereinfachter Flügelgrundriss benutzt. Unbekannte unlesbare Geometrie oder größere getrennte Konturteile führen weiterhin zu einer sichtbaren Fehlermeldung; die vorherige Kontur bleibt erhalten. Nach dem Update erneut Capture airframe auslösen und den Abschlussstatus prüfen, dann das Layout speichern. Spannweite, Länge und Konturmittelpunkt werden mitgespeichert. Reale Skipper-Erkennung und Kontur müssen im Spiel bestätigt werden. Nicht lesbare Innenbauteile verhindern die Aufnahme nicht. Bei möglicherweise fehlender Außenkontur die Teilkontur prüfen und übernehmen oder verwerfen. Leere oder stark getrennte Konturen werden nicht angeboten.

## Navigation & UFC

NextSpawn / Drone Core wird automatisch erkannt. Im Flug zeigen die Cockpit-Anzeigen den aktiven Sollwert. Für die Geschwindigkeit im Schaltermenü apSpeed wählen. Zuerst eine positive Geschwindigkeit, dann bei Bedarf Kurs und Höhe am UFC einstellen und AP einschalten. Eine aktive Drone-Core-Mission zuerst in NextSpawn beenden. NAV und Drehknöpfe ändern die laufende Sitzung, ohne das NextSpawn-Profil bei jedem Schritt zu speichern.

Navigation zeigt Ziel, Status, Koordinaten, Peilung, Entfernung, ETA und Autopilotwerte. Im Widget sind Reihenfolge, sichtbare Zeilen, eigene Datenzeilen, Abstand und Koordinaten-Präzision einstellbar.

Unter Navigation ein Flugfeld aus der lokalen Areas.txt wählen oder GPS-Breite/-Länge angeben. Die Liste kann gefiltert werden; ausgeblendete Flugfelder werden bei der Auswahl übersprungen. Follow startet die Zielverfolgung, Stop beendet sie. Windkorrektur und Ankunftsentfernung sind einstellbar. Die Koordinatenumsetzung steht normalerweise auf Auto; manuelle Formate sind für abweichende Daten vorgesehen.

Autopilot-Ziele für Kurs, Höhe und IAS im Navigation-Tab setzen und anwenden. Ein-/Ausschalten ist separat. Die Berechnung ersetzt keinen Flugregler, der jedes selbst gebaute Flugzeug unter allen Bedingungen stabil halten kann; ein geeignetes Flugzeug und gültige native Daten bleiben nötig.

UFCs bearbeiten konfigurierte Felder wie Kurs/Höhe/IAS, GPS und Achsen. Zahlen eingeben, bei Bedarf Vorzeichen/Dezimalpunkt verwenden und mit ENT übernehmen; CLR/BACK korrigieren die Eingabe. Feldgrenzen und Schritte im UFC-Widget einstellen. Tasten-/Regleraktionen können auch ein anderes Display ansprechen.

Das neue F/A-18C UFC und F/A-18F UFCD können nur ihr zusätzliches HUD-Bedienfeld ausblenden; die feste Funktionsreihe bleibt erhalten. Generic UFC Style 1 und Generic UFC Type 3 behalten frühere Varianten mit ihren Kennungen. COM-/IFF-/TACAN-Aufschriften sind Modellreferenzen, keine vollständige Funk-/Avioniksimulation.

Autopilot → Heading target, Altitude target, IAS target, TAS target, Mach target und Active speed target stehen als Quellen und schreibbare Systemziele bereit. Active speed target folgt dem im nativen Autopiloten gewählten Bezug. Speed reference liefert 0 = IAS, 1 = TAS, 2 = Mach. Das ist die Mod-Zuordnung; die native Enum-Reihenfolge ist anders.

Bei MFD-/Tastenaktionen Autopilot control wählen und IAS, TAS, Mach, Next oder Previous als Kommando einstellen. Dadurch wird die entsprechende native Geschwindigkeitsumrechnung aufgerufen. Der AP wird dabei nicht automatisch eingeschaltet; seine übrigen Ziele und Haltefunktionen bleiben erhalten. Alternativ Speed reference als Systemausgang eines Schalters verwenden: Set auf 0/1/2 oder Toggle zum Weiterschalten.

Das UFC-Geschwindigkeitsfeld bearbeitet den aktiven IAS-/TAS-/Mach-Zielwert. In Mach sind Eingaben dimensionslos und +/- arbeitet mit 0,01. Ein ausdrücklich bestätigter UFC-Zielbefehl behält sein bisheriges Verhalten für die betreffende Haltefunktion.

UFC-Koordinaten ab internal.4: Unter Seiten das UFC-Widget wählen. Koordinatenformat für Eingabe / Anzeige gilt je UFC getrennt: DD.DDDD (Dezimalgrad; 1–6 Nachkommastellen, Standard4) oder DD MM.MMM (Grad und Minuten mit drei Nachkommastellen). LAT nutzt zwei Gradstellen, LON drei. Der Formatwechsel rundet nur die Anzeige; die gespeicherten gemeinsamen Navigationskoordinaten bleiben unverändert. Eine laufende Eingabe wird beim Formatwechsel verworfen.

F-16A, F/A-18C, F-22 und Rafale verwenden die gewünschte angepasste ICP-Logik: zuerst LAT/LON wählen, dann2/N oder8/S bzw.6/E oder4/W; erst danach die Koordinatenziffern mit führenden Nullen eingeben. Trennzeichen erscheinen automatisch. ENT übernimmt, CLR beginnt neu, BACK entfernt das letzte Zeichen. Im DMM-Format wird -24.67436° gerundet zu S24 40.462: LAT →8→2440462→ENT. Im DD-Format mit5Nachkommastellen: LAT →8→2467436→ENT. Die N/S/E/W-Funktion gilt nur bei Beginn einer Koordinateneingabe; in anderen Feldern bleiben die Tasten normale Ziffern. Die Tasten sind mit2/N,8/S,6/E,4/W beschriftet. Diese vereinheitlichte Mod-Bedienung beansprucht keine exakte reale Avionik jeder Baureihe.

JF-17: linker Pfeil an der LAT-/LON-Zeile wählt das Feld; erneut drücken oder ENT übernimmt die Eingabe. Der rechte N/S- bzw. E/W-Pfeil wechselt die Hemisphäre im Entwurf. Die Zifferneingabe übernimmt zunächst die aktuelle Hemisphäre, Trennzeichen werden automatisch gesetzt. Änderungen bleiben bis zur Bestätigung im UFC-Entwurf. Alte individuelle Tastenbelegungen bleiben erhalten; nur freie neue Pfeiltasten werden ergänzt. Generic-/Gripen-/F/A-18F-Belegungen behalten signierte Eingabe über Minus/Punkt; das Format gilt auch dort je UFC. Navigation und berechnete Ziele speichern weiterhin Dezimalgrad.

Ab 0.4.2: Beim F-16 sind auch ENT, 0 und CLR rund. Rafale-, F-22- und JF-17-UFC-Tasten stehen nur noch halb so weit aus dem Gehäuse heraus; Beschriftungen und Klickflächen folgen mit. JF-17-Koordinaten-Seitentasten besitzen vollständige Sockel und Tastenkappen. Mehrzeilige Tastentexte sind mittig angeordnet. Die frühere Gripen-UP-Taste heißt jetzt Punkt (.) und behält die Dezimaleingabe. Individuelle Belegungen bleiben erhalten.

## Warnungen & PULL UP

Displays → Bedienung → Panelstil bietet beim Hornet- und Soviet-Panel A Einzelkassetten, B Leuchtfelder und C Rauchglas. Ohne eigene Auswahl startet Hornet mit A und Soviet mit B. Der Stil ist auch im Flyout-Teilemenü einstellbar. Unter Warnlampe den Eintrag auswählen. Die Zahlen in Klammern geben Zeile und Spalte an. Über Verschieben auf den Zielplatz wählen oder mit den Pfeilbuttons jeweils einen Platz weiterrücken. Die komplette Warnregel und die Farbe wandern mit. Die anderen Lampen rücken in ihrer bisherigen Reihenfolge nach. Änderungen lassen sich rückgängig machen. Layout speichern.

Warnungs-Widgets und Caution Panels verwenden konfigurierbare Quellen, Vergleiche, Schwellwerte/Bereiche, Priorität, Farben, Blinken und Gruppen. Neben festen Grenzen sind Vergleiche mit anderen Daten, Differenzen oder relative Abweichungen möglich. Das Verhalten bei fehlenden Daten lässt sich einstellen.

Master Warning/Master Caution kann aktive Warnungen sammeln, bis zur Quittierung halten und neue Warnungen nach einer Quittierung erneut melden. Eine Ausgangsachse kann ein separates Flugzeugteil ansteuern. Der Mod bringt keinen eigenen PULL-UP-Sprachton mit.

PULL UP einschalten: HUD / Weapons → Enable terrain impact prediction; dann Show PULL UP cross am Horizont/HUD oder + PULL UP warning im Warnungs-Widget bzw. Lampe hinzufügen → PULL UP im Caution Panel hinzufügen. Diese Ausgaben können die Prognose ebenfalls aktivieren. Das Layout danach speichern.

Für einen ersten Funktionstest: 10 s Warnzeit, 45 s Vorschau, 15 m/s Mindestgeschwindigkeit, Fahrwerksunterdrückung aus. Geländehöhen-Abfrage und Radarhöhe/Sinkraten-Rückfall eingeschaltet lassen. Die Statusanzeige erklärt Datenquelle/Zeit oder warum keine Prognose vorliegt.

Inhibit PULL UP with gear down unterdrückt bei ausgefahrenem Fahrwerk: Achse 0 = ausgefahren, 1 = eingefahren. Die Prognose verwendet die aktuelle Bewegung und Gelände-/Höhendaten; sie berechnet kein vollständiges Abfangmanöver und garantiert keine Hindernisfreiheit. impactTime ist die geschätzte Restzeit, pullUpWarning der Warnzustand.

Die neue Stallwarnung wird unter Audio / warnings eingeschaltet. Anstellwinkelgrenze, Hysterese, minimale IAS und optionaler Bodenabstand sind einstellbar; absoluter AoA berücksichtigt auch negativen Anstellwinkel. STALL lässt sich als Widgetregel, Lampe, Masterwarnung oder Tonquelle nutzen. Dies ist eine konfigurierbare AoA-Warnung: Die tatsächliche Stallgrenze der Flügel wird nicht gemessen. Schwelle für das jeweilige Flugzeug im Spiel kalibrieren. Eine aktivierte Warnung wird auch bei eingefrorenen Außenansicht-Displays weiter ausgewertet.

## Schalter & Drehknöpfe

Im Hangar die Hardware auswählen. Das Stock-Menü COCKPIT EXCELENCE zeigt direkte Teil-Einstellungen und öffnet bei Bedarf den vollständigen Cockpit-Editor. Taster, Schalter, Regler, Warnleuchten und deren Beschriftungen können mit Achsen/Systemen verbunden werden. Neue Achsen danach mit dem Flugzeug speichern.

Taster können momentary oder latching arbeiten. Schalter unterstützen zwei oder drei Positionen. Ruheposition und Werte pro Stellung passend zur Achse setzen. Bei drei Stellungen lässt sich die Rastung für unten, Mitte und oben getrennt aktivieren. Eine nicht rastende Stellung kehrt beim Loslassen zur Ruheposition zurück. Die numerische Positionsauswahl bedeutet 1 unten, 2 Mitte, 3 oben.

Optional getrennte Ausgangsachsen: unten aktiviert A, oben B, Mitte setzt beide inaktiv. Aktive und inaktive Werte pro Achse sind getrennt einstellbar. Zwei unterschiedliche Achsennamen wählen. Ohne diese Option bleibt der einzelne Ausgang mit OFF/MID/ON-Werten erhalten.

Regler können stufenweise oder kontinuierlich arbeiten, native Step-Achsenraster übernehmen, umgekehrt laufen und federnd zu einer Rückkehrposition gehen. Minimal-/Maximalwinkel bestimmen bei Einzelreglern den Bogen für die ganze Ausgangsspanne; die Skala folgt mit. Standard ist -135°…+135°. Gleiche Grenzen sperren die Drehung.

MFD-/UFC-/HUD-Regler haben je Belegung Limit knob rotation mit eigenen Minimal-/Maximalwinkeln. Aktiviert hält der Knopf am Anschlag an und führt dort keine weiteren Drehaktionen aus; ausgeschaltet dreht er wie bisher frei. Die Grenzen gelten auch im Vorschautest und werden im Layout gespeichert. Winkel sind relativ zur Modell-Grundstellung; bis -3600°/+3600° sind möglich. Der native Hornet-NIGHT/OFF/DAY-Schalter behält seine festen Stellungen.

Beleuchtung kann dem Ausgang, einer eigenen Quelle oder Blinkregel folgen. Beschriftung, Größe, Farben, Knopf-/Schalterkopf und Grundplatte sind abhängig vom Teil konfigurierbar.

Drehknöpfe können unter Ausgang → Autopilot direkt Kurs, Höhe und Geschwindigkeit einstellen. Minimum und Maximum werden in den im Mod gewählten Anzeigeeinheiten bearbeitet; intern bleiben Meter und m/s gespeichert. Mach ist dimensionslos. Bei Active speed target lässt sich zusätzlich ein eigener Mach-Minimal-/Maximalbereich festlegen, damit beispielsweise 0–2 Mach zu einem passenden Drehbereich wird. Ein Wechsel des Geschwindigkeitsbezugs überschreibt den gespeicherten IAS-/TAS-Bereich nicht. Die Anzeige am Knopf folgt dem tatsächlichen Zielwert. Kursänderungen beenden eine aktive Mod-Navigation; das Ändern eines Ziels schaltet den AP nicht selbst ein.

H-Pattern Shifter und Ratchet Shifter sind zwei neue Teile mit räumlichem Gehäuse und beweglichem Hebel. Unter Displays den Ziel-Getriebeteil auswählen und Map native ratios verwenden. N, R und 1–8 Vorwärtsplätze danach prüfen: Namen und nullbasierte native Indizes sind getrennt einstellbar; -1 sperrt einen Platz. Beim H-Schema sind Rückwärtsgasse links/rechts und oben/unten sowie seitlicher und vor/zurück Hebelwinkel einstellbar. Mit dem konfigurierten Klickmodifikator eine Gasse anklicken oder bei gehaltenem Linksklick über die Gassen ziehen. Das ist eine diskrete Gassenauswahl, keine physikalische Handschaltungs-Simulation. Der Ratchet schaltet oben + / unten - einmal pro Druck und federt beim Loslassen zur Mitte; Rückwärtsgang ist ein separat zuschaltbarer Bereich. Er wird nicht automatisch beim Herunterschalten eingelegt. Optional nur bei geöffnetem Kupplungseingang schalten; der Grenzwert prüft Befehl und tatsächlichen Kraftschluss, sodass Neutral den Schutz nicht umgeht. Die Anzeige folgt auch nativen Gangwechseln. Außensicht-Einfrieren hält den Hebel an. Im Hangar ist der Test nur eine Vorschau und sendet keinen Gangbefehl.

Interne 0.4.2: Der H-Hebel geht bei einem Gassenwechsel zuerst längs in den mittleren Querkanal, bewegt sich dort seitlich und geht dann längs in die Zielgasse. Ein erneuter Gangbefehl während der Bewegung wird ebenfalls über diesen Weg geführt. Das ist die sichtbare Hebelbewegung; sie sendet keine zusätzlichen Neutral- oder Gangbefehle. Die überarbeiteten Modelle besitzen eine geformte Manschette, einen Metallhebel und Griff beziehungsweise seitliche Mechanikwangen, Querachse und einen länglichen Ratchet-Griff. Teilkennungen, Belegungen, Einbaufläche und Drehpunkt bleiben erhalten.

Ab internal.4 besitzt das H-Teil eine offene metallische Schaltkulisse statt einer verdeckenden Manschette. Die Kulisse und die räumliche Hebelposition folgen1–8Gängen, R links/rechts und R oben/unten. Rückwärtsgasse anzeigen blendet R-Beschriftung, R-Gasse und ihre Klickauswahl aus; die gespeicherte native R-Zuordnung bleibt erhalten. Stock-Tastatur und andere Bedienelemente werden dadurch nicht blockiert. Die H-Bewegung verläuft weiterhin über den mittleren Querkanal. Der Ratchet-Griff und seine Endkappe überlappen den Metallhebel, alle beweglichen Teile nutzen denselben Transform.

Die aktuelle Ganganzeige ist von beiden Schaltkulissen entfernt. Ein frei platzierbares Mini LED Value Display wiederverwenden: Datenquelle Gearboxes → gewünschtes Getriebe → Selected gear (R / N / 1...) wählen,14Segment und genügend Stellen einstellen. Das LED zeigt R, N und1…; normale Zahlen-/Drum-Widgets erhalten -1,0,1… als numerische Entsprechungen. Gear index bleibt als separater nullbasierter Rohwert vorhanden. Jede Anzeige kann ihr eigenes Getriebe lesen. Alle neuen Werte werden nur bei tatsächlichem Bedarf gelesen.

H-Schaltkulisse ab internal.5: flache Metallplatte mit schmalen, abgerundeten Schaltgassen und weicheren Übergängen, geradem Metallhebel und langem schwarzem Griff nach der bereitgestellten Bildreferenz. Die echte Gassenbreite beträgt im Grundmodell11mm, die Platte4mm. Der bisherige Einbaubereich und die Teilekennung bleiben erhalten. Bei selbst skalierten Teilen skalieren diese Maße entsprechend.

Die Beschriftung liegt direkt auf der Metallplatte; ein geschlossener Display-Hintergrund wird beim H-Modell ausgeblendet, damit die Schlitze offen bleiben. Flächen-/Gassen-/Beschriftungsfarbe sind weiterhin unter Displays, Seiten oder Erscheinungsbild einstellbar. Neue H-Konfigurationen starten grau; gespeicherte Farben werden nicht zurückgesetzt. Gangzahl, R links/rechts/oben/unten und R ausblenden gelten weiter. Der angepasste Klickbereich folgt der kompakten Kulisse auch bei acht Vorwärtsgängen. Die Hebelneigung wird so ausgeglichen, dass der Schaft durch die gewählte Gasse läuft. Die Bewegung nutzt weiterhin den mittleren Querkanal. Aktueller Gang bleibt auf einer separat platzierten LED-Anzeige. Ratchet, UFC-Koordinatenfunktionen und alle anderen Teile bleiben unverändert. Native Optik und Bedienung brauchen eine Prüfung im Spiel.

## Mini-LED-Anzeige

Mini LED Value Display zeigt einen Messwert. Datenquelle und Nachkommastellen wählen; LED single value kann auch als Widget auf einer anderen Anzeige verwendet werden. Physische Mini-LEDs besitzen getrennte Seiten, damit eine Änderung nur das gewählte Teil betrifft.

LED segments: 7 oder 14 Segmente. Stellenzahl: 1…24. Digit gap bestimmt den relativen Abstand. Leading zeros füllt links mit Nullen, sonst bleiben dort leere Stellen. Inactive segments und Inactive brightness machen unbeleuchtete Segmente schwach sichtbar.

Farbe, Schriftgröße und Auto fit bestimmen die Darstellung. Der Dezimalpunkt gehört zur vorhergehenden Stelle; das Minuszeichen belegt eine Stelle. Fehlende oder zu große Werte zeigen Striche statt abgeschnittener Zahlen. Die physische Gehäusegröße mit Flyouts Werkzeugen ändern.

Direkte Einstellungen gibt es im Stock-Menü des Teils. Bei erreichtem Seitenlimit zunächst eine unbenutzte Seite im Cockpit-Editor entfernen; vorhandene Mini-LED-Daten werden bei der Trennung übernommen.

Autopilot-Zielwerte sind in der Quellenwahl unter Autopilot verfügbar. Active speed target schaltet seine Einheit mit IAS/TAS/Mach um. Automatische Mach-Nachkommastellen zeigen bei Mach mindestens zwei Dezimalstellen, auch wenn die Anzeige für ganze Geschwindigkeitswerte konfiguriert ist; diese Option ist abschaltbar. Der Dezimalpunkt der physischen Rollenanzeige folgt ebenfalls dem aktiven Bezug.

## Editor-Einstellungen

Einstellungen oben im Editor gilt für alle Flugzeuge. Teil-/Widget-Aussehen bleibt bei Displays bzw. Appearance.

- Fensterbreite und -höhe für Hangar und Flug getrennt einstellen. Die Anzeige wird an den aktuellen Bildschirm angepasst; gewünschte Maße bleiben gespeichert.
- Seitenvorschau für Hangar und Flug getrennt: 0 = automatisch, feste Werte 180…4096 Pixel. Die tatsächliche Vorschau bleibt innerhalb des verfügbaren Platzes für Vorschau, Eigenschaften und Bedienelemente. Ein größeres Fenster kann eine größere gewünschte Vorschau anzeigen.
- Editor-Tastenkombination aufnehmen: Button anklicken und Kombination drücken; Ctrl/Alt/Shift sind kombinierbar. Esc bricht ab. Während Texteingaben wird die Editor-Kombination nicht ausgelöst.
- Zusatztaste für Cockpit-Klicken/Ziehen frei wählen oder Keine Zusatztaste verwenden. Standard ist Alt. Die linke Maustaste wird nicht geändert.
- Symbol des Editor-Knopfs auswählen. Der Knopf im Hangar bleibt unabhängig von der Tastenkombination verfügbar.

Restore default editor settings setzt diese Editor-Optionen auf Standard zurück, nicht das Flugzeug-Layout. Speicherdatei: Flyout/UserData/FlyoutMFD/editor-settings.json. Die vorherige Fassung liegt als .bak daneben. Die Raster-Auswahl befindet sich weiterhin direkt auf Pages.

An einer MFD-Randtaste oder einem Button-Widget die Aktion Plugin-Taste und anschließend die vom Plugin angebotene Funktion auswählen. Der Reiter Plugins erscheint, sobald ein geladenes Plugin ein Feld für das aktuelle Flugzeug anbietet. Oben wechselst du zwischen den Anbietern. Jedes Plugin legt seine Checkboxen, Auswahllisten, Text- und Zahlenfelder fest. Beim erneuten Laden werden dessen gespeicherte Werte verwendet.

## Speichern & Updates

Cockpit-Layouts liegen beim Flugzeug: Craft/<Flugzeugordner>/FlyoutMFD/layout.json. Technische DLL-/Part-Kennungen und Schema-Version bleiben aus Kompatibilitätsgründen erhalten. Bereits vorhandene Layouts und Flugzeuge behalten; bei Updates nicht von vorne beginnen und die JSON-Datei nicht löschen.

Save im Cockpit-Editor speichert Seiten, Widgets und Belegungen. Teilplatzierung, physische Größe und neu angelegte Achsen zusätzlich mit Flyouts normaler Flugzeug-Speicherung sichern. Stock-Menü-Änderungen werden nach kurzer Verzögerung im Cockpit-Layout gespeichert und markieren das Flugzeug als geändert.

Vor dem ersten Speichern mit einer neuen Modversion wird das vorhandene Layout als before-<Version>-Sicherung bewahrt; daneben kann eine .bak vorhanden sein. Bei einem Ladefehler wird ein lesbares Backup versucht. Die beschädigte Originaldatei wird nicht stillschweigend durch ein leeres Layout ersetzt; beim Wiederherstellungs-Speichern kann eine recovered-Datei entstehen.

Save as default speichert eine Vorlage und ist kein Ersatz für die Sicherung des Flugzeugordners. Globale Editor-Optionen liegen getrennt in UserData/FlyoutMFD/editor-settings.json. Wenn ein Teil scheinbar seine Seite verliert, Flugzeug-/Teilwahl und feste/freigegebene Seiten prüfen, bevor etwas zurückgesetzt wird.

0.3.9.2 kann alte verwaiste Display-Einträge im Hangar automatisch bereinigen. Dafür müssen andere echte Mod-Anzeigen im stabilen Inventar erkannt sein und der Eintrag über mehrere aufeinanderfolgende Inventarprüfungen mindestens acht Sekunden fehlen. Manuelle Anzeigen, ein leeres/noch unvollständiges Inventar und Flugschäden führen nicht zu dieser automatischen Bereinigung. Die Option ist unter Einstellungen > Leistung abschaltbar. Im Displays-Tab bleibt Remove missing display entries für eine gezielte Bereinigung verfügbar. Gemeinsame Seiten bleiben erhalten. Beim ersten Speichern mit der neuen Version wird die vorhandene Layoutdatei als Versionssicherung bewahrt.

Seit internal.5 werden ausgeblendete HUD-Regler und das ausblendbare UFC-Unterpanel zusätzlich in den eigenen Metadaten des Flugzeugteils gesichert. Neuere ausdrückliche Einstellungen haben Vorrang; alte Teile ohne diese Felder überschreiben keine Layout-Auswahl. Der gewählte HUD-Sichtwinkel wird ebenfalls für das HUD-Teil gesichert. Nach Änderungen sowohl das Cockpit-Layout als auch das Flugzeug speichern.

Ab 0.4.3 lädt Reload gezielt die aktuelle primäre Layoutdatei. Eine fehlende oder beschädigte Datei lässt den offenen Stand erhalten und zeigt einen Fehler, statt still eine ältere Sicherung oder Standardvorlage einzusetzen. Nach erfolgreichem Reload haben die geladenen Einstellungen Vorrang vor älteren, noch am Teil zwischengespeicherten Farb-/Sichtbarkeits-/HUD-Werten. Die Instrumentauswahl bleibt erhalten. Reload verwirft seit dem letzten erfolgreichen Speichern nicht gesicherte Änderungen nach Bestätigung; automatische Layoutspeicherung läuft weiterhin. Die native Flugzeugdatei wird dadurch nicht gespeichert.

## Leistung & Speicher

GPU Render unter Einstellungen > Leistungseinstellungen aktiviert die GPU für unterstützte Cockpitanzeigen im Flug. Die Auswahl gilt bis zum Beenden des Spiels. Die Editorvorschau verwendet den Standardrenderer.

Nur benötigte Achsenwerte lesen und Unveränderte Bedienelement-Anzeigen wiederverwenden sind standardmäßig aktiv und werden gespeichert. Die benötigte Achsenliste berücksichtigt aktive Seiten, F-35-Hälften, Bedienelemente und Warnungen. Änderungen an Layout, Seite und Editor aktualisieren sie. Mehrfach benötigte Achsen teilen eine Abfrage pro Spielbild; eigene Steuerbefehle machen den Cache ungültig. Andere Motor-, Kraftstoff- und Sensordaten sind noch nicht vollständig bedarfsgesteuert. Einfache unveränderte Bedien-/LED-Anzeigen können ihre Bildberechnung überspringen.

Unter Einstellungen / Leistung die MFD-Auflösung, Bildrate, Zahl der pro Spielbild bearbeiteten Panels und ein Zeitbudget wählen. Die Profile Sparsam, Ausgewogen und Benutzerdefiniert bündeln diese Optionen. Panels werden verteilt aktualisiert; 1–4 Arbeiten pro Spielbild sind einstellbar. Ein Zeitbudget kann eine bereits laufende native Abfrage oder Rasterzeichnung nicht unterbrechen.

Eigene EO-Kameras sind standardmäßig aus. Auflösung und Bildrate der zusätzlichen Kameras sind separat begrenzt; Radar-/RWR-Details und berechnete Gun-/Rocket-Zielhilfen sind abschaltbar. Abschalten entfernt die zugehörige eigene Arbeit, sofern keine andere aktive Funktion sie benötigt. Mi8 besitzt seine geliehenen Feeds: Unser globales Kamera-Aus beendet seine fremden Kameraaufgaben nicht.

Displays in der Außenansicht einfrieren ist standardmäßig an und abschaltbar. Erkannte Third-Person-Modi behalten das letzte Bild; neue Raster, Uploads und nur dafür benötigte HUD-Projektionsarbeit pausieren. Eigene EO-Kameras pausieren, geliehene Bilder erhalten einmal eine eigene Standkopie. Zurück im Cockpit werden Daten und Bilder unmittelbar fällig. Editor, Hangar und unklare Kameramodi bleiben bedienbar. Warnungen, Warnausgänge, Navigation und funktionale Eingaben bleiben aktiv. Reine Anzeigetelemetrie darf zusätzlich pausieren, wenn PauseUnused aktiv ist und keine funktionale Warnung oder Hardware Daten benötigt. Explizite Warnwidgets halten ihre Auswertung aktiv; benötigte Warntelemetrie läuft unabhängig vom MFD-Limit mit mindestens 12 Hz.

0.4.0 verwendet unter anderem stabile Inventar-/Modulindizes, wiederverwendete Layouts, wertbasierte Darstellungsprüfungen und eine durchgehende Rasterprojektion für native HUD-Schriften. Native Beschriftungen nutzen weiterhin tatsächlich geladene Unity-Schriften. Die Capture-Arbeit hat keinen stillen globalen100.000-Dreiecks-Abbruch mehr. Dekorative Collider wurden reduziert; je Teil bleibt ein vorhandener Gehäusecollider für die native Auswahl. Dessen Verhalten muss im Spiel geprüft werden.

Die Leistungsmessung schreibt PERFORMANCE, PERFORMANCE CONTEXT, PERFORMANCE STAGES, PERFORMANCE PRESENTATION, PERFORMANCE TELEMETRY und bei erfassten langsamen Updates PERFORMANCE HITCH in das normale MelonLoader-Log: MelonLoader/Latest.log sowie dessen archivierte Logs im Spielordner. Avg/peak sind gemessene Abschnitte, KB/sample sind Allokationen pro Stichprobe. Abschnitte können sich überlappen und dürfen nicht zu einer Gesamtzeit addiert werden. GC-Zähler gelten für den ganzen Prozess, also auch das Spiel und andere Mods. Kontext mit Anzeigezahl, Editor-/Hangarstatus, Kameraoptionen und Messdauer mitliefern; Pausen, Laden und Resets gesondert nennen.

Es gibt keine bestimmte FPS-Steigerung, bestätigte Mindesthardware oder vollständige Beseitigung des Frameskippings allein aus den Offline-Prüfungen. CPU-Rasterkosten, Texturübertragung, GPU-Kameras, Spielsimulation und andere Mods wirken unterschiedlich. Ein Vergleich braucht dasselbe Flugzeug, dieselbe Ansicht, Einstellungen, Laufzeit und reale Bildzeitmessung. Verwaiste Anzeigen werden nur bei bestätigtem, stabilem Hangar-Inventar nach Schonfrist bereinigt; manuelle Anzeigen und Konfigurationen nach Flugschäden bleiben erhalten.

Die öffentliche Version zeigt keine internen Diagnose-/Vergleichsschalter und startet keine Detailmessdateien oder zusätzlichen Unity-Profiler-Aufzeichnungen. Normale MelonLoader-Meldungen bleiben verfügbar.

Die vorhandene Layout-Bedarfsliste berücksichtigt jetzt auch die neuen Motor-/Antriebsquellen, ausgewählte Triebwerks-Spalten und Getriebe-Rückmeldungen. Die Auswahl wird mit dem Layout, Seitenwechsel und Editor nachgeführt. Komponenten und optionale Airframe-Leser werden bei der Inventarbindung ermittelt, nicht für jede Abfrage neu gesucht. Nicht benötigte neue Messwertfelder werden nicht nativ gelesen; bei ausgeschalteter Bedarfsoptimierung werden sie vollständig abgefragt. Das ist keine Aussage, dass bereits sämtliche älteren Telemetriepfade bedarfsgesteuert sind. Eine reale FPS-Steigerung muss weiterhin im Spiel gemessen werden.

0.4.3 vermeidet wiederholte native Achsenlisten-Prüfungen innerhalb desselben Spielbildes und unveränderte lokale Display-Transformschreibvorgänge. Bauteilzuordnungen prüfen zunächst die feste Kennung; manuelle Displays durchsuchen keine nativen Cockpitteile mehr. Fehlende Teile werden spätestens im nächsten Bild erneut geprüft. Auflösung, Aktualisierungsrate, Warnungen und Live-Bedienung werden nicht reduziert. Kontrollierte Offline-Tests belegen vermiedene Aufrufe; eine FPS-Verbesserung muss im gleichen Flugzeug und derselben Ansicht gemessen werden.

0.4.3 verwendet Anzeigebilder von Slider und Trimrad erneut, solange sich die dargestellte Zahl bzw. der Zeigerpixel nicht ändert. Kleine Achsschwankungen lösen dann keine neue Rasterberechnung oder Texturübertragung aus. Bewegung und funktionale Ausgänge behalten ihre Genauigkeit. Verdeckte Trimradanzeigen benötigen keine laufende Bildberechnung. Gleiche eigene Farbmaterialien innerhalb eines Bedienteils werden gemeinsam genutzt; unterschiedliche Teile behalten unabhängige Farben. Der Prüfstand belegt diese Einsparungen, aber keine bestimmte FPS-Steigerung im Spiel.

## Probleme & Grenzen

Keine Anzeige: Teil/Seite auswählen, Enabled/Strom, Helligkeit, freigegebene Seiten, Widget-Bereich und Datenquelle prüfen. Im Hangar fehlen echte Flug-/Sensordaten. Bei einem versteckten HUD-Regler die externe Achsenbelegung kontrollieren.

Tasten/Regler reagieren nicht: den eingestellten Klick-Modifikator beachten; Standard Alt. Das vollständige Layout-Menü schließen, wenn im Cockpit direkt geklickt werden soll. Bei Achsen Namen, Eingangsbereich, Trigger-Rücknahme und beschreibbare Funktion prüfen. Bei Knöpfen am Anschlag die Winkelgrenzen kontrollieren.

Zu kleine oder abgeschnittene Vorschau: Fenster-/Vorschaugröße in Einstellungen anpassen; 0 stellt die Vorschau wieder auf automatisch. Eigenschaften und untere Vorschau-Bedienelemente brauchen Platz. Im Spiel-Viewport sind zusätzlich echte Teilgröße und Augenposition entscheidend.

Keine Radar-/RWR-/Raketen-/Waffenmarke: native Hardware, aktiven Zustand, passende Widget-/HUD-Modi, Filter, darstellbaren Winkel/Reichweite und gültige Daten prüfen. Kein Datenpunkt wird durch eine erfundene Messung ersetzt. --- bedeutet fehlende oder nicht darstellbare Information.

Für geringere Zeichenlast weniger bzw. einfachere Widgets und eine niedrigere Display updates / second-Rate verwenden. Ein größerer Editor-Vorschaubereich verbessert nicht automatisch die physische Auflösung jedes MFDs. HUD-Symbolgrößen, FoV und Strichstärke gezielt einstellen.

Die Berechnungen, experimentellen Radarwinkel und native Menü-/Materialdarstellung benötigen weiterhin Prüfung im laufenden Spiel. Für hilfreiche Rückmeldungen Mod-/Spielversion, Teil, Einstellung, erwartetes/tatsächliches Verhalten und möglichst ein Bild angeben.

## Flugzeugsets & F-35-Panorama

Rafale, F-22 und JF-17 liefern jeweils MFD, UFC/ICP und HUD. F-35 liefert Panorama-MFD und eine physische Combiner-Adaption der HMD-Symbolik. Ein echtes F-35 verwendet ein Helmvisier; unser Teil ist eine Flyout-Anpassung. Alle Gehäuse und Seiten sind eigene Stilmodelle mit verfügbaren Flyout-Daten und keine vollständige Avioniksimulation.

Am F-35-Display unter den Displayoptionen Split, linke Seite, rechte Seite und gemeinsame Seite wählen. Ein Klick in eine Hälfte setzt den Bedienfokus. Page, NextPage, PreviousPage und ein PageSelector-Eingang wirken auf diese Hälfte. Die Bezel-Tasten LEFT und RIGHT setzen den Fokus auch direkt. SPLIT wechselt den Modus. TACT und FLIGHT öffnen gemeinsame Vorlagen. Beim Zurückschalten bleiben beide zuvor gewählten Halbseiten erhalten; die gemeinsame Fläche behält ebenfalls ihre eigene Auswahl.

Drei breite Vorlagen sind vorhanden: Tactical mit Radar, Bedrohungen und Stores, Flight mit Lage und Triebwerk/Treibstoff, Systems mit Triebwerken, Tanks und Warnungen. Jede Hälfte kann normale eigene Pages anzeigen. Kamera-Widgets werden der jeweiligen Hälfte zugeordnet. Im Editor zeigt Test buttons den geteilten Betrieb; ohne Testmodus wird die gewählte Page zum Bearbeiten über die gesamte Vorschau gezeigt. Die vergrößerte Profilgrenze beträgt128 Pages und128 Displays; pro Page bleiben64 Widgets erlaubt.

## Pages exportieren & importieren

Unter Pages auf Export / import pages klicken. Export current page schreibt eine .ccpage.json-Datei in UserData/FlyoutMFD/Pages im Spielordner. Include linked pages nimmt verknüpfte Pages mit und behandelt Schleifen nur einmal. Gestaltung, Widgets und die derzeit wirksamen Seiten-/MFD-Tastenanpassungen werden übertragen.

Im anderen Flugzeug Refresh, Datei und Importvorschau wählen. Angezeigte native Teile, Achsen, Tankgruppen, Jettison-Gruppen und Zielanzeigen explizit zuordnen. Fehlende Werte erhalten unresolved-Verweise; nicht zugeordnete Steueraktionen werden deaktiviert. Kamera-Montagen ohne Ziel werden ausgeschaltet, alte Mi8-Bildschlüssel entfernt und Stationsaliases zur Neuzuordnung geleert. Ein zufällig gleicher Teileindex darf keine fremde Waffe, Achse oder Station bedienen.

Import fügt neue Seiten-/Widget-IDs hinzu und ordnet interne Seitenverweise neu zu; bestehende Pages bleiben erhalten. Datei maximal4 MB und64 Pages, Zielprofil insgesamt128 Pages. Danach Zuordnungen, Warnquellen und Tasten im Ziel prüfen und Layout sowie Flugzeug speichern. Eine Page-Datei ersetzt kein vollständiges Flugzeug und erzeugt keine nativen Teile oder Achsen.

External-mod-content-Quellenkennungen bleiben bei der Übertragung erhalten; der liefernde Mod muss im Zielflugzeug vorhanden sein. Ein ausdrücklich gewählter Stock-FLIR-Pod muss wie andere Teile neu zugewiesen werden. Ohne Zuordnung wird dessen importierte Aktion deaktiviert. Eigene GPS-Zahlen werden übertragen; gemeinsam verwendete Navigation-/UFC-Koordinaten stammen nach dem Import aus dem Zielflugzeug.

## Listen scrollen

Engine-, Fuel-, Stores-, Warnings- und NAV-Listen können innerhalb ihrer unveränderten Widgetfläche gescrollt werden. Der konfigurierte Anfangseintrag ist der Ausgangspunkt; die Laufzeitposition wird je Display und Widget getrennt gehalten und bei kürzeren Listen begrenzt. Die Anzeige weist auf weitere Einträge hin.

Für Taster oder Achsen die Aktion WidgetScroll mit dem gewünschten Widget wählen. Increase/Decrease verschiebt um die angegebene Zeilenzahl, Set setzt die Position. Das funktioniert unabhängig vom Mausrad. Die Ziel-ID gehört zur aktuellen Page der bedienten Anzeige; beim F-35-Split gilt der gewählte Fokus.

Mausrad ist standardmäßig aus: sowohl global unter Einstellungen als auch am Widget separat einschalten. Dann mit der eingestellten Klick-Modifikatortaste über dem Widget rollen. Ohne beide Freigaben werden keine Rad-Eingaben dafür abgefragt. Bei deaktivierter Scrollfunktion bleibt die Liste am konfigurierten Anfangseintrag.

## Warntöne & Lautsprecher

Lautsprecher über Achsen steuern blendet die gemeinsame Zuordnung ein. Bei jedem Warnton kann eine eigene Ausgangsachse die aktive Warnbedingung als 1 oder 0 ausgeben, auch bei stummgeschaltetem Lautsprecher. Im Tab Audio / Warnungen die Warnausgabe einschalten. Wähle einmal pro Flugzeug die Lautstärkeachse und optional die Tonhöhenachse. Verbinde diese Achsen im Stock-Lautsprecher mit den passenden Eingängen. Im Hangar kannst du die Achsen anlegen. Für stufenlose Lautstärke eine Slider-Achse wählen, die 0 erreicht. Bei einer direkten Lautstärkeverbindung mit positivem Verstärkungsfaktor über 1 gleicht der Mod diesen aus. Mehrere verbundene Lautsprecher mit abweichender Verstärkung behalten ihre eigene Mischung.

Aktiviere die gewünschten Töne einzeln. Quelle, Lautstärke (0–1), Tonmuster, Frequenz und Priorität gehören zum jeweiligen Ton. Bei gleichzeitigen Tönen gewinnt die höhere Priorität, bei Gleichstand der lautere Ton. Pitch 1 spielt den Originalton des Clips. Der Hörtest im Flug gibt eine Sekunde 25 % und eine Sekunde 75 % aus. Eine aktive Warnung hat Vorrang. Frühere gleichlautende Achsenzuordnungen werden beim Laden übernommen. Bei unterschiedlichen Zuordnungen den gemeinsamen Ausgang auswählen.

Unter Audio eine Warnung mit der Quelle DataSource wählen und Aktiv über einstellen. Der Ton und der optionale Warnausgang werden aktiv, sobald der Rohwert der Quelle den Schwellwert überschreitet. Der Standard beträgt 0,5.

## Rollenanzeige, Slider & Rändelknopf

Mechanical Roller Value Display zeigt einen Datenwert als mechanische Ziffernrollen. Stellenzahl, Abstand, führende Nullen und laufender Rollenübergang sind einstellbar. Höhere Stellen rollen beim Übertrag mit; Vorzeichen, ungültige Werte und Überlauf werden berücksichtigt. Das Odometer-Widget lässt sich auch auf einer anderen Page verwenden. Teilanzeigen besitzen getrennte eigene Pages.

Slider Control ist ein räumlicher Schieberegler. Mit eingestelltem Klickmodifikator ziehen; der Griff folgt der Stellung. Ausgangsachse oder unterstütztes Stock-System, Minimal-/Maximalwert, Umkehrung, stufenlose Stellung oder Rasten und optionale Rückstellung sind konfigurierbar. Für eine eigene Achse diese im Hangar anlegen und den gewünschten nativen Eingang verbinden. Die Ausgabe wird im Flug angewendet.

Knurled Potentiometer verwendet einen gerändelten Drehkopf und dieselben Ausgangs-, Rasten- und Winkelbegrenzungen wie die anderen Drehknöpfe. Minimal- und Maximalwinkel sind getrennt einstellbar. Bei mechanischen Grenzen bleibt der Wert am Anschlag; eine unbegrenzte vollständige Umdrehung wird nicht vorgetäuscht. Der bestehende Mini-LED-Typ bleibt für 7-/14-Segmentwerte mit Stellenabstand und Stellenzahl verfügbar.

Seit 0.4.1 besitzt das physische Mechanical Roller Value Display echte räumliche Ziffernwalzen in einem offenen Gehäuse. Der Wert dreht die Zylinder-Meshes; bedruckte Ziffern werden nur beim Aufbau als gemeinsame Textur erzeugt. Im laufenden Betrieb gibt es keine Kamera und keine Neuzeichnung des Zahlenbildes. Außenansicht-/Diagnose-Einfrieren hält die Walzenstellung an. Ungültige Werte und Überlauf zeigen Striche, unterdrückte führende Nullen eine leere Walze. Das Odometer-Widget auf normalen MFD-Seiten und die Editorvorschau bleiben zweidimensional. Beleuchtung, Einbau und Ablesbarkeit der echten Walzen im Spiel prüfen.

Autopilot-Zielwerte sind in der Quellenwahl unter Autopilot verfügbar. Active speed target schaltet seine Einheit mit IAS/TAS/Mach um. Automatische Mach-Nachkommastellen zeigen bei Mach mindestens zwei Dezimalstellen, auch wenn die Anzeige für ganze Geschwindigkeitswerte konfiguriert ist; diese Option ist abschaltbar. Der Dezimalpunkt der physischen Rollenanzeige folgt ebenfalls dem aktiven Bezug.

0.4.3 ergänzt Arc Lever (Bogenhebel) und Trim Handwheel (Trimrad). Beide verwenden die vorhandenen Achsen-/Systemausgänge. Beim Bogenhebel sind Quergriff, Kugel und Scheibengriff auswählbar. Das geschlossene Trimrad besitzt eine Kurbel und eine gebogene Anzeige; Anzeige samt Gehäuse und Kurbel sind getrennt ausblendbar. Mirror handwheel for opposite cockpit side spiegelt die Baugruppe bei lesbarer Schrift. Die Ausgangsrichtung bleibt dabei erhalten; Reverse kehrt die Bedienrichtung um. Green band from/to verwendet die eingestellten Ausgangswerte; Reset stellt die mittleren 20 % wieder her. Unter Displays > PART APPEARANCE oder im Stock-Teilmenü sind Scale / number color und Pointer / rim mark color getrennt einstellbar. Show handwheel numeric value blendet nur die untere Zahl aus; Skala und Zeiger bleiben an derselben Stelle. Bestehende Layouts behalten die bisherige gemeinsame Farbe und die sichtbare Zahl.
