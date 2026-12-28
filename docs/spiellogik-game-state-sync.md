# Spiellogik & Game-State-Sync – Konzept

Stand: 21.12.2026 · Lasse Medla · Arbeitsversion (Kommentare): [Claude Doc](https://claude.ai/artifact/3tq1uW6HwWNwUrWndp1wzK)

## Kurzfassung

**Empfehlung:** Die Quest meldet nur noch **Bauteilzustände** („Kabel 2 steckt in Port B“, „Rad läuft auf Stufe 2“). Der PC-Host prüft daraus die **Fehlerbedingungen**, berechnet die Telemetrie und schickt kleine, **typisierte Pakete** statt des kompletten Spielstands zurück. Der minimale Game State besteht aus fünf Teilen: Session, Missions-Setup, Bauteilzustände, Fehlerfortschritt und Uhr. Alles andere leiten beide Seiten selbst ab.

Zu entscheiden sind drei Dinge:

1. **Wer prüft Reparaturen?** Empfohlen: der Host, anhand der gemeldeten Bauteilzustände (Option C).
2. **Wie werden Pakete geschnitten?** Empfohlen: typisierte Nachrichten plus Snapshots für den Reconnect (Option 2).
3. **Wie sind Fehler beschrieben?** Empfohlen: als Bedingungen über Bauteilwerte, deren Parameter der Host pro Mission auswürfelt.

Die Kodierung (JSON oder binär) ist zweitrangig. Mit einem Host, einem Client und wenigen Hundert Byte pro Änderung ist Bandbreite im LAN kein Engpass.

## Ausgangslage

Verbindung und Szenenablauf (Lobby → Loading → Mission → Debrief) laufen und sind getestet. Die eigentliche Spiellogik fehlt noch. Stand `main` am 21.12.:

- **Host → Client:** der komplette `GameState` als JSON bei jeder Änderung, während der Mission zusätzlich 2× pro Sekunde nur wegen der Uhr.
- **Client → Host:** nur `ClientReady` und `RepairAttempt {sensorId, action}`.
- **Fehlermodell:** Eine `FaultDefinition` hängt an genau einem Sensortyp und verlangt genau eine `RepairAction`. Das Enum ist ein Platzhalter.
- **Neue VR-Interaktionen aus dem Team, bisher rein lokal:**
    - `VRButtonPress`: Taste drücken
    - `WheelRotation`: Reaktionsrad drehen
    - `CablePlug` / `CableSocket`: Kabel stecken, prüft `plugID == socketID` und schreibt das Ergebnis nur ins Log

Wo das heutige Modell nicht mehr trägt:

1. **Reparaturen sind Zustände, keine Aktionen.** Ein Kabel steckt im richtigen Port, ein Rad steht im Zielbereich, Tasten wurden in der richtigen Reihenfolge gedrückt. Ein einzelnes `RepairAttempt` bildet das nicht ab.
2. **`sensorId` adressiert einen Typ, kein Bauteil.** Zwei Reaktionsräder am selben Satelliten sind nicht unterscheidbar.
3. **Displays am Satelliten brauchen Werte vom Host,** zum Beispiel Fehlercodes auf der Siebensegment-Anzeige. Die gibt es im State nicht.
4. **Reconnect stellt keine Bauteile wieder her.** Nach einem Neustart der Quest-App sind gesteckte Kabel und Radstellungen weg.
5. **Die Uhr erzeugt Daueraufkommen:** zwei Pakete pro Sekunde, obwohl sich nur die Zeit ändert.

## Anforderungen

Neun Anforderungen bestimmen das Modell. Die wichtigste ist R1: Die Informationsverteilung muss Reden erzwingen.

| # | Anforderung | Quelle |
| --- | --- | --- |
| R1 | Kein Fehler ist ohne Kommunikation lösbar: Der Operator hat das Wissen, der Astronaut Augen und Hände | Konzept, Entscheidung 4 |
| R2 | Mehrere Fehler pro Mission an verschiedenen Bauteilen, zufällig aus einem Pool | Entscheidung 3 |
| R3 | Der Host (PC) ist autoritativ, der Spielstand wird lokal gespeichert | Konzept Abb. 2.1 |
| R4 | Zustandsänderungen wie eine erfolgreiche Reparatur kommen in Echtzeit an | Konzept AP 3.4 |
| R5 | Reconnect in die laufende Mission ohne Fortschrittsverlust | Entscheidung 8 |
| R6 | Keine Positions- oder Transform-Synchronisation | Entscheidung 9 |
| R7 | Die Operator-Telemetrie ergibt sich aus den Bauteilzuständen | Konzept AP 1.1 |
| R8 | Inhalte sind datengetrieben (ScriptableObjects), neue Fehler brauchen keinen neuen Code | CLAUDE.md |
| R9 | Gameplay-Code ruft keine Netzwerk-API direkt auf | CLAUDE.md |

**Mengengerüst:** ein Host, ein Client, LAN, etwa 10–40 interaktive Bauteile pro Satellit, 3–5 Fehler pro Mission, wenige Zustandsänderungen pro Sekunde. Bandbreite ist kein Engpass. Entscheidend sind Klarheit, Konsistenz und Wiederherstellbarkeit.

## Architektur auf einen Blick

![Die Quest meldet Bauteilwerte, der Host entscheidet – Zuständigkeiten und Pakete zwischen Quest und PC-Host](images/game-state-sync-architektur.png)

Im laufenden Spiel fließen nur zwei Pakettypen: Bauteilwerte zum Host, Fehlerfortschritt zurück. Session, Setup und Snapshots kommen nur bei Phasenwechseln und beim Reconnect.

## Minimaler Game State

Synchronisiert wird nur, was die andere Seite nicht selbst ableiten kann. Daraus ergeben sich fünf Teile mit je einem klaren Besitzer, zusammen unter 1 KB (binär) bzw. etwa 3 KB (JSON).

| Teil | Besitzer | Ändert sich | Felder | Größe (binär) |
| --- | --- | --- | --- | --- |
| Session | Host | Phasenwechsel, Lobby-Einstellungen, Verbindung | `phase`, `missionId`, `settings {satelliteId, tutorial, faultCount, seed}`, `astronautConnected`, `astronautReady`, `tutorialStep` | ca. 40 B |
| Uhr | Host | nur Start, Pause, Fortsetzen | `startServerTime`, `pausedSeconds`, `pausedSince` (oder -1) | ca. 24 B |
| Missions-Setup | Host | einmal pro Mission, danach unveränderlich | `satelliteId`, `faults[] {faultId, componentIds[], params[]}` | ca. 100–300 B |
| Bauteilzustände | **Quest** (Host spiegelt) | bei jeder Interaktion | `components[] {componentIndex, value}` | ca. 4–6 B je Bauteil |
| Fehlerfortschritt | Host | wenn ein Fehler oder Schritt erledigt ist | `faults[] {status, step}` | ca. 2 B je Fehler |

Was bewusst **nicht** übertragen wird:

- **Satelliten-, Sensor- und Fehlerdefinitionen:** Beide Apps haben dieselben ScriptableObjects im Build. Übertragen werden nur IDs.
- **Telemetrie** (Spannung, Drehzahl, Temperatur): Der Host berechnet sie für die Operator-Ansicht aus Bauteilzuständen und Fehlerparametern.
- **Missionszeit als laufender Wert:** Beide rechnen sie aus `startServerTime` und der von NGO synchronisierten `NetworkManager.ServerTime`.
- **Positionen, Kletterbewegung, Kabelphysik:** Nur das Ergebnis zählt, also welches Kabel in welchem Port steckt.
- **UI-Zustand** wie offene Handbuchseiten oder Fokus.

Drei Regeln halten den State klein und eindeutig:

1. **`missionId`** steigt mit jeder Mission. Pakete einer alten Mission werden verworfen.
2. **Bauteile werden per Index adressiert,** nicht per String. Die Reihenfolge legt das Satelliten-Prefab fest, und beide Seiten kennen sie.
3. **Werte sind ganze Zahlen.** Das Rad meldet seine Geschwindigkeitsstufe, das Kabel den Port-Index (-1 = nicht gesteckt), Schalter und Batterien 0/1. Fließkommazahlen und Rauschen entfallen, und ein Wert gilt nur dann als geändert, wenn er wirklich anders ist.

## Autorität: wer prüft Reparaturen

Empfohlen ist **Option C**. Die Quest besitzt die physischen Bauteilzustände, der Host besitzt die Spielregeln. So bleibt die Fehlerlogik an einer Stelle und rein datengetrieben, und die VR-Prefabs müssen nichts über Fehler wissen.

| Kriterium | A: Host prüft Rohereignisse | B: Quest prüft und meldet „repariert“ | **C: Quest meldet Zustände, Host prüft** |
| --- | --- | --- | --- |
| Was die Quest sendet | jede Interaktion (Griff, Winkeländerung, Tastendruck) | `FaultRepaired(faultIndex)` | `ComponentChanged(index, value)`, nur bei echtem Wertwechsel |
| Wo die Fehlerlogik liegt | Host, inklusive eines Modells der VR-Bauteile | verteilt in den VR-Prefabs | Host, als Daten in den `FaultDefinition`s |
| Telemetrie für den Operator | ableitbar | fehlt, eigener Kanal nötig | direkt ableitbar |
| Reihenfolge- und Kombinationsfehler | möglich | schwer, Wissen über andere Bauteile fehlt | möglich |
| Paketaufkommen | hoch (Rad: viele Winkelwerte pro Sekunde) | sehr gering | gering, entprellt |
| Reconnect | Host hat alles | Quest-Zustand geht verloren | Host hat einen Spiegel aller Bauteile |
| Aufwand für das VR-Team | gering | hoch, jedes Bauteil braucht eigene Prüflogik | gering, Bauteil meldet nur seinen Wert |
| Gefühltes Feedback | lokal sofort, Erfolg nach einer Round-Trip-Zeit | sofort | lokal sofort, Erfolg nach einer Round-Trip-Zeit (unter 20 ms im LAN) |

Lokales Feedback (Klick, Einrasten, LED am Bauteil) passiert bei C weiterhin sofort auf der Quest. Nur das Spielergebnis („Fehler behoben“) kommt vom Host. Schummeln spielt im School Lab keine Rolle. Gegen B spricht deshalb nicht die Sicherheit, sondern dass Telemetrie, Reihenfolgen und Reconnect zusätzlich gebaut werden müssten.

## Nachrichten-Katalog

Neun Pakete decken den ganzen Ablauf ab. Im laufenden Spiel fließen nur `ComponentChanged` (Quest → Host) und `FaultUpdate` (Host → Quest). Alle Pakete gehen zuverlässig und geordnet über einen Kanal und tragen die `missionId`.

| Paket | Richtung | Wann | Inhalt | Größe (binär) |
| --- | --- | --- | --- | --- |
| `Hello` | Quest → Host | nach jedem Verbindungsaufbau | `missionId` der Quest (0 = keine), Zahl der Bauteilwerte, die sie noch hält | 8 B |
| `SessionUpdate` | Host → Quest | Phasenwechsel, Lobby-Einstellungen, Verbindung, Tutorial-Schritt | kompletter Session-Teil inkl. Uhr | ca. 64 B |
| `MissionSetup` | Host → Quest | einmal beim Wechsel nach Loading, erneut nach Reconnect | Satellit, Fehler mit Bauteil-Indizes und ausgewürfelten Parametern | 100–300 B |
| `ClientReady` | Quest → Host | Astronaut-Szene geladen und Setup angewendet | `missionId` | 4 B |
| `ComponentChanged` | Quest → Host | ein Bauteilwert ändert sich wirklich | `componentIndex`, `value` | 6 B |
| `ComponentSnapshot` | beide Richtungen | Reconnect, siehe Abschnitt Zeit, Pause und Reconnect | alle Bauteilwerte | 4–6 B je Bauteil, unter 300 B |
| `FaultUpdate` | Host → Quest | ein Fehler ist behoben oder ein Schritt erreicht | `faultIndex`, `status`, `step` | 4 B |
| `DisplayUpdate` | Host → Quest | ein Display am Satelliten soll einen neuen Wert zeigen | `displayIndex`, Text (max. 8 Zeichen) | 12 B |
| `MissionResult` | Host → Quest | Wechsel nach Debrief | Zeit, behobene Fehler, Fehlgriffe | 12 B |

Entprellung auf der Quest: Ein Bauteil sendet höchstens 10 `ComponentChanged` pro Sekunde und nur bei Wertwechsel. Das Rad meldet nur, wenn seine Geschwindigkeitsstufe wechselt, nicht seine Drehung.

`DisplayUpdate` ist optional. Zeigt ein Display nur einen Fehlercode aus dem Setup, rechnet die Quest den Text selbst aus `MissionSetup` aus und das Paket entfällt. Nötig wird es erst bei Werten, die sich während der Mission auf dem Host ändern (z. B. ein Live-Messwert, den nur der Astronaut am Bauteil ablesen kann).

## Transport und Serialisierung

Empfohlen ist **Option 2**: typisierte Nachrichten wie im Katalog, weiterhin als Named Messages hinter `GameStateSync`. Der Schnitt in Pakete bringt den Gewinn, die Kodierung kaum. Man kann deshalb mit JSON pro Paket starten und erst auf binär umstellen, wenn es nötig wird.

| Kriterium | 1: Ganzer State als JSON (heute) | **2: Typisierte Pakete + Snapshots** | 3: NGO-NetworkObject mit NetworkVariables | 4: Seed + Ereignis-Log (deterministisch) |
| --- | --- | --- | --- | --- |
| Prinzip | bei jeder Änderung alles | nur das geänderte Teil, Snapshot beim Reconnect | NGO verwaltet Deltas und Late-Join | beide würfeln aus demselben Seed, nur Eingaben werden übertragen |
| Größe pro Änderung | 1–5 KB, wächst mit Bauteilen | 4–64 B | klein, NGO-Overhead | minimal |
| Aufwand ab heute | keiner | mittel: Katalog + Handler, einmalig | mittel bis hoch | hoch |
| Passt zu „verschiedene Szenen, Szenenverwaltung aus“ | ja | ja | nur mit gespawntem Session-Objekt in DontDestroyOnLoad als Network-Prefab | ja |
| Bleibt hinter `GameStateSync` (R9) | ja | ja | nur mit Wrapper, sonst sieht Gameplay NGO-Typen | ja |
| Datentypen | JsonUtility: keine Dictionaries, keine Polymorphie | frei, `INetworkSerializable` oder JSON | `NetworkList` nur unmanaged Structs, `FixedString` statt `string` | frei |
| Reconnect | trivial | `MissionSetup` + `ComponentSnapshot` | NGO synchronisiert beim Verbinden | Log neu abspielen |
| Lokaler Test ohne Netz (`LocalGameStateSync`) | ja | ja | nein, braucht laufenden NetworkManager | ja |
| Risiko | Allokationen, unklare Zuständigkeit | gering | Netcode-Eigenheiten, Lernkurve | jede Abweichung erzeugt unbemerkten Desync |

Gegen Option 3 spricht vor allem die Architektur: Die beiden Apps laden verschiedene Szenen, Bauteil-NetworkObjects auf dem Satelliten gäbe es nur auf der Quest. Option 4 ist für zwei Geräte mit Physik (Kabel, Räder) zu fragil. Der Seed bleibt trotzdem im Session-Teil, damit Missionen für Tests und Debugging reproduzierbar sind.

**Kodierung in Option 2:** Jedes Paket ist ein `struct` mit `INetworkSerializable` und wird per `FastBufferWriter` geschrieben. `LocalGameStateSync` reicht dieselben Structs direkt durch. Zwischenschritt ohne Umbau der Handler: dieselben Structs mit `JsonUtility` serialisieren.

## Fehler- und Bauteilmodell

Ein Fehler ist eine **Bedingung über Bauteilwerte**, deren Parameter der Host pro Mission auswürfelt. Er gilt als behoben, sobald die Bedingung erfüllt ist. So brauchen neue Fehler keinen Code, nur neue Daten.

**Bauteile.** Jedes interaktive Teil im Satelliten-Prefab bekommt eine neue Komponente `SatelliteComponent`. Sie hat einen Index, eine Art und einen ganzzahligen Wert:

| Art | Wert | VR-Skript heute | Wiederherstellen nach Reconnect |
| --- | --- | --- | --- |
| Taste | Anzahl Drücke (Zähler) | `VRButtonPress` | nichts, nur Zähler setzen |
| Schalter | 0/1 | – | Stellung setzen |
| Reaktionsrad | Geschwindigkeitsstufe, 0 = langsamste | `WheelRotation` | Stufe setzen |
| Kabel-Port | Index des gesteckten Steckers, -1 = leer | `CableSocket` / `CablePlug` | Stecker einrasten lassen |
| Batterie | 0 = entnommen, 1 = eingesetzt | Batterie-Prefab | einsetzen/entnehmen |
| Display | wird nur angezeigt, sendet nie | Siebensegment-Display | Text aus Setup neu berechnen |

Die vorhandenen Skripte bleiben, wie sie sind. Sie rufen nur zusätzlich `component.Report(value)` auf, und für den Reconnect bekommen sie ein `Apply(value)`. Die Bauteil-Indizes vergibt ein Editor-Button am Satelliten-Prefab in fester Reihenfolge und prüft dabei auf Doppelte.

**Fehler.** `FaultDefinition` wird von „Sensortyp + Aktion“ auf „Bauteile + Bedingung + Parameter“ umgestellt:

- **Bedingungsarten:** `Equals` (Wert = Parameter), `InRange` (Wert im Bereich), `Sequence` (Tastenfolge in Reihenfolge), `AllOf` (mehrere Bedingungen zugleich).
- **Parameter** werden bei Missionsstart gewürfelt, zum Beispiel Zielwinkel, Port-Belegung oder Fehlercode, und reisen im `MissionSetup`.
- **Symptom und Handbuch** bleiben Texte auf der Operator-Seite. Platzhalter wie `{code}` oder `{angle}` werden mit den Parametern gefüllt.

**Beispiele mit den vorhandenen Bauteilen.** Jeder erfüllt R1:

| Fehler | Operator sieht | Astronaut sieht und tut | Bedingung |
| --- | --- | --- | --- |
| Batterie getrennt | Spannung 0 V, Schaltplan mit Port-Farben | Kabelleiste mit Ports, steckt das Kabel um | `Equals(Port B, Stecker 2)`, Belegung gewürfelt |
| Lageregelung driftet | Drehrate von +3 °/s auf einer Achse, Handbuch: „eine Stufe schneller senkt die Drehrate um 3 °/s“ | Räder mit Drehzahlanzeige, stellt die Stufe per Taste | `Equals(Rad 2, Zielstufe)` |
| Thermalfehler | nur „Thermalwarnung“, Handbuch-Tabelle Code → Tastenfolge | Code `E-47` auf dem Display am Bauteil, drückt die Tasten | `Sequence(Taste 3, Taste 1, Taste 3)`, Code gewürfelt |

**Telemetrie.** Pro Satellit definiert eine Liste von Kanälen, wie sich ein Messwert aus Bauteilwerten ergibt, zum Beispiel „Bordspannung = 28 V, wenn Port B = Stecker 2, sonst 0 V“. Der Host rechnet sie bei jedem `ComponentChanged` neu. Die Operator-Ansicht (AP 1.1) liest sie lokal, übertragen wird nichts.

## Zeit, Pause, Reconnect und Tutorial

**Uhr ohne Daueraufkommen.** Der Host setzt beim Missionsstart `startServerTime` auf die aktuelle `NetworkManager.ServerTime`. Beide Seiten rechnen die Missionszeit selbst aus: `ServerTime − startServerTime − pausedSeconds`. Pakete gibt es nur bei Start, Pause und Fortsetzen. Die heutigen zwei Uhr-Pakete pro Sekunde entfallen.

**Pause.** Verliert der Host die Quest, setzt er `pausedSince` und schickt ein `SessionUpdate`. Beim Wiederverbinden addiert er die Pausendauer zu `pausedSeconds`. Das 15-Minuten-Limit prüft er weiter gegen die berechnete Zeit.

**Reconnect.** Die Quest schickt nach jedem Verbindungsaufbau `Hello` mit ihrer `missionId`. Der Host entscheidet in drei Fällen:

| Fall | Erkennbar an | Wer gewinnt bei Bauteilen | Ablauf |
| --- | --- | --- | --- |
| Kurzer WLAN-Abbruch, App lief weiter | `missionId` gleich, Quest hält Werte | Quest | Quest schickt `ComponentSnapshot`, Host übernimmt ihn und prüft die Fehler neu |
| App neu gestartet | `missionId` = 0 | Host | Host schickt `SessionUpdate`, `MissionSetup`, `ComponentSnapshot`. Die Quest lädt die Szene und stellt Bauteile per `Apply` wieder her |
| Host neu gestartet oder neue Mission | `missionId` passt nicht | Host | Quest verwirft ihren Zustand und folgt dem Host |

Die Quest gewinnt im ersten Fall, weil ihre Werte physisch stimmen: Der Astronaut hat während des Abbruchs vielleicht weiter gearbeitet.

**Speichern.** `GameStateManager` speichert alle fünf Teile als JSON. Nach einem Absturz des PCs kann der Host die Mission laden und über den zweiten Fall wieder aufnehmen.

**Tutorial.** Das Tutorial ist eine Folge von Schritten. Jeder Schritt hat dieselbe Art Bedingung wie ein Fehler („Rad gegriffen“, „Kabel gesteckt“) oder eine Operator-Aktion („Handbuch geöffnet“). Der Host prüft, `tutorialStep` steht im Session-Teil, und beide Seiten zeigen ihre Hinweise passend zum Schritt. Neue Pakete braucht das Tutorial nicht.

## Empfehlung und Fahrplan

Empfohlen: **Option C** (Quest meldet Zustände, Host prüft) mit **Option 2** (typisierte Pakete + Snapshots) und Fehlern als Bedingungen. Ziel ist, dass zur Beta Ende Januar ein Satellit (SMILE) mit drei echten Fehlern über beide Geräte spielbar ist. Die Etappen bauen aufeinander auf, Etappe 2 und 3 laufen parallel.

1. **Datenmodell und Paketschnitt festlegen** (ganzes Team, mit diesem Doc). Ergebnis: entschiedene offene Fragen, finale Liste der Bauteilarten.
2. **Bauteil-Schicht** (VR-Gameplay, Hussain; Umgebung, Max): `SatelliteComponent` mit Index, Art und Wert, `Report`/`Apply` in Taste, Rad, Kabel und Batterie, Editor-Button für die Indizes am SMILE-Prefab.
3. **Paket-Schicht** (Netzwerk, Lasse): Katalog als Structs, Handler in `NetcodeGameStateSync` und `LocalGameStateSync`, `missionId`, Uhr über `ServerTime`. Smoke-Test um `ComponentChanged` und Reconnect mit Bauteilwerten erweitern.
4. **Regel-Schicht** (PC-Gameplay, Joshua): `FaultDefinition` mit Bedingungen und Parametern, `ScenarioManager` prüft bei jedem `ComponentChanged`, Telemetrie-Kanäle, Speichern aller fünf Teile.
5. **Drei Beispiel-Fehler für SMILE als Daten** (Interface, Max; Inhalte mit Team): Batterie, Lageregelung, Thermalfehler aus dem Abschnitt Fehler- und Bauteilmodell, inklusive Handbuchtexten.
6. **Reconnect mit Bauteil-Wiederherstellung** (Lasse mit Hussain): die drei Fälle aus der Reconnect-Tabelle, getestet mit Quest und PC.
7. **Operator-Ansicht an Telemetrie anbinden** (Interface, Max): Messwerte und Fehlersymptome statt des heutigen Platzhaltertexts.

Was wegfällt: `RepairAttempt`, `RepairAction` und `RepairableSensor` gehen in `ComponentChanged`, Bedingungen und `SatelliteComponent` auf. Das Uhr-Paket alle 0,5 s entfällt.

## Offene Fragen

Diese Punkte sollte das Team vor Etappe 2 entscheiden:

- [ ] Option C und Option 2 wie empfohlen übernehmen?
- [ ] Welche Bauteilarten gibt es final? Bisher: Taste, Schalter, Reaktionsrad, Kabel-Port, Batterie, Display.
- [ ] Stufen des Reaktionsrads: 3 (30/60/90, heutiges Prefab) oder mehr (der Reaktionsrad-Fehler würfelt 0–5000 in 500er-Schritten)?
- [ ] Haben Fehlgriffe Folgen? Zum Beispiel falsches Kabel = Kurzschluss-Warnung oder Zeitstrafe, gezählt in `MissionResult`.
- [ ] Sieht der Operator alle Fehler auf einmal oder nacheinander?
- [ ] Startet die Paket-Schicht mit JSON pro Paket oder direkt binär mit `INetworkSerializable`?
- [ ] Welche Tutorial-Schritte, und auf welchem Satelliten?
