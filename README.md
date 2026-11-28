# Minicurso de desenvolvimento de jogos 3D com Unity

Sejam bem-vindos ao minicurso de desenvolvimento de jogos 3D com a Unity!

Este repositório reúne um protótipo jogável em terceira pessoa feito em C#. Explore o cenário, colete todas as moedas e derrote todos os inimigos para vencer. Os corações recuperam vida durante a partida.

## Como jogar

1. No Unity Hub, adicione a pasta raiz do repositório como projeto e abra-a no Unity **6000.3.25f1**, a versão registrada no projeto. [Versão do editor](ProjectSettings/ProjectVersion.txt)
2. Aguarde a importação dos assets e a resolução dos pacotes.
3. Abra `NívelFinal` e clique em **Play** no editor. [Cena jogável](Assets/Scenes/N%C3%ADvelFinal.unity)

### Controles

| Ação | Teclado e mouse | Gamepad |
| --- | --- | --- |
| Mover | WASD ou setas direcionais | Analógico esquerdo |
| Girar a câmera | Movimento do mouse | Analógico direito |
| Correr | Shift esquerdo | Pressionar o analógico esquerdo |
| Pular | Espaço | A (Xbox) / × (PlayStation) |
| Ataque 1 | Clique esquerdo ou Enter | X (Xbox) / □ (PlayStation) |
| Ataque 2 | Clique direito | B (Xbox) / ○ (PlayStation) |

Os controles estão no mapa `Player` do Unity Input System. [Arquivo de ações](Assets/InputSystem_Actions.inputactions)

## Cenas

| Cena | Papel no projeto |
| --- | --- |
| [`NívelFinal.unity`](Assets/Scenes/N%C3%ADvelFinal.unity) | Nível completo do protótipo, com inimigos, itens coletáveis, HUD e telas de vitória e derrota. É a única cena habilitada para o build. |
| [`Nivel1.unity`](Assets/Scenes/Nivel1.unity) | Versão intermediária do nível, usada para desenvolver e testar movimentação, câmera e combate. |
| [`SampleScene.unity`](Assets/Scenes/SampleScene.unity) | Cena de exercícios iniciais com objetos simples e um script que apresenta os métodos do ciclo de vida de um componente Unity. |

As cenas do minicurso ficam em `Assets/Scenes/`. As pastas dos pacotes importados também contêm cenas demonstrativas dos próprios assets. [Configuração de cenas do build](ProjectSettings/EditorBuildSettings.asset)

## Funcionalidades do protótipo

- **Movimentação em terceira pessoa.** Caminhada, corrida e movimento orientado pela câmera orbital do Cinemachine. O pulo tem altura variável, aceita o comando por um breve intervalo depois de sair de uma borda (*coyote time*) e registra o comando dado pouco antes de tocar o chão (*jump buffering*).
- **Combate e inimigos.** O jogador tem dois ataques corpo a corpo. Os eventos de animação ativam a área de dano no momento do golpe. Os inimigos patrulham, perseguem e atacam conforme sua configuração, usando a malha de navegação do cenário (*NavMesh*).
- **Coleta e progresso.** Moedas contam para a vitória e corações recuperam vida. O HUD mostra a barra de vida e os contadores de moedas e inimigos derrotados.
- **Áudio e fim da partida.** Os passos têm variação de som e de tom. As telas de vitória e derrota permitem reiniciar o nível. Na versão exportada, o botão **Sair** fecha o jogo.

## Estrutura do projeto

| Caminho | Conteúdo |
| --- | --- |
| [`Assets/Scenes/`](Assets/Scenes/) | Cenas do minicurso e dados de navegação associados. |
| [`Assets/Scripts/`](Assets/Scripts/) | Código C# do jogador, dos inimigos, dos itens e da interface. |
| [`Assets/Prefabs/`](Assets/Prefabs/) | Prefabs do jogador, de variações de inimigos e de itens coletáveis. |
| [`Assets/Settings/`](Assets/Settings/) | Configurações de renderização da Universal Render Pipeline (URP) e perfis de Volume. |
| [`Packages/`](Packages/) e [`ProjectSettings/`](ProjectSettings/) | Dependências, versão do Unity e configurações do projeto. |

### Principais scripts

| Scripts | Responsabilidade |
| --- | --- |
| [`MovimentacaoJogador.cs`](Assets/Scripts/MovimentacaoJogador.cs) e [`ControleCamera.cs`](Assets/Scripts/ControleCamera.cs) | Controlam o movimento relativo à câmera, a gravidade e o pulo, e travam o cursor ao iniciar a cena. |
| [`CombateJogador.cs`](Assets/Scripts/CombateJogador.cs) e [`ArmaDano.cs`](Assets/Scripts/ArmaDano.cs) | Disparam as animações de ataque e aplicam dano uma vez por alvo a cada golpe. |
| [`InimigoIA.cs`](Assets/Scripts/InimigoIA.cs) | Coordena os estados do inimigo. Os sensores informam quando o jogador entra na área de detecção ou no alcance de ataque. |
| [`SistemaDeVida.cs`](Assets/Scripts/SistemaDeVida.cs) | Mantém a vida dos personagens, recebe dano e cura, e sinaliza alterações de vida e morte. |
| [`ItemColetavel.cs`](Assets/Scripts/ItemColetavel.cs) e [`DadosJogador.cs`](Assets/Scripts/DadosJogador.cs) | Tratam a coleta de moedas e corações e mantêm os contadores de moedas e inimigos derrotados. |
| [`GestorNivel.cs`](Assets/Scripts/GestorNivel.cs) e [`ControladorDeInterface.cs`](Assets/Scripts/ControladorDeInterface.cs) | Verificam as condições de vitória e derrota e atualizam o HUD e as telas de fim de partida. |
| [`SomPassos.cs`](Assets/Scripts/SomPassos.cs) | Reproduz os passos com variação de clipe e de tom. |

## Etapas do desenvolvimento

Cada commit do branch `Aulas` reúne as mudanças de uma aula. Consulte o histórico para acompanhar a construção do protótipo, da importação de modelos e da movimentação ao combate, à interface e ao polimento final. [Histórico do branch Aulas](https://github.com/YagoAmaral11/Minicurso-3D-Unity/commits/Aulas/)

## Créditos dos assets

O protótipo utiliza assets da Unity Asset Store. Créditos aos respectivos autores desses recursos.
