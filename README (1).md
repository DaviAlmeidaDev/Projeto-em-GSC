# Projeto em Gestão de Sistemas Computacionais — OtimizaSeller

Turma: 2026/2

Repositório: https://github.com/DaviAlmeidaDev/Projeto-em-GSC

## Sobre o projeto

O **OtimizaSeller** é uma aplicação web que ajuda vendedores de marketplace a entender o desempenho dos produtos e a se planejar. O usuário importa o histórico de vendas em lotes, o sistema organiza os dados por produto e por dia e gera uma **previsão de vendas para os próximos 7 dias** por regressão linear, exibida em um gráfico no dashboard (vendas reais x tendência prevista).

## Etapas desenvolvidas

1. **Gestão de Projetos:** TAP, objetivos SMART, EAP, cronograma, RACI, custos e riscos.
2. **Análise de Dados:** base, limpeza, KPIs, gráficos, estatística e análise crítica.
3. **Segurança da Informação:** ativos, riscos, controles, políticas e resposta a incidentes.
4. **Pesquisa Operacional:** modelo matemático, função objetivo, restrições, código e resultados.

## Estrutura do repositório

```
/gestao-de-projetos        documentos editáveis (TAP, EAP, cronograma, RACI...)
/analise-de-dados          base, dicionário e notebook
/seguranca                 matriz de riscos, controles e políticas
/pesquisa-operacional      modelo e código
/OtimizaSeller.API         back-end (.NET)
/front-end                 front-end (Angular)
```

## Tecnologias

- **Back-end:** C#, .NET (ASP.NET Core Web API), autenticação JWT
- **Front-end:** Angular, TypeScript, Chart.js (ng2-charts)

## Previsão de vendas

Regressão linear simples (`y = a + b·x`), com `x` = dias desde a primeira venda. Dias sem venda entram como 0, a previsão nunca é negativa e é arredondada para inteiro.

```
GET /api/historicovenda/previsao?idProduto={id}
Authorization: Bearer {token}
```

## Como executar

```bash
# Back-end
cd OtimizaSeller.API
dotnet restore
dotnet run

# Front-end
cd front-end
npm install
ng serve
```

Acesse `http://localhost:4200`.
