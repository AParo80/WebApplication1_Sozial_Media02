namespace WebApplication1_Sozial_Media02.Docs
{
    public class Angabe
    {
        /*
         * teil1:
Ausgangslage: Sie wurden beautragt eine sozial-media plattform zu entwickeln, die benutzer die registrierung und interaktion durch das verfassen von kurzen Nachrichten (Chirps) ermöglicht. Diesse applikation solll auf unterschiedlichen engeräten wie zb tabletets, mobilgeräten zum einsatz kommen.
Die plattform soll folgende Funktionalitäten umfassen: Funktionsbeschreibung

Pflichtfelder:
E-Mail-adresse,
Benutzername (max. 16 alphanumerischen Zeichen, nur Buchstaben und Ziffern)
Passwort
Optional: - Kurzbeschreibung (max. 300 Zeiichen)
Hinweis: Benutzer sollen sich sowohl mit email-adresse als auch miti Buenuutzernamen einloggen können. Dabei sind aktuelle gängige Sicherheitsmaßnahmen und Passwortrihtlinien einzuhalten.
Anzeigen von Chirps für anonyme Benutzer:
Anzeige der letzten 5 geposteten CHhirps absteigend nahc dme Posting-Datum
Verfassen und Anzeigen von Chirps für angemeldete Benutzer:
Verfassen von Nahcrichten mit max. 123 Zeichen
Anzeigen der letzten 10 Chirps absteigend nach dme Posting-Datum
Möglichkei, Chirps zu liken bzw zu entliken
Filterfunktion für Chirps mit einem bestimmten Peep
Peeps:
Hervorhebungvon Themen/Begriffen mit dem Schnabel-SZeichen(<>
Extrakosten und gesonderte Speicherung beim Erstellen eines CHirps
Anzeige der 5 häufigsten Peeps der letzten24 Stundne
Hinweis: ist die Anzahl an alphanumerischen Zeichen zu klein (mind. 3 Zeichen) oder zu groß (max 16.Zeichen), dann zählt der ganze Begriff NICHT als Peep.
Beispiel:
Wish me <good<luck! <Softwarentwicklung <webdev <LAP
Good (Peep endet nach dem „d“ das nächste Zeichen ist < kein alphanumerisches Zeichen)
Luck >(„!“, ist kein alphanumerisches Zeichen)
Webdev
LAP
Softwareentwicklung kein Peep, da merh als 16 Zeichen
Benutzerprofile:
Anzeige der fünf zuletzt verfassten Chirps
Details zum Benutzer (wie Benutzername, Selbstbeschreibung und Registrierungsdatum)
Anzahl der gepsoteten Chirps
Anzahl der vergebenen und enthaltenen Likes
teil 2:
Arbeitsanweisung:
Planung und Dokumentation
1.1 Anforderungsanalyse und Plannung
Verschaffen sie sich einen Überblick über die Anforderungen und erzeugen sie folgende Plannungsdokumente: - skizze des Datenmodells (z:B der Er-diagramm )
Skizze der geplanten Ansichten („fireframes“)
1.2 Dokumentation
Erstellen sie eine Dokumentation ihres Projekts mit folgenden inhalten:
Datenbankdiagramm
Kurzbeschreibung der wichtigsten Anwendungsbestandteile (zb über Controller, Services; max. 2 Sätze pro Teil
Umsetzung
Implementieren Sie die Anwendung nach der Fukntionsbeschreibung.
2.1 Basisfeatures
Implementieren sie öffentlich erreichbare login- und registrieren-ansichten.
Erlauben sie neuen benutzern, sich mit einer Kurzbeshcreibung zu registrieren.
Ermöglichen sie dne login per email-adresse oder benutzername
2.2 Kernfeatures
Ermöglichen sie angemeldeten Benutzern das verfassen neuer chirps.
Stellen sie sicher, dass jeden chirps der benutzername des verfassers, den inhalt und die zeitliche Reichenfolge der Posts angezeigt werden.
Implementieren sie einen intiutiven Userflow und klare Validierungrückmeldungen.
Achten soe auf die einhaltung und sicherheitsstandards.
Speichern und ermöglichen sie die filterung von Peeps.
2.3 erweiterte Features
implementieren sie die funktion zum liken und ent-liken von chirps.
Implementieren sie die anzeige der verwendeten Peeps.
Erlauben sie die erreichbarkeit von benutzrprofilen durch anklicken eines Benutzernamens in einem Chirps



        Projektübersicht
Entwicklung einer Social-Media-Plattform, die es Benutzern ermöglicht, kurze Nachrichten ("Chirps") zu verfassen und zu interagieren. Die Anwendung soll auf verschiedenen Endgeräten (Tablets, Mobilgeräte) lauffähig sein.

Modul 1: Benutzerverwaltung & Authentifizierung
1.1 Registrierung
Pflichtfelder:

E-Mail-Adresse: Eindeutig.
Benutzername:
Maximal 16 alphanumerische Zeichen.
Nur Buchstaben (A-Z, a-z) und Ziffern (0-9).
Eindeutig.
Passwort: Muss aktuellen gängigen Sicherheitsmaßnahmen und Passwortrichtlinien entsprechen.
Optionale Felder:

Kurzbeschreibung: Maximal 300 Zeichen.
Anforderungen:

Benutzer sollen die Möglichkeit haben, sich mit einer optionalen Kurzbeschreibung zu registrieren.
1.2 Login
Anforderungen:

Benutzer müssen sich sowohl mit ihrer E-Mail-Adresse als auch mit ihrem Benutzernamen anmelden können.
Implementierung gängiger Sicherheitsmaßnahmen und Passwortrichtlinien.
Intuitive Login-Ansichten.
1.3 Benutzerprofile
Funktionalitäten:

Anzeige der fünf zuletzt verfassten Chirps des Benutzers.
Anzeige von Benutzerdetails:
Benutzername
Kurzbeschreibung (falls vorhanden)
Registrierungsdatum
Anzeige der Anzahl der vom Benutzer geposteten Chirps.
Anzeige der Anzahl der vom Benutzer vergebenen Likes.
Anzeige der Anzahl der vom Benutzer erhaltenen Likes.
Benutzerprofile sollen durch Anklicken eines Benutzernamens in einem Chirp erreichbar sein.
Modul 2: Chirp-Funktionalität
2.1 Chirp-Erstellung
Anforderungen für angemeldete Benutzer:

Verfassen von Nachrichten mit maximal 123 Zeichen.
Automatische Speicherung des Benutzernamens des Verfassers und des Posting-Datums.
Intuitive Benutzeroberfläche und klare Validierungsrückmeldungen beim Verfassen.
Beachtung relevanter Sicherheitsstandards.
2.2 Chirp-Anzeige
2.2.1 Für anonyme Benutzer:

Anzeige der letzten 5 geposteten Chirps.
Sortierung absteigend nach Posting-Datum.
2.2.2 Für angemeldete Benutzer:

Anzeige der letzten 10 geposteten Chirps.
Sortierung absteigend nach Posting-Datum.
Anzeige des Benutzernamens des Verfassers, des Inhalts und des Posting-Datums für jeden Chirp.
2.3 Like-Funktionalität
Anforderungen für angemeldete Benutzer:

Möglichkeit, Chirps zu "liken" und "ent-liken".
Modul 3: Peeps (Hashtags)
3.1 Definition & Syntax
Peep-Syntax: Hervorhebung von Themen/Begriffen mit dem "Schnabel-Zeichen" (<>).
Beispiel: <webdev>, <LAP>
Gültigkeitsregeln für Peeps:
Ein Peep zählt nur, wenn die Anzahl der alphanumerischen Zeichen mindestens 3 und maximal 16 beträgt.
Zeichen innerhalb der <> die nicht alphanumerisch sind, beenden den Peep.
Beispiele:
Wish me <good<luck! <Softwarentwicklung <webdev <LAP
<good -> ungültig ("d" ist das letzte alphanumerische Zeichen, danach folgt "<", daher zu kurz)
<luck! -> ungültig ("k" ist das letzte alphanumerische Zeichen, danach folgt "!", daher zu kurz)
<webdev -> gültig
<LAP -> gültig
<Softwareentwicklung -> ungültig (länger als 16 alphanumerische Zeichen)
3.2 Speicherung & Anzeige
Sonderbehandlung und separate Speicherung beim Erstellen eines Chirps, wenn Peeps enthalten sind.
Anzeige der 5 häufigsten Peeps der letzten 24 Stunden.
3.3 Filterfunktion
Möglichkeit, Chirps nach einem bestimmten Peep zu filtern.
Modul 4: Projektmanagement & Dokumentation
4.1 Anforderungsanalyse & Planung
Erstellen Sie folgende Planungsdokumente:

Datenmodell-Skizze: Z.B. als Entity-Relationship-Diagramm (ERD).
Wireframes der Ansichten: Skizzen der geplanten Benutzeroberflächen.
4.2 Dokumentation
Erstellen Sie eine Projektdokumentation mit folgenden Inhalten:

Datenbankdiagramm: Das finale Datenbankmodell.
Kurzbeschreibung der wichtigsten Anwendungsbestandteile: Maximal 2 Sätze pro Teil (z.B. Controller, Services).
Umsetzungsschwerpunkte (Priorisierung)
1. Basis-Features
Implementierung öffentlich erreichbarer Login- und Registrierungs-Ansichten.
Ermöglichung der Registrierung mit optionaler Kurzbeschreibung.
Ermöglichung des Logins per E-Mail-Adresse oder Benutzername.
2. Kern-Features
Ermöglichung des Verfassens neuer Chirps für angemeldete Benutzer.
Sicherstellung der Anzeige von Benutzername, Inhalt und Zeit bei jedem Chirp.
Umsetzung eines intuitiven User-Flows und klarer Validierungsrückmeldungen.
Sicherstellung der Einhaltung von Sicherheitsstandards (insbesondere bezüglich Passwörtern und Authentifizierung).
Speicherung und Filterung von Peeps.
3. Erweiterte Features
Implementierung der Like-/Un-Like-Funktion für Chirps.
Implementierung der Anzeige der 5 häufigsten Peeps der letzten 24 Stunden.
Ermöglichung der Erreichbarkeit von Benutzerprofilen durch Anklicken eines Benutzernamens in einem Chirp.

         */
    }
}
