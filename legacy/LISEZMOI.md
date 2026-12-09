# Les sources du GOTO++

Voilà, vous avez téléchargé les sources de cette petite merveille.

# Installation

Pour compiler l'interpréteur historique sous Unix, utiliser [CMake](https://cmake.org/) depuis la racine du dépôt : `cmake -S legacy -B build-legacy '-DCMAKE_POLICY_VERSION_MINIMUM=3.5'`, puis `cmake --build build-legacy`. Sous Windows, le ramasse-miettes fourni demande une compilation 32 bits : `cmake -S legacy -B build-legacy-win32 -A Win32 '-DCMAKE_POLICY_VERSION_MINIMUM=3.5'`, puis `cmake --build build-legacy-win32 --config Release --target gotopp`.

# Licence

Hum, ce programme est distribué sous la GPL (voir le fichier LICENCE.txt pour en avoir un exemplaire en anglais). L'auteur c'est moi, Sidoine de Wispelaere.<br>
En gros, vous n'avez pas le droit de distribuer le GOTO++ avec une application qui n'est pas en source libre. Si vous y tenez, il faut me contacter pour avoir l'autorisation.

# Divers

Vous pouvez m'écrire à [gotopp@sidoine.net](mailto:gotopp@sidoine.net).<br>
Aux dernières nouvelles, le site officiel se trouve à l'adresse http://gotopp.org

# Auteurs

L'auteur est Sidoine de Wispelaere.<br>
Ont contribué aux spécifications du GOTO++ : Alexandre Béraud, Tout et Jésus NIAC.<br>
Ont eu l'aimabilité de me faire part de bugs : S L.
