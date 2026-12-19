# companion-module-smartarenapro

<img src="companion/logo.png" alt="Smart Arena Pro" width="128" />

Módulo oficial do **Smart Arena Pro** para Bitfocus Companion / Stream Deck (OSC).

## Estrutura

- `main.js` — entrypoint do módulo (ações, feedbacks, variáveis, presets, config)
- `presets.js` — presets de botões (transporte, layers, tempo)
- `companion/manifest.json` — manifesto oficial do Companion (obrigatório desde v3.0)
- `companion/HELP.md` — ajuda mostrada na UI do Companion

## Desenvolvimento

```bash
npm install
npm run check               # valida o modulo contra o Companion
powershell -File build-pack.ps1   # gera Companion-Module-SmartArenaPro-<versao>.tgz (importavel no Companion)
```

O `build-pack.ps1` é obrigatório para o `.tgz`: o `npm pack` não inclui a entrada
de diretório `package/` que o Companion exige no import.

No Companion: definir o "Developer modules path" para a pasta que contém este
módulo e (re)iniciar as ligações.

## Empacotamento oficial

A via oficial usa as ferramentas do ecossistema:

```bash
yarn install
yarn companion-module-build   # valida manifest + licenças e gera o .tgz
yarn companion-module-check   # validação apenas
```

## Licença

Este módulo é MIT (requisito do ecossistema Companion — o source de módulos
oficiais é sempre MIT). A aplicação Smart Arena Pro em si é proprietária
(All Rights Reserved, ver LICENSE na raiz do repo) — são artefactos distintos.
