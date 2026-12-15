# Token Pipeline — Wie Design-Tokens von Figma in den Code kommen

Dieses Dokument erklärt wie unser Token-System funktioniert — ohne technischen Jargon.
Die Schritte für den Blazor-Build stehen in [MIGRATION.md](./MIGRATION.md).

---

## Was sind Design Tokens?

Design Tokens sind **Design-Entscheidungen in einer Datei** — Farben, Abstände,
Schriftgrössen, Schatten und mehr. Sie werden einmal in Figma definiert und dann
automatisch in Code-Dateien übersetzt, die Entwickler direkt verwenden können.

Statt dass ein Entwickler manuell `#86bc46` als Farbe eintippt, verwendet er
den Token `interactive-primary` — und der Token weiss, welche Farbe gemeint ist.

Es gibt Tokens für Farben (Primitiv und Semantisch), Abstände, Rahmen,
Schrift-Einstellungen (Desktop + Mobile), Schatten, einen Verlauf und die
Schriftart. Die genaue Anzahl ändert sich mit jedem Figma-Export; die aktuelle
Liste findest du im Blazor-Explorer unter `/foundations` und in der React-Referenz in Storybook.

---

## Das grosse Bild

```
  ┌──────────────┐
  │    Figma      │  Hier definierst du alle Tokens (Farben, Abstände, Schriften …)
  │  (Variables)  │
  └──────┬───────┘
         │
         │  Export via Tokens Studio Plugin
         ▼
  ┌──────────────┐
  │  token-drop/  │  Du speicherst den Export einfach in diesen Ordner
  │  (Drop-Ordner)│
  └──────┬───────┘
         │
         │  Export als packages/tokens/tokens-raw.json übernehmen
         │  pnpm tokens:sync ausführen
         ▼
  ┌──────────────┐
  │  Aufbereitung │  Die Rohdaten werden in ein sauberes Format gebracht
  └──────┬───────┘
         │
         ▼
  ┌──────────────┐
  │  Code-Dateien │  CSS, JavaScript, Typdeklarationen und JSON
  └──────┬───────┘
         │
         │  Werden verwendet von …
         │
    ┌────┴────────────────┐
    ▼                     ▼
  ┌──────────┐     ┌───────────┐
  │ Blazor    │     │  React     │
  │ Explorer  │     │  Storybook │
  └──────────┘     └───────────┘
```

---

## Die Pipeline — Schritt für Schritt

### Schritt 1 — Figma Export (manuell, du als Designer)

Du öffnest das Tokens Studio Plugin in Figma und exportierst alle Token Sets
als eine einzelne JSON-Datei. Diese Datei speicherst du im Ordner `token-drop/`.

> **Input:** Figma Variables
> **Output:** Eine JSON-Datei im `token-drop/`-Ordner

### Schritt 2 — Export übernehmen und prüfen (Entwicklung)

`token-drop/` dient nur zur Übergabe. Das Repository liest diesen Ordner nicht
automatisch aus. Die Entwicklung übernimmt den unveränderten Export als
`packages/tokens/tokens-raw.json` und führt im Projektordner folgende Befehle aus:

```sh
pnpm tokens:sync
pnpm tokens:check
```

Der erste Befehl erzeugt die standardisierte Datei `tokens.json` und die
Ausgaben in `packages/tokens/dist/`. Der zweite prüft die verwendeten CSS-Variablen.
Danach werden der Explorer und Storybook separat gestartet und verglichen.

---

## Wer nutzt die Tokens?

### Blazor-Explorer

Die Seite `/foundations` zeigt die Werte aus `tokens.json`. Beim Erstellen der
Blazor-Bibliothek werden `tokens.css` und die gemeinsamen Komponentenstile
übernommen. Deshalb nach einer Änderung den Explorer neu bauen und starten.

### Storybook (React-Referenz)

Storybook ist unsere **Nachschlage-Seite** für das Design System. Es zeigt alle Tokens
visuell an — Farbpaletten, Schriftmuster, Abstandsskala, Schatten, Rahmen.

Designer und Entwickler finden hier:

- Wie heisst welcher Token?
- Welche Farbe steckt dahinter?
- Wie sieht eine Schriftgrösse auf Desktop vs. Mobile aus?

Die veröffentlichte Storybook-Seite ändert sich erst mit einer neuen Bereitstellung.

### Produkte (z.B. MyCKW)

Entwickler binden die `tokens.css` in ihr Projekt ein. Danach können sie Tokens
als CSS-Variablen verwenden, z.B. `var(--interactive-primary)` für die Buttonfarbe.

Bestehende Produkte erhalten Änderungen erst, wenn sie das aktualisierte NuGet-
oder npm-Paket übernehmen und die Anwendung neu bereitgestellt wird.

---

## Zwei Ebenen: Primitiv und Semantisch

Unser Token-System hat zwei Ebenen. Das ist der Schlüssel zu einem flexiblen Design System.

### Primitive Tokens — die Rohmaterialien

Primitive Tokens sind die **direkten Werte** — die Farbtöpfe im Lager.

| Token          | Wert      | Beschreibung     |
| -------------- | --------- | ---------------- |
| Grün/300       | `#86bc46` | Unser Markengrün |
| Grün/600       | `#365f10` | Dunkles Grün     |
| Grau/800       | `#232623` | Fast Schwarz     |
| Neutrals/White | `#ffffff` | Reines Weiss     |

Die Palette enthält Grün, Grau, Khaki, Blau, Gelb, Orange, Violett und neutrale Farben.

Dazu kommen Abstände, Rahmen-Radien, Rahmen-Stärken, Schatten, ein Verlauf
und die Schriftart Gotham.

### Semantische Tokens — die Bedeutung

Semantische Tokens beschreiben den **Zweck**, nicht den Wert.
Sie sind die Etiketten auf den Farbtöpfen: "Diese Farbe ist für Buttons."

| Token                 | Verweist auf   | Zweck                                      |
| --------------------- | -------------- | ------------------------------------------ |
| `interactive-primary` | Grün/600       | Primäre Interaktionsfarbe (Buttons, Links) |
| `text-primary`        | Grau/800       | Haupttext-Farbe                            |
| `background-card`     | Neutrals/White | Hintergrund einer Karte                    |
| `status-error-text`   | Orange/600     | Fehler-Text                                |

Die semantischen Farben sind nach ihrem Zweck gruppiert:
Text, Interaktiv, Hintergrund, Rahmen, Status, Chart und Dekorativ.

### Die Verbindung

```
  Primitiv:     Grün/600 = #365f10
                    ▲
                    │  verweist auf
                    │
  Semantisch:   interactive-primary = Grün/600
                    ▲
                    │  verwendet
                    │
  Komponente:   [ Button ]  Hintergrundfarbe = interactive-primary
```

### Warum zwei Ebenen?

**Flexibilität:** Wenn sich das Branding ändert (z.B. Button-Farbe soll neu Blau sein),
muss nur eine einzige Zuweisung geändert werden — nicht hunderte Stellen im Code:

```
  Vorher:   interactive-primary → Grün/600
  Nachher:  interactive-primary → Blau/600
```

Alle Buttons, Links und andere interaktive Elemente ändern sich automatisch mit.

**Konsistenz:** Entwickler verwenden immer `interactive-primary` und müssen nicht
wissen, welcher genaue Grünton gemeint ist. Das entscheidet das Design System.

---

## Dark Mode — noch nicht verfügbar

Die Trennung von Farbe und Zweck erleichtert einen späteren Dark Mode.

### Wie funktioniert das?

Die semantischen Tokens haben aktuell nur einen Satz Werte — den Light Mode.
Sobald in Figma ein Dark Mode definiert wird, kommt ein zweiter Satz dazu:

| Token                 | Light Mode        | Dark Mode (Zukunft)          |
| --------------------- | ----------------- | ---------------------------- |
| `text-primary`        | Grau/800 (dunkel) | z.B. Grau/100 (hell)         |
| `background-card`     | Weiss             | z.B. Grau/900 (fast schwarz) |
| `interactive-primary` | Grün/600          | z.B. Grün/300                |

Komponenten könnten weiterhin `text-primary` verwenden. Nur der Wert dahinter würde sich je nach Modus ändern.

> Stell dir einen Lichtschalter vor: Die Etiketten auf den Farbtöpfen bleiben gleich,
> aber die Farbtöpfe selbst werden ausgetauscht.

### Was muss passieren damit Dark Mode kommt?

1. Dark Mode-Werte in Figma definieren (in den Figma Variables)
2. Export via Tokens Studio (wie gewohnt)
3. Die Verarbeitung und die CSS-Ausgabe um das zweite Farbschema erweitern
4. Beide Modi im Explorer und in Storybook prüfen, auch auf ausreichenden Kontrast

---

## Icons

Icons laufen ähnlich, aber ohne Tokens Studio: Designer legen neue Icons in Figma in die
Icon-Dropzone. Wer im Team den Claude-Skill `add-icons-to-figma` betreut (die Rolle "Icon-Verantwortliche"), lässt sie prüfen und
einsortieren. Mit dem Schritt "Sync to code" landen die fertigen Icons (Status "Ready") als
SVG-Dateien im Ordner `packages/icons/svg`. Daraus erzeugt `pnpm icons:generate` die
React-Komponenten. Für Blazor erzeugt `node scripts/generate-blazor-icons.mjs`
aus denselben Dateien Razor-Komponenten. Im Explorer findest du sie unter `/icons`.
Die Blazor-Preview und das npm-Paket `@ckwag/elements-icons` werden getrennt veröffentlicht.

Wird ein Icon umbenannt oder zusammengelegt, funktioniert der alte Name weiter (Alias), bis
die nächste Hauptversion erscheint. So geht bei Produkten nichts kaputt.

Die ausführliche Anleitung (Regeln für Icons, alle Werkzeuge, Dateiformate, Fehlerbehebung) steht in
`packages/icons/CONTRIBUTING.md`.

---

## Zusammenfassung

| Frage                                | Antwort                                                                  |
| ------------------------------------ | ------------------------------------------------------------------------ |
| **Wo werden Tokens definiert?**      | In Figma (Variables)                                                     |
| **Wie kommen sie in den Code?**      | Export übernehmen und `pnpm tokens:sync` ausführen                       |
| **Wo kann ich sie nachschlagen?**    | Im Explorer und in Storybook unter Foundations                           |
| **Was wenn sich eine Farbe ändert?** | Neu exportieren, Ausgaben erstellen und in beiden Ansichten prüfen       |
| **Warum zwei Ebenen?**               | Primitiv = Rohmaterial, Semantisch = Bedeutung. Flexibel und konsistent. |
| **Ist Dark Mode möglich?**           | Noch nicht. Die Pipeline verarbeitet aktuell nur das helle Farbschema.   |
| **Wie viele Tokens gibt es?**        | Ändert sich mit jedem Export; aktuelle Liste in Storybook (Foundations)  |

---

## Dein Workflow als Designer

```
1.  Figma öffnen → Tokens ändern/hinzufügen
2.  Tokens Studio Plugin → Export als JSON
3.  JSON-Datei in token-drop/ ablegen und der Entwicklung übergeben
4.  Nach der Verarbeitung die Änderungen im Explorer und in Storybook vergleichen
```
