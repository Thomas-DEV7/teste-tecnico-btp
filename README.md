<p align="center">
  <img src="https://media.licdn.com/dms/image/v2/D4D0BAQFSaqVgbZF7vw/company-logo_200_200/company-logo_200_200/0/1735821408411/brasilterminalportuario_logo?e=1764806400&v=beta&t=r2WMYEdcpEw0s1jjbfKhvw3h4NdvpRMdgKDRZyP89iA" width="120">
</p>

# Teste Técnico – BTP

Este repositório contém as implementações desenvolvidas para o teste técnico solicitado pela Brasil Terminal Portuário (BTP).

## Teste 1
Implementação de uma rotina para leitura de entrada alfanumérica e tratamento para remoção de caracteres duplicados consecutivos.

## Teste 2
Implementação da leitura de um número inteiro dentro de um intervalo específico e geração da quantidade correspondente de termos da sequência de Fibonacci.

Ambos os testes foram organizados em pastas separadas dentro do projeto.

---
---

# Questionário

## 1. Cite 6 fatores do Twelve-Factor App e explique cada um deles.
**Resposta:**  
1. **Codebase** – Uma única base de código versionada, com múltiplos deploys.  
2. **Dependencies** – Dependências devem ser declaradas e isoladas do ambiente.  
3. **Config** – Configurações devem ser armazenadas em variáveis de ambiente.  
4. **Backing Services** – Serviços externos devem ser tratados como recursos anexáveis.  
5. **Build, Release, Run** – Separação clara entre construção, liberação e execução.  
6. **Processes** – A aplicação deve ser stateless e escalável horizontalmente.

---

## 2. Quais são as principais camadas no desenvolvimento de um software?
**Resposta:**  
- Camada de Apresentação  
- Camada de Aplicação  
- Camada de Domínio  
- Camada de Infraestrutura  

---

## 3. Diferencie Arquitetura SOA X Arquitetura microserviços.
**Resposta:**  
- **SOA:** serviços maiores, integração via ESB, governança centralizada.  
- **Microserviços:** serviços pequenos e independentes, comunicação distribuída, deploys autônomos.

---

## 4. Qual é o objetivo de um API Management na arquitetura de serviços distribuídos? Cite vantagens e desvantagens.
**Resposta:**  
**Objetivo:** governança, segurança e monitoramento centralizado de APIs.  
**Vantagens:** autenticação central, rate limiting, analytics e versionamento.  
**Desvantagens:** custo, latência adicional e maior complexidade operacional.

---

## 5. Qual a diferença entre uma Struct e uma Class?
**Resposta:**  
- **Struct:** tipo por valor, mais leve, sem herança.  
- **Class:** tipo por referência, suporta herança e recursos completos de OOP.

---

## 6. Explique a grande diferença entre .NET e .NET CORE.
**Resposta:**  
- **.NET Framework:** legado, apenas Windows.  
- **.NET Core / .NET 5+:** multiplataforma, open source, mais rápido e modular.

---

## 7. Quais as principais diferenças entre REST e GRPC?
**Resposta:**  
- **REST:** JSON, HTTP 1.1, mais simples e universal.  
- **gRPC:** Protobuf binário, HTTP/2, baixa latência, suporte a streaming.

---

## 8. Explique como funciona um gerenciamento de rotas de uma SPA.
**Resposta:**  
As rotas são controladas no cliente pelo JavaScript, sem recarregar a página. O framework interpreta a rota e renderiza os componentes dinamicamente.

---

## 9. Falando sobre DevOps, comente o que conhece sobre.
**Resposta:**  
Cultura que integra desenvolvimento e operações com automação, integração contínua, entrega contínua, infraestrutura como código e observabilidade.

---

## 10. Explique sobre um método agile.
**Resposta:**  
Exemplo: **Scrum** — baseado em sprints, cerimônias, entregas incrementais e adaptação contínua.

---

## 11. Comente sobre CI e CD e algumas ferramentas do dia a dia.
**Resposta:**  
- **CI:** build e testes automáticos a cada commit.  
- **CD:** deploy automatizado em ambientes.  
**Ferramentas:** GitHub Actions, Azure DevOps, GitLab CI, Jenkins, ArgoCD.

---

## 12. Qual a diferença entre Docker e Containers.
**Resposta:**  
- **Containers:** conceito de isolamento.  
- **Docker:** plataforma que implementa containers com ferramentas próprias.

---

## 13. Qual a diferença entre Kubernetes e Openshift?
**Resposta:**  
- **Kubernetes:** orquestrador open source.  
- **OpenShift:** distribuição corporativa baseada em Kubernetes com segurança reforçada e ferramentas integradas.

---

## 14. Quais as vantagens e desvantagens sobre API e quais preocupações devemos ter quando escolhemos essa abordagem?
**Resposta:**  
**Vantagens:** integração rápida, reuso, flexibilidade.  
**Desvantagens:** latência, exposição de riscos.  
**Preocupações:** segurança, versionamento, rate limiting, observabilidade.

---

## 15. Como conseguimos garantir um nível de segurança satisfatório no uso de APIS?
**Resposta:**  
Autenticação forte, TLS, API Gateway, rate limiting, logs, auditoria e princípio do menor privilégio.

---

## 16. Para que serve uma arquitetura de mensagerias?
**Resposta:**  
Desacoplamento, resiliência, comunicação assíncrona e escalabilidade independente via filas ou streams.

---

## 17. Explique a estratégia SAGA em arquitetura de microservice.
**Resposta:**  
Orquestra transações distribuídas com ações compensatórias. Pode ser coreografada (eventos) ou orquestrada (serviço coordenador).

---

## 18. Descreva o seu entendimento sobre GitOps utilizando Kubernetes.
**Resposta:**  
Git como fonte de verdade das configurações. Ferramentas como ArgoCD sincronizam o cluster com o estado declarativo versionado.

---

## 19. Descreva detalhadamente algum case de sucesso em que você atuou diretamente no desenvolvimento para solução de algum problema, cite tecnologias e os desafios enfrentados.
**Resposta:**  
Um case de sucesso relevante da minha experiência foi minha atuação como Desenvolvedor Fullstack no **Grupo Adriano Cobbucio**, onde participei diretamente da otimização do fluxo de aplicações de crédito (INSS, FGTS, crédito pessoal e outras modalidades). O desafio principal estava na complexidade dos processos, no desempenho das integrações externas e na necessidade de garantir segurança e estabilidade em alto volume de requisições.

Atuei tanto no **Back-end** quanto no **Front-end**, utilizando tecnologias como **React**, **React Native**, **Vue.js**, **Angular**, **PHP (Laravel e CodeIgniter)**, **Node.js (NestJS)**, além de práticas de infraestrutura com **Docker**, **Kubernetes**, Azure e AWS. Um dos pontos críticos foi a criação e manutenção de APIs robustas, escaláveis e seguras, garantindo a integridade dos dados durante os fluxos de crédito e integrações com sistemas financeiros, como **SICRED** e **B3**.

Em paralelo, participei de um projeto sigiloso para a Americanas, onde o foco estava em performance, segurança e comunicação eficiente entre múltiplas aplicações internas.

Outro destaque foi minha atuação na empresa **CodeLoop**, no desenvolvimento do sistema **Higgins**, uma plataforma educacional com integração direta ao Google Meet para agendamentos entre alunos e professores. Contribuí na criação do painel administrativo, construção das APIs em Laravel e automatizações internas. Os principais desafios incluíam garantir estabilidade nas integrações com serviços externos, eficiência nos simulados, boa experiência do usuário e escalabilidade conforme o crescimento da plataforma.

Também trabalhei em produtos variados como BrevenLaw (análise de riscos LGPD/ESG), Search Brasil (plataforma de disparos de e-mails com foco em performance e segurança) e Versado Coffee (gestão de fidelidade e cashback), sempre aplicando boas práticas de desenvolvimento, otimização e arquitetura modular.

Esses projetos reforçaram minha experiência em aplicações distribuídas, APIs escaláveis, cloud computing e entregas com foco em performance, segurança e qualidade, atuando de forma direta para solucionar problemas reais e entregar valor consistente aos clientes.

(falei bastante tentando expressar minha experiência tecnica em projetos nacionais e internacionas, acho que empolguei um pouco risos-risos-risos(kkk))