<h1 align="center">🏫 Sistema Acadêmico - Protótipo .NET MAUI</h1>

<p align="center">
  <a href="https://dotnet.microsoft.com/en-us/apps/maui">
    <img src="https://img.shields.io/badge/.NET-MAUI-512BD4?logo=.net&style=flat-square" alt=".NET MAUI">
  </a>
  <a href="LICENSE">
    <img src="https://img.shields.io/badge/License-MIT-green?style=flat-square" alt="License MIT">
  </a>
</p>

<p align="center">
Sistema Acadêmico desenvolvido em <strong>.NET MAUI</strong> com <strong>XAML</strong>, voltado para aprendizado de layout, navegação, eventos e CRUD.
</p>

---

## 🎯 Funcionalidades

<ul>
  <li><strong>Tela Principal</strong>: Carrossel interativo com acesso a Períodos, Cursos e Disciplinas.</li>
  <li><strong>Gestão de Entidades</strong>: Pesquisa com barra de busca, cards dinâmicos, edição e exclusão diretamente nos cards.</li>
  <li><strong>Relacionamento N:N</strong>: Cursos podem ter múltiplas disciplinas e vice-versa, usando tabela associativa <code>CursoDisciplina</code>.</li>
  <li><strong>Design Interativo</strong>: Layout organizado com carrossel, Grid e HorizontalStack, com feedback visual.</li>
</ul>

---

## 🛠 Tecnologias Utilizadas

- **.NET MAUI** (C# + XAML)  
- **MVVM simplificado**  
- **SQLite** (para CRUD futuro)  
- **Visual Studio 2022/2023**  
- **Git/GitHub**  

---
## 🚀 Como Rodar

### Pré-requisitos
- Visual Studio 2022/2023 com .NET MAUI workload
- SDK .NET 7+

### Clonar o repositório
```bash
git clone https://github.com/seu-usuario/SistemaAcademico.git
cd SistemaAcademico

## 📌 Funcionalidades Futuras
- Integração completa com SQLite
- Validações de formulário e feedback ao usuário
- Filtros avançados na pesquisa
- Design responsivo aprimorado
