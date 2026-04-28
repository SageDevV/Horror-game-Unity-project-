# My project

Projeto Unity com foco em movimentacao em primeira pessoa, interacao com ambiente e uma rotina simples de estacionamento automatico.

## Estrutura principal

- `Assets/Scripts`: scripts proprios do projeto.
- `Assets/Scenes/Main.unity`: cena principal.
- `Assets/RainMaker`: pacote de terceiros para chuva. Mantido sem refatoracao para evitar alterar codigo importado.

## Scripts de gameplay

### `PlayerMovement`

Responsavel pela locomocao do personagem, corrida e bloqueio de movimento durante os estados de sentar e levantar.

### `PlayerLook`

Controla a rotacao da camera, a deteccao de portas por raycast e a atualizacao do prompt de interacao na UI.

### `DoorController`

Anima a abertura e o fechamento da porta usando rotacao local e dispara os audios de abrir e fechar com tratamento de atraso.

### `CarAutoDrive.cs` (`CarAutoPark`)

Implementa uma pequena maquina de estados para o carro:

- ir ate o ponto de aproximacao
- alinhar com a vaga
- entrar na vaga
- corrigir a rotacao final

## Controles atuais

- `W`, `A`, `S`, `D`: mover o personagem
- `Mouse`: olhar ao redor
- `LeftShift`: correr
- `E`: interagir com portas
- `E`: sentar
- `R`: levantar

Os scripts agora expoem as teclas no Inspector, o que facilita ajustar esse mapeamento sem alterar codigo.

## Melhorias aplicadas

- campos de Inspector convertidos para `SerializeField` com escopo privado
- componentes cacheados em `Awake`
- logica dividida em metodos menores e mais legiveis
- validacoes extras para referencias opcionais e reproducao de audio
- atualizacao consistente do prompt da porta

## Proximos passos recomendados

- migrar o prompt de `UnityEngine.UI.Text` para `TextMeshPro`
- consolidar os inputs no `Input System` novo da Unity
- adicionar testes de Play Mode para portas e fluxo de estacionamento
