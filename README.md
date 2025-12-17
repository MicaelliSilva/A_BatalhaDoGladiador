# A Batalha Do Gladiador ⚔️

Um simulador de batalha em turnos desenvolvido em C# (Console Application), focado em lógica de jogos, geraçao de números aleatórios e controle de fluxo.

## 📜 Sobre o Desafio

O objetivo foi criar um sistema de combate onde o jogador (Gladiador) enfrenta um inimigo (Orc) até a morte. O desafio principal foi gerenciar os turnos, a aleatoriedade dos danos e o gerenciamento de recursos (poções).

### Regras do Jogo:
1.  **Status Inicial:**
    * **Gladiador:** 100 HP | 3 Poções.
    * **Orc:** 120 HP.
2.  **Mecânica de Turnos:** O jogo roda dentro de um laço `while` que só para quando um dos combatentes chega a 0 de vida.
3.  **Ações do Jogador:**
    * 🗡️ **Atacar:** Causa dano aleatório (entre 10 a 20).
    * 🛡️ **Defender:** Recebe apenas metade do dano no turno do inimigo.
    * 🧪 **Curar:** Recupera 30 HP (gasta 1 poção).
4.  **Ações do Inimigo:** O Orc ataca automaticamente após o jogador, causando dano aleatório (entre 15 a 20).
