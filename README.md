# Arkanoid – Joviat 26/27

Joc de trencar blocs fet amb Unity 6 (6000.3.25f1).

Per jugar, obriu l'escena `Assets/Scenes/MainMenu.unity` i premeu Play. Al Build Settings, `MainMenu` és l'escena 0 i `GameScene` és l'escena 1.

## Controls

| Tecla | Acció |
|---|---|
| `A` / `D` | Moure la pala a l'esquerra / dreta |
| `Espai` | Llançar la pilota (a l'inici i després de perdre una vida) |
| Ratolí | Botons del menú i dels panells |

## Menú principal i rècord

- El menú mostra la **millor puntuació** (*best score*) i els botons **Play** i **Quit**.
- El rècord es guarda amb `PlayerPrefs`, de manera que es conserva encara que es tanqui el joc. S'actualitza en el moment en què se supera durant la partida.
- **Play** sempre comença una partida nova: nivell 1, 0 punts i 3 vides (`GameData.NewGame()`).
- Quan s'acaben les vides apareix **Game Over** i el botó **Menu** torna al menú principal.

## Sistema de puntuació

| Acció | Punts |
|---|---|
| Destruir un brick | `10 × resistència del brick × nivell` |
| Recollir un power-up | `25` |

Per exemple, un brick de 3 impactes al nivell 2 dona 10 × 3 × 2 = **60 punts**. Els impactes que no trenquen el brick no donen punts: cada brick només puntua una vegada, quan es destrueix. Un control intern (`destroyed`) evita comptar-lo dues vegades.

## Pilota

- La pilota surt **cap avall amb una inclinació aleatòria de com a màxim 20°** respecte de la vertical, tant a l'inici com després de perdre una vida.
- **Rebot amb la pala:** l'angle de sortida depèn d'on toca la pilota (centre = vertical, extrems = fins a 60°). A més, el moviment de la pala en el moment de l'impacte hi afegeix un 30% d'influència, de manera que el jugador pot orientar la pilota.
- La velocitat és sempre constant i la direcció mai és gairebé horitzontal (component vertical mínima del 30%).

## Bricks

| Tipus | Impactes | Color |
|---|---|---|
| Normal | 1 | Blau cel |
| Resistent | 2 | Groc |
| Molt resistent | 3 | Vermell |

Quan un brick resistent rep un impacte, el seu color s'enfosqueix i hi apareixen **esquerdes**, que són més grans amb el segon impacte.

## Power-ups

Quan es destrueix un brick hi ha un **20%** de probabilitat que caigui un power-up. S'ha de recollir amb la pala; si cau fora de la zona de joc, desapareix sense aplicar l'efecte. Recollir-ne qualsevol dona 25 punts.

| Power-up | Lletra / color | Efecte | Durada | Si ja estava actiu |
|---|---|---|---|---|
| **Multibola** | `M` blau | Afegeix **2 pilotes** més. Només es perd una vida quan cau l'última pilota activa. | Fins que cauen | S'afegeixen 2 pilotes més |
| **Vida extra** | `+1` verd | +1 vida i s'actualitza el marcador | Instantani | Se suma una altra vida |
| **Pala ampliada** | `W` lila | La pala (i el seu collider) fa **×1,5** d'amplada | **10 s** | Es reinicia el temporitzador (no s'acumula) |
| **Pilota perforant** | `P` taronja | Les pilotes travessen i destrueixen els bricks sense rebotar, siguin de la resistència que siguin. Continuen rebotant amb la pala i les parets. La pilota es torna taronja. | **8 s** | Es reinicia el temporitzador |

En perdre una vida s'anul·len els efectes temporals: la pala torna a la mida original i la pilota deixa de ser perforant.

## Nivells i dificultat

- En destruir tots els bricks apareix el panell **Level complete!** i el botó **Next level** porta al nivell següent.
- La **puntuació i les vides es conserven** entre nivells (classe estàtica `GameData`).
- Cada nivell:
  - afegeix **una fila més** de bricks: 3 files al nivell 1, fins a un màxim de 8, amb 9 columnes;
  - augmenta la **probabilitat de bricks resistents**: 15% × nivell, fins a un màxim del 70%. Els de 3 impactes apareixen a partir del nivell 2.
- En acabar un nivell o la partida s'eliminen totes les pilotes i els power-ups que encara cauen, de manera que el final també funciona amb multibola o amb efectes actius.

## Sons

Hi ha efectes per al rebot amb la pala, el rebot amb les parets, l'impacte en un brick resistent, la destrucció d'un brick, la recollida d'un power-up, la pèrdua d'una vida, la victòria i el Game Over. Els sons són propis, generats per síntesi, i es troben a `Assets/Audio`.

## Organització del codi

| Script | Responsabilitat |
|---|---|
| `GameData` | Estat que es conserva entre escenes (nivell, punts, vides) i rècord amb `PlayerPrefs` |
| `GameManager` | Regles de la partida: puntuació, vides, pilotes actives, power-ups, final de nivell i de partida, sons i UI |
| `BrickManager` | Genera la graella de bricks segons el nivell |
| `Brick` | Resistència, dany visual i destrucció |
| `Ball` | Llançament, velocitat constant i rebot amb la pala |
| `Player` | Moviment de la pala i power-up de pala ampliada |
| `PowerUp` | Caiguda i recollida |
| `DeathZone` | Detecta les pilotes i els power-ups que cauen fora |
| `MainMenu` | Menú principal i rècord |
