# Futhark's Adventure – Notes du présentateur

Présentation du 18/12/2026 · Durée visée : environ 11 min 15 de présentation + 2 à 3 min de questions-réponses

| # | Slide | Durée |
|---|---|---|
| 1 | Titre | 15 s |
| 2 | Parcours | 1 min 15 |
| 3 | Pitch | 45 s |
| 4 | Démo, parties 1 et 2 (dans le jeu) | 3 min 30 |
| 5 | Génération des étages | 1 min 30 |
| 6 | Le cerveau et l'écran | 1 min |
| 7 | Penser avant de coder | 30 s |
| 8 | Du code qui se lit | 1 min |
| 9 | Méthode de travail | 45 s |
| 10 | Et ensuite ? | 45 s |
| 11 | Merci + questions-réponses | le reste |

---

## 1. Titre

- Rien à lire.
- « Bonjour, je suis Laurent Corten, et je vais vous présenter Futhark's Adventure, mon projet de fin de formation. »

---

## 2. D'où je viens, où je vais

- Ne pas lire la frise.
- Le fil rouge : « J'ai toujours optimisé des systèmes et animé des groupes ; aujourd'hui, je fais les deux dans le jeu vidéo. »
- Terminer sur « Ce que je cherche » : c'est la phrase qu'un recruteur doit retenir.

---

## 3. Pitch

Le contexte narratif en 30 secondes :

- Futhark, guerrier·e tombé·e au combat, arrive au Valhalla.
- Odin lui lance un défi : traverser les neuf royaumes.
- Comme Futhark est déjà mort·e, chaque mort le ou la ramène au début : c'est l'explication du roguelike dans l'univers du jeu.

Transition : « Le prototype, c'est le premier royaume, avec des étages à l'infini. Je vous montre. »

---

## 4. Démo

Laisser la slide quelques secondes à l'écran, puis **alt-tab** vers le jeu.

### Partie 1 : la tension nourriture, vie et score

1. Lancer la run avec la **seed préparée**.
2. Faire quelques pas en montrant la nourriture qui descend.
3. Expliquer la tension : explorer rapporte du score, mais coûte de la nourriture.
4. Lancer une hachette : visée automatique, nombre limité.
5. Prendre la sortie et montrer le score qui monte.
6. Au passage, faire remarquer le *game feel* (nouveau en v0.2.0) : chiffres de dégâts flottants, clignotement rouge de la créature touchée, bord rouge de l'écran quand on est touché, bannière d'étage.

### Partie 2 : l'IA des monstres

- **La question de design :** un monstre qui poursuit parfaitement, c'est injuste, car impossible de lui échapper. Un monstre qui bouge au hasard, c'est idiot, car il n'y a aucune tension.
- **La réponse :** deux comportements recalculés à chaque tour, **Errance** et **Poursuite**.
  - Montrer un draugr qui prend le joueur en chasse dès qu'il entre dans sa zone de vision.
  - En poursuite, chaque direction a une probabilité (se rapprocher, rester, reculer) : le monstre se trompe parfois, et on peut le semer. Fuir et le montrer.
  - En errance, le monstre garde un cap et évite les allers-retours, pour avoir l'air de patrouiller.
  - Les probabilités se règlent par type de monstre, sans toucher au code.

Puis **alt-tab** pour revenir aux slides.

> À vérifier avant le 18 : la seed choisie fait apparaître les bons monstres et une poursuite rapidement.

---

## 5. Variés… mais toujours jouables

- **La question de design :** comment avoir de la variété sans jamais produire un étage injouable ou ennuyeux ?
- La réponse en trois temps :
  1. **Une structure :** le gabarit garantit que tout est relié.
  2. **Du hasard dans la structure :** les tailles des pièces, les croisements.
  3. **Des garde-fous :** les distances minimales, la régénération d'un étage raté.
- Les captures sont en **vue de debug** (une couleur par type de case) : on y lit mieux la structure qu'avec les sprites.
- Les fusions : quand deux grandes pièces se touchent, elles fusionnent visuellement, sans mur, mais restent deux pièces distinctes dans les calculs. Ça casse la régularité de la grille à peu de frais. Le montrer sur une capture où ça se voit.
- Bonus pour un public technique : chaque étage a sa propre seed, dérivée de celle de la run. Une run est donc reproductible à l'identique, ce qui est pratique pour le debug et pour la démo.

---

## 6. Le cerveau et l'écran

- **Pour tous :** « Le cerveau du jeu ne sait pas à quoi ressemble l'écran. On pourrait changer tous les graphismes sans toucher une seule règle. »
- **Pour les devs :** c'est imposé techniquement. L'assembly Core n'a aucune référence au moteur Unity, donc une erreur de structure ne compile même pas.
- **Le coût, à dire franchement :** beaucoup plus de conception au départ. En contrepartie, chaque système se teste et se modifie seul.

---

## 7. Penser avant de coder

- « Le schéma précédent, c'est la version propre. Voilà la vraie. »
- Avant chaque gros bloc, je dessinais les flux au tableau :
  - à gauche, ce qui se passe quand on appuie sur une flèche ;
  - à droite, tout ce qui se construit pour générer un étage.
- Ça m'évitait de coder dans le vide, et c'est ce qui m'a permis de m'y retrouver dans un projet de cette taille.

---

## 8. Du code qui se lit

- **À gauche, la State Machine :** même sans connaître le C#, on lit « dans le menu, sur nouvelle partie, aller en jeu ». Ma State Machine est faite maison, conçue pour se lire comme une phrase.
- **À droite, le cerveau d'un monstre :** c'est le comportement que vous venez de voir dans la démo. Chaque tour, le monstre choisit son comportement, attribue un poids à chaque direction, puis tire au sort.
- Ajouter un comportement, c'est ajouter une classe sans modifier celles qui existent : c'est le principe ouvert/fermé de SOLID.

> L'extrait de droite est simplifié : `CanChasePlayer()` résume le test « joueur visible et atteignable ». Si on te pose la question, dis-le simplement.

---

## 9. Méthode de travail

- **Les tests :** 732 tests automatiques sur le cœur du jeu, relancés à chaque modification.
- **L'IA :** le dire simplement, sans se justifier.
  - « Je l'utilise comme un collègue exigeant, pas comme un générateur de code. »
  - « Je dois justifier chaque choix, et je sais expliquer chaque ligne. »
  - « C'est un outil du métier aujourd'hui, et je préfère vous montrer comment je l'utilise. »
- **Git :** 26 branches en deux mois. Chaque vague vert-de-gris est une fonctionnalité développée à part, puis intégrée dans dev. Les grises sont des refactorisations. main ne reçoit que des versions stables, aujourd'hui la v0.2.0.

---

## 10. Et ensuite ?

- Parcourir rapidement la frise : v0.2.0 (prototype avec sprites et retours visuels), puis le palier 0.5, puis la vertical slice, puis le jeu complet.
- La difficulté « gestion de projet », en 30 secondes :
  - « Mon objectif était une vertical slice. »
  - « À mi-parcours, j'ai vu que je n'y arriverais pas sans sacrifier la qualité. »
  - « J'ai choisi de couper le périmètre plutôt que la qualité : tout ce qui manque est listé et planifié. »

---

## 11. Merci !

- Laisser cette slide affichée pendant toutes les questions-réponses : les QR codes et l'email restent visibles.