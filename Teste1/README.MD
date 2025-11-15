# Objetivo do Desafio

O objetivo é implementar uma aplicação console que receba uma string alfanumérica digitada pelo usuário e retorne essa mesma string após remover todos os caracteres duplicados adjacentes, mantendo apenas uma ocorrência de cada caractere consecutivo.

---

# Entrada e Saída Esperada

## Entrada
O usuário informa uma string alfanumérica contendo letras e/ou números.

Exemplos:
- AAABCCDDD  
- aaa111222ccc  
- 111223311  
- ABBA  

## Saída
A aplicação retorna a mesma string sem duplicações consecutivas.

| Entrada          | Saída   |
|------------------|---------|
| AAABCCDDD        | ABCD    |
| aaa111222ccc     | a112c   |
| AABBBA           | ABA     |
| 1222331          | 1231    |
| ABBA             | ABBA    |

---

# Explicação da Lógica

1. O primeiro caractere da string sempre é mantido.  
2. Cada caractere seguinte é comparado com o último que entrou no resultado.
3. Se for igual, é ignorado.  
4. Se for diferente, é adicionado ao resultado.  
5. Ao final, retornamos a string sem duplicações adjacentes.

A solução possui complexidade **O(n)**, processando a string apenas uma vez.