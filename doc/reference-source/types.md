# Types prédéfinis

Les types intégrés ci-dessous sont disponibles sans charger de module. Le `!` après un nom de type permet de déclarer une variable de ce type CLR ; le compilateur vérifie alors les affectations et les appels qu'il peut résoudre.

| Type GOTO++ | Type CLR | Usage |
| --- | --- | --- |
| `pingouin` | Union dynamique GOTO++ | `entier ou chances ou booleen ou chaine ou caractere ou colonie ou machineapingouin ou bebepingouin`. Les variables ordinaires gardent l'accès dynamique de GOTO++ ; cette union décrit les valeurs intégrées que le type peut contenir. |
| `entier` | `System.Int32` | Nombre entier signé sur 32 bits. |
| `chances` | `System.Double` | Valeur numérique utilisée notamment pour représenter des chances. |
| `booleen` | `System.Boolean` | Valeur logique `true` ou `false`. |
| `chaine` | `System.String` | Texte. |
| `caractere` | `System.Char` | Un caractère Unicode. |
| `colonie` | `GotoPP.Colonie` | Table de hachage dont les clés sont des chaînes et les valeurs des pingouins. |
| `machineapingouin` | `GotoPP.MachineApingouin` | Référence vers une étiquette et le programme compilé qui contient sa suite d'opcodes. |
| `bebepingouin` | `GotoPP.BebePingouin` | Référence modifiable vers la valeur d'un pingouin. |

## Types fournis par les modules

Les modules standard et les modules chargés par `GOTOMODULE` peuvent fournir leurs propres types. Leur disponibilité dépend du module concerné ; consultez la [référence des modules](modules/index.md).
