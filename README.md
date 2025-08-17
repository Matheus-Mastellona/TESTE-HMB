# 📚 Contador de Buracos no Texto

---

## ✨ Visão Geral do Projeto

Este projeto em C# demonstra a contagem de "buracos" em caracteres de um dado texto. Ele inclui duas implementações: uma aplicação de console simples para uso rápido via terminal e uma aplicação Windows Forms (GUI) para uma experiência de usuário mais interativa, com a capacidade de salvar os resultados em um arquivo.

---

## 🎯 Definição de "Buracos"

A lógica central do projeto define "buracos" nas letras da seguinte forma:

* **1 Buraco:** Caracteres como `A`, `D`, `O`, `P`, `Q`, `R`.
* **2 Buracos:** O caractere `B`.
* **0 Buracos:** Todos os outros caracteres (incluindo números, símbolos e espaços) não são contados.

A contagem é **insensível a maiúsculas/minúsculas** e **remove acentos** antes de realizar o cálculo.

---

## 🚀 Funcionalidades

### Aplicação de Console (`Program.cs`)

* **Entrada de Texto:** Solicita que o usuário digite um texto no console.
* **Cálculo de Buracos:** Processa o texto fornecido e calcula o número total de buracos.
* **Saída:** Exibe o texto original e a quantidade de buracos encontrados diretamente no console.

### Aplicação Windows Forms (`Form1.cs`)

* **Interface Gráfica Amigável:** Permite que o usuário insira o texto em uma caixa de texto.
* **Botão "Contar Buracos":** Ao clicar, exibe o resultado da contagem de buracos em um rótulo na própria interface.
* **Botão "Salvar resultado em txt":** Permite salvar o texto digitado e o resultado da contagem em um arquivo `Saida.txt` na mesma pasta da aplicação.
* **Tratamento de Erros:** Inclui tratamento básico de erros para a operação de salvamento de arquivo.

---

## 🛠️ Tecnologias Utilizadas

* **C#**: Linguagem de programação principal.
* **.NET**: Framework para desenvolvimento das aplicações.
    * A versão de console geralmente usa `.NET Core` ou `.NET` mais recente.
    * A versão Windows Forms tradicionalmente usa `.NET Framework`, mas também pode ser `.NET 5+` com Windows Desktop SDK.

---

## 📦 Como Compilar e Executar

### Pré-requisitos

* SDK do .NET (para compilar e executar).
* Visual Studio.

### Aplicação de Console

1.  Navegue até o diretório onde `Program.cs` está localizado via terminal/linha de comando.
2.  Compile a aplicação:
    ```bash
    dotnet build
    ```
3.  Execute a aplicação:
    ```bash
    dotnet run
    ```
    Siga as instruções no console.


### Aplicação Windows Forms

1.  Abra o projeto no Visual Studio.
2.  Compile a solução (`Build` > `Build Solution`).
3.  Execute a aplicação (`Debug` > `Start Debugging` ou pressione `F5`).
    Você também pode ir até a pasta `bin/Debug` (ou `bin/Release` após uma compilação de release) e executar o arquivo `.exe` gerado.

---