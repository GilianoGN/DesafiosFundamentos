# 🅿️ Estacionamento Capivara: Desafio Fundamentos C#
Este projeto é uma aplicação de console desenvolvida em C# para simular o gerenciamento básico de um estacionamento. Ele permite o cadastro, a remoção (cobrança), a listagem e a solicitação de limpeza de veículos, aplicando regras de negócio para cálculo de valores.
O projeto foi desenvolvido como parte de um desafio prático de fundamentos da plataforma __.NET__.

### ⚙️ Tecnologias Utilizadas
* __Linguagem__: C#
* __Framework__: .NET (Console Application)

### ✨ Funcionalidades
O sistema de Estacionamento oferece as seguintes opções no menu principal:
1. CADASTRAR VEÍCULO: Adiciona a placa de um veículo ao estacionamento, verificando se a placa já existe.
2. REMOVER VEÍCULO: Calcula o valor a ser pago com base nas horas estacionadas e remove o veículo.
3. LIMPAR VEÍCULO: Marca um veículo estacionado para limpeza, que será cobrada no momento da remoção.
4. LISTAR VEÍCULOS: Exibe todas as placas atualmente estacionadas.
5. ENCERRAR: Finaliza o programa.

### 📐 Regras de Negócio e Lógica
A classe _Estacionamento_ implementa a lógica central do projeto.

__Cálculo de Preços__

O valor total a ser pago pelo cliente é calculado utilizando a seguinte fórmula:

___Valor Total___  = ___Preço Inicial___ + (___Preço Por Hora___ x ___Horas Estacionadas___) + ___Preço Limpeza___

* O __Preço Inicial__ e o __Preço por Hora__ são definidos no início da execução.
* O __Preço Limpeza__ só é adicionado se o veículo tiver sido marcado para limpeza (opção 3 do menu).

__Validações de Placa__
1. A placa deve conter __exatamente 7 caracteres__ para ser cadastrada.
2. Não é permitido adicionar um veículo cuja placa já esteja estacionada.
3. Todas as comparações de placa são feitas de forma __case-insensitive__ (ignorando maiúsculas e minúsculas).

### 📂 Estrutura do Projeto
O projeto está organizado em duas classes principais:

* __Program.cs__: Contém o ponto de entrada da aplicação, o fluxo do menu (interface do usuário) e a inicialização do objeto Estacionamento com os valores de preço.
* __Estacionamento.cs__: É a classe principal que modela o estacionamento. Contém as listas internas de veículos e implementa todos os métodos de adicionar, remover, limpar e listar, incluindo a lógica de cálculo.

### 🚀 Como Executar
Para rodar este projeto em sua máquina:
1. __Pré-requisitos__: Certifique-se de ter o __.NET SDK__ instalado (versão 6.0 ou superior, recomendada para C# moderno).
2. __Clonar o Repositório__:
```Bash
git clone https://github.com/GilianoGN/DesafiosFundamentos.git
cd DesafiosFundamentos
```
3. __Compilar e Rodar__: Execute o comando _dotnet run_ no terminal, dentro da pasta do projeto.
```Bash
dotnet run
```
4. __Interação__: O programa solicitará o preço inicial, o preço por hora e o preço da limpeza, e em seguida exibirá o menu de opções para interação.

Desenvolvido por: Giliano G. Novais / [GitHub GilianoGN](https://github.com/GilianoGN)