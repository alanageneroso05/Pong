
# Pong — C# e Windows Forms

## Sobre o projeto

Este projeto consiste na implementação do clássico jogo Pong,
desenvolvido em C# utilizando Windows Forms e .NET 10.

O trabalho foi desenvolvido para a disciplina de Programação
Orientada a Objetos da Universidade Federal de São Paulo
(UNIFESP), sob orientação do professor doutor Rodrigo Colnago Contreras.

O objetivo é aplicar conceitos de Programação Orientada a
Objetos (POO) e programação concorrente com threads no
desenvolvimento de uma aplicação gráfica interativa.

## Funcionalidades

- Partida entre dois jogadores locais;
- Movimentação simultânea das raquetes;
- Movimentação automática da bola;
- Detecção de colisões com as raquetes e os limites da tela;
- Sistema de pontuação;
- Tela inicial com instruções;
- Pausa e retomada da partida;
- Reinício da partida;
- Identificação do jogador vencedor;
- Execução concorrente da lógica do jogo.

## Tecnologias utilizadas

- C#
- .NET 10
- Windows Forms
- Visual Studio Community 2026
- Git e GitHub

## Controles

| Tecla | Função |
| --- | --- |
| W | Jogador 1 - Subir |
| S | Jogador 1 - Descer |
| Seta para cima | Jogador 2 - Subir |
| Seta para baixo | Jogador 2 - Descer |
| Espaço | Iniciar, pausar ou continuar |
| R | Reiniciar a partida |

## Regras do jogo

- Cada jogador controla uma raquete vertical.
- A bola se movimenta automaticamente pelo campo.
- As raquetes devem impedir que a bola ultrapasse
  os limites laterais.
- Quando a bola ultrapassa uma lateral, o jogador
  adversário recebe um ponto.
- Após cada ponto, a bola e as raquetes retornam
  às suas posições centrais.
- O primeiro jogador a atingir 10 pontos vence.
- Após a vitória, uma nova partida pode ser iniciada
  pressionando a tecla R e, em seguida, Espaço.

## Arquitetura da aplicação

O projeto foi organizado em classes com responsabilidades
específicas, separando a interface gráfica, os objetos
e as regras do jogo.

| Arquivo | Responsabilidade |
| --- | --- |
| Program.cs | Inicialização da aplicação |
| Form1.cs | Interface gráfica e eventos do teclado |
| Form1.Designer.cs | Configurações do formulário |
| Jogo.cs | Regras, colisões, pontuação e threads |
| Raquete.cs | Propriedades e movimentação das raquetes |
| Bola.cs | Propriedades e movimentação da bola |

## Conceitos de Programação Orientada a Objetos

Durante o desenvolvimento, foram aplicados os seguintes
conceitos:

- Classes e objetos;
- Encapsulamento de atributos;
- Propriedades com get e set;
- Construtores parametrizados;
- Métodos públicos e privados;
- Composição de objetos;
- Herança na classe Form1;
- Separação de responsabilidades.

A classe Jogo é responsável por gerenciar duas instâncias
da classe Raquete e uma instância da classe Bola,
centralizando as regras da partida.

## Programação concorrente

A aplicação utiliza duas threads principais:

### Thread da interface gráfica

Responsável por:

- Capturar os eventos do teclado;
- Processar os eventos do formulário;
- Desenhar os elementos gráficos;
- Atualizar visualmente a aplicação.

### Thread do jogo

Responsável por:

- Atualizar as posições das raquetes;
- Movimentar a bola;
- Verificar colisões;
- Atualizar a pontuação;
- Verificar a condição de vitória.

A sincronização dos dados compartilhados entre as threads
é realizada por meio da instrução lock, evitando acessos
simultâneos às regiões críticas do código.

Também são utilizados:

- Thread.Start(): inicialização da thread;
- Thread.Sleep(): intervalo entre as atualizações;
- Thread.Join(): espera pelo encerramento da thread;
- volatile: visibilidade do sinal de execução entre threads.

Um Timer do Windows Forms solicita o redesenho da interface,
mantendo a atualização gráfica na thread principal.

## Como executar

### Pré-requisitos

- Sistema operacional Windows;
- Visual Studio Community 2026 ou versão compatível;
- Carga de trabalho Desenvolvimento para desktop com .NET;
- SDK do .NET 10.

### Execução pelo Visual Studio

1. Baixe ou clone este repositório.
2. Abra o arquivo Pong.slnx no Visual Studio.
3. Aguarde o carregamento do projeto.
4. Pressione F5 para compilar e executar.
5. Pressione Espaço para iniciar a partida.

### Execução pelo terminal

Com o SDK do .NET 10 instalado, abra o terminal
na pasta do projeto e execute:

```bash
dotnet run --project Pong.csproj
```


## Capturas de tela

### Tela inicial

![Tela inicial](imagens/tela-inicial.png)

### Partida em andamento

![Partida em andamento](imagens/partida.png)

### Jogo pausado

![Jogo pausado](imagens/pausa.png)

### Tela de vitória

![Tela de vitória](imagens/vitoria.png)

### Programação concorrente

Visualização da thread responsável pela lógica do jogo
na janela de depuração do Visual Studio.

![Thread do Jogo](imagens/threads.png)

### Estrutura do projeto

Organização das classes e dos arquivos da aplicação.

![Estrutura do projeto](imagens/estrutura-projeto.png)


## Vídeo demonstrativo

Confira o vídeo de demonstração do Ponong, apresentando seu funcionamento e suas principais funcionalidades.

▶️ [Assistir à demonstração do Ponong](https://drive.google.com/file/d/1QWgG3Msay_Fy4p5mOT7voreHzyoGnIgu/view?usp=sharing)

## Informações acadêmicas

- Universidade: Universidade Federal de São Paulo (UNIFESP)
- Campus: São José dos Campos
- Disciplina: Programação Orientada a Objetos
- Professor: Rodrigo Colnago Contreras
- Ano: 2026

## Autores

- Alana Generoso Fidélis da Cruz, Fernanda Ribeiro e Soraia Machado Abdouni.
