O Projeto

O Pwstack Patcher Editor nasceu para resolver um problema real do ecossistema PW:

Editar UI do patcher e interfaces do cliente é lento, impreciso e propenso a erro.

Essa ferramenta permite editar visualmente:

Skins do launcher/patcher

Interfaces XML do Perfect World

Surfaces e assets de UI

Sem tentativa-e-erro.

🤝 Open Source & Colaboração

Este projeto foi aberto para a comunidade PW.

Se você desenvolve:

servidores Perfect World

ferramentas C++ / Lua

editores XML / UI

patchers custom

👉 Você é bem-vindo para colaborar.

Contribuições aceitas:

correções de bugs

melhorias de performance

novos templates de UI

suporte a novas versões do PW

melhorias no parser XML

refatoração e segurança

Antes de enviar PR, leia CONTRIBUTING.md.

✨ Funcionalidades
🖥️ Dois Modos de Edição
Modo	Descrição
Skin do Patcher	Edita launcher (botões, fundos, textos)
Interface do Jogo	Edita XML + Surfaces do cliente PW
🛠️ Recursos do Editor

Canvas visual com drag & drop

Painel de propriedades (X/Y/W/H, imagens, nomes)

Editor XML embutido com preview

Templates de controles:

Botão (Normal / Hover / Pressed)

Label

TextBox

Checkbox

Painel / Janela

Controle genérico

Drag & drop de imagens

Seleção múltipla

Alinhamento automático

Undo / Redo ilimitado

Exportação de componentes .pwc

Suporte PNG, JPG, BMP, TGA, DDS

Interface pt-BR

⌨️ Atalhos
Atalho	Ação
Ctrl+Z	Undo
Ctrl+Y	Redo
Ctrl+S	Salvar
Delete	Remover controle
Setas	Mover 1px
Shift + Setas	Mover 10px
🗂️ Formatos Suportados

Skin do Patcher (*.xml)

Interfaces PW (XML + Surfaces)

Imagens PNG, JPG, BMP, TGA, DDS

Compatível com clientes PW clássicos e forks.

💻 Requisitos

Windows 10/11 x64

.NET runtime embutido

Sem instalação necessária

🚀 Primeiros Passos
Editar Skin do Patcher

Abra PatcherEditor.exe

Escolha Skin do Patcher

Selecione skin.xml

Edite visualmente

Salve

Editar Interface do Jogo

Abra PatcherEditor.exe

Escolha Interface do Jogo

Aponte pasta interfaces e surfaces

Edite

Salve e substitua no cliente

📦 Roadmap

suporte multi-versão PW (1.3 → 1.5.5)

preview direto com assets do cliente

plugins Lua

export automático para patcher

integração CI para build automático

🛡️ Segurança

Ferramentas PW frequentemente manipulam arquivos sensíveis.

Regras do projeto:

Nunca commitar binários grandes

Nunca commitar configs de servidor

Nunca commitar DB ou SQLite WAL

Use .gitignore padrão.

🧠 Para Desenvolvedores PW

Este projeto faz parte do ecossistema:

Pwstack tools

Arena Oregon PvP system

Ferramentas internas de Perfect World

Objetivo: melhorar tooling para comunidade PW.

📜 Licença

MIT License
© Vinicius Rodrigues (Dexter) / Pwstack

Uso livre com atribuição.

❤️ Agradecimentos

Comunidade Perfect World devs
Colaboradores Pwstack

📬 Contato

Discord: Pwstack

GitHub Issues para bugs

Pull Requests são bem-vindos

✔️ Se você usa PW e quer ajudar…

👉 Abra uma Issue
👉 Envie um PR
👉 Sugira melhorias

Esse editor só vai evoluir com colaboração da comunidade.
