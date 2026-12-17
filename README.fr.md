# ![frame generation but better](art/logo.png)

**Choisis ton multiplicateur de génération d’images de ×2 à ×6 pour Vodka RDNA.**

Un utilitaire Windows x64 par **tpheremk**, disponible en français et en anglais.

[Télécharger pour Windows](https://github.com/tpheremk/frame-generation-but-better/releases/latest) · [English](README.md)

![Sélection du multiplicateur dans le setup](art/setup-fr.png)

## Installation

Le profil est expérimental et réservé au **jeu solo hors ligne**. Des artefacts ou des plantages restent possibles. Le multiplicateur demandé ne garantit pas un nombre précis d’images par seconde.

1. Configure Vodka RDNA et installe AMD FidelityFX dans les composants du lanceur. Ferme le jeu et le lanceur.
2. Ouvre `frame-generation-but-better-1.2.0-windows-x64.exe`. Si le dossier est introuvable, clique sur **Parcourir** et sélectionne le fichier `launcher-config.json` de Vodka RDNA.
3. Choisis **×2, ×3, ×4, ×5 ou ×6**. Le setup reprend le multiplicateur fixe déjà configuré ou propose ×4 par défaut. Clique sur **Installer** ou **Appliquer**, vérifie le dossier puis confirme.
4. Lance une partie. De retour dans le setup, sélectionne le même multiplicateur et clique sur **Vérifier**. Le setup contrôle les fichiers et le journal du dernier lancement. Sans trace suffisante dans le journal, le multiplicateur reste à confirmer.
5. Pour revenir en arrière, ferme le jeu et le lanceur puis clique sur **Restaurer**. Chaque restauration annule une modification. En cas de traînées, restaure le profil et réessaie sans l’option de maintien à grande vitesse.

## Réglages et sauvegardes

Le jeu fournit une entrée FSR ×2 en Ultra qualité. XeFG génère ensuite une à cinq images intermédiaires selon ton choix. Le setup désactive la génération dynamique et le module MFG du lanceur s’il est actif. L’option de maintien à grande vitesse règle `LARP_FG_PAUSE_SPEED` sur zéro. Désactivée, elle conserve le réglage existant.

Les sauvegardes restent dans `%LOCALAPPDATA%\VodkaRDNA-X4\Sauvegardes` pour conserver la compatibilité avec les versions précédentes. Garde ce dossier pour pouvoir restaurer tes anciens réglages.

Le setup contrôle les empreintes SHA-256 des archives et des fichiers extraits. Il réutilise les modules conformes pour changer de multiplicateur. Pour une installation sans connexion, place les deux archives indiquées dans le [guide anglais](README.md#what-changes) à côté de l’exécutable. Si Windows ne peut pas extraire le fichier 7z, installe [7-Zip x64](https://www.7-zip.org/).

## Compilation

Sous Windows x64 avec .NET Framework 4.8 et Windows PowerShell, lance les commandes suivantes à la racine du dépôt.

```powershell
.\compiler.cmd
.\tests\run.cmd
```

Le code est public. Aucune licence n’a encore été choisie pour le code du setup. Les composants tiers conservent leurs licences, dont la [SIL Open Font License](art/OFL.txt) pour Gaegu et sa variante Encre FR.
