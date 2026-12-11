# Projeto de Gestão — OtimizaSeller

## Sobre o projeto

O OtimizaSeller é um software voltado para vendedores e empresas do ramo de e-commerce, desenvolvido com o objetivo de auxiliar no gerenciamento de vendas e produtos em estoque.

O problema escolhido está relacionado à dificuldade de acompanhar o desempenho dos produtos, identificar aqueles com maior ou menor volume de vendas e prever a necessidade de reposição do estoque. Essa falta de previsibilidade pode prejudicar a organização e a tomada de decisões dos vendedores.

Diante disso, o sistema busca oferecer maior controle sobre as vendas e os produtos estocados, permitindo uma análise mais eficiente e auxiliando no planejamento e na tomada de decisões.

## Objetivo

O sistema conta com importação de dados por planilha, agilizando um trabalho que seria por sua vez totalmente manual. A partir desses dados, conseguimos prever em até sete dias o comportamento das vendas, o que consequentemente gera uma possibilidade de análise dos produtos em desfalque e do seguimento do estoque.

O fluxo das telas desenvolvidas é fácil de entender e as etapas que devem ser seguidas são compreensíveis, contando com os textos auxiliadores no corpo do site, estando a todo momento direcionando o usuário.

Por fim, espera-se que o software amplie o conhecimento da gestão e da organização dos produtos vendidos pela empresa, que a interação entre empreendedor e mercado de vendas seja cada vez mais estável, também que os vendedores tenham uma previsão maior e melhor de como seus negócios devem prosseguir.

## Disciplinas integradas

- Gestão de Projetos
- Análise de Dados
- Segurança da Informação
- Pesquisa Operacional

## Como executar

Para executar o projeto, deve-se ter na máquina os seguintes programas:

- Visual Studio 2022
- Visual Studio Code
- GitHub
- SQL Server Management Studio 2020/2022
- Navegador Google Chrome ou Microsoft Edge

### Ambientes de execução e linguagens

Ao executar, é preciso que haja os seguintes ambientes de execução/linguagens e suas respectivas versões:

- Node.js: 24.21.0
- Angular CLI: 22.2.0
- n2g-chart charts
- .NET 10.0

### Back-end

Iniciando o sistema com a API `OtimizaSeller.Api`, onde contém o CRUD de cada módulo e seus respectivos Services, Repositories, Controllers e DTOs, junto com o restante da estrutura construída.

### Front-end

Para ter acesso ao front-end, será necessário abrir o projeto no Visual Studio Code no caminho:

```text
Projeto-em-GSC\Front-end\OtimizaSeller.Web
```

Abrir o terminal e rodar o comando:

```bash
ng serve
```

Quando houver sucesso, aparecerá a URL utilizada no projeto. No navegador, utilizar essa URL (`http://localhost:***`) para acessar o site.

## Privacidade

Este repositório público não contém nomes completos, RAs ou outros dados pessoais dos integrantes. A identificação acadêmica consta somente no documento final enviado ao professor.
