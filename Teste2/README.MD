# Desafio Técnico – Sequência de Fibonacci

## Objetivo do Desafio

Implementar uma aplicação console capaz de:

1. Solicitar ao usuário a entrada de um número.
2. Validar que o número informado seja **inteiro**, **positivo**, maior que **0** e menor que **20**.
3. Gerar e exibir uma sequência de Fibonacci com a quantidade de termos correspondente ao número informado.

A sequência de Fibonacci segue o padrão:
1, 1, 2, 3, 5, 8, 13, ...

Onde cada termo é a soma dos **dois anteriores**.

---

## Regras de Entrada

A aplicação deve aceitar apenas valores numéricos:

- Inteiros  
- Positivos  
- Maior que 0  
- Menor que 20  

Exemplos de entradas válidas:

- `1`
- `5`
- `10`
- `19`

Exemplos de entradas inválidas:

- `0`
- `20`
- `-3`
- `abc`
- `3.5`

---

## Saída Esperada

Ao receber um número válido, o programa deve gerar a quantidade especificada de termos da sequência de Fibonacci.

Exemplo:

Entrada:
19

Saída:
1 1 2 3 5 8 13 21 34 55 89 144 233 377 610 987 1597 2584 4181

---

## Explicação da Lógica

A lógica utilizada segue a definição clássica da sequência de Fibonacci:

1. Os dois primeiros termos são fixos:
1 e 1

2. Para gerar cada novo termo:
próximo = anterior + atual

3. O algoritmo percorre a quantidade informada pelo usuário e:
- Imprime o termo atual  
- Calcula o próximo termo  
- Atualiza os valores anteriores  

Representação simplificada:
a = 1
b = 1

imprimir a
imprimir b

para i = 3 até N:
c = a + b
imprimir c
a = b
b = c


O algoritmo possui complexidade **O(n)**, processando termo por termo sem redundância.

---

## Exemplo de Execução Completa

Entrada:
19


Processo interno:
- Inicia com `1 1`
- Gera os próximos termos somando sempre os dois anteriores

Resultado:
1 1 2 3 5 8 13 21 34 55 89 144 233 377 610 987 1597 2584 4181


---

## Conclusão

Este desafio demonstra domínio sobre:

- Validação de entrada  
- Manipulação de inteiros  
- Estruturas de repetição  
- Construção de sequências matemáticas  
- Implementação clara e eficiente de lógica sequencial

A implementação segue as regras propostas e produz exatamente o comportamento esperado.
