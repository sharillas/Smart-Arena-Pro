# Smart Arena Pro

**Video playout software for live stage events**: minimalist, dark, fast.
Cues, playlists (groups), GPU composition with layers (real alpha + blend modes),
instant GO, crossfade cross/dip, program preview, per-project output presets,
crash-safe operation, auto-backup, and full control via
Bitfocus Companion / Stream Deck (OSC).

Windows native (.exe, no .NET install required). Developed by SmartChoice.

Repositório: [sharillas/Smart-Arena-Pro](https://github.com/sharillas/Smart-Arena-Pro)

[![CI](https://github.com/sharillas/Smart-Arena-Pro/actions/workflows/ci.yml/badge.svg)](https://github.com/sharillas/Smart-Arena-Pro/actions/workflows/ci.yml)
![Version](https://img.shields.io/badge/version-2.7.0-2BC48A)
![.NET](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/platform-Windows%20x64-0078D4?logo=windows&logoColor=white)
![WPF](https://img.shields.io/badge/UI-WPF-0C54C2)
![Companion](https://img.shields.io/badge/Bitfocus%20Companion-module-2BC48A)
![OSC](https://img.shields.io/badge/OSC-UDP%208010%2F8011-8250DF)
![License](https://img.shields.io/badge/License-All%20Rights%20Reserved-red)

---

## Screenshots

### Lista de cues

![Smart Arena Pro - Lista de cues](screenshots/main-window.png)

### Em antena, com camada a compor sobre o clip

![Smart Arena Pro - Em antena](screenshots/main-window-playing.png)

### Definições de saída (ecrã e taxa de atualização)

![Smart Arena Pro - Definições de saída](screenshots/main-window-settings.png)

---

## Repositório

Este repositório contém a app **Smart Arena Pro** (`src/`, `tests/`, `installer/`).
As pastas `SmartPlayer_old_Project/` e `VIDEOHOST-PLAYER/` são versões anteriores
e estão dentro do repo, mas não fazem parte da app principal.

## Quick start

1. Download `SmartArenaPro-v2.7.0-win64.zip` (portátil) ou `SmartArenaPro-Setup-2.7.0.exe` (instalador) em [Releases](../../releases)
2. Install and run: no dependencies (self-contained .NET)
3. Drag videos into the list, double-click a cue or press **Space = GO**
4. The output opens fullscreen on your second display / projector
   (right-click **External Display** to pick the display + refresh preset)

## Highlights

- **Instant GO**: next cue preloaded and paused on frame 1
- **Real crossfade**: custom D3D11 GPU compositor (video + audio)
- **Crossfade cross/dip**: dissolve sobreposto ou fade através de preto (por cue)
- **Layers with real alpha + blend modes**: HAP Alpha / WebM overlays, PiP, lower-thirds, Normal/Add
- **Multi-layers**: até 4 layers dinâmicas (adicionar/remover), persistidas no projeto
- **Per-cue volume**: 25/50/75/100% por cue (aplicado ao áudio, guardado no projeto)
- **Fade editor na linha**: pegas arrastáveis de fade in/out no timebar de cada cue
- **PROGRAM preview**: live 30 fps preview of the composed output in the control window
- **Overlay de confiança**: cue atual + tempo restante no canto do ecrã de palco (botão OVL)
- **Output presets per project**: output display + refresh rate saved in the project file
- **Per-cue output routing**: cada cue pode ir para um ecrã específico (badge OUT na linha);
  o output move-se para esse ecrã quando a cue entra (LED + projetor no mesmo show)
- **Crash-safe**: global exception handlers; UI errors never kill the show
  (log + minidump em `%TEMP%`)
- **TDR-safe**: se a GPU reiniciar o driver, o compositor recria o device e continua
- **Áudio isolado**: falha do device de áudio nunca congela o vídeo
- **Projeto corrompido?**: o load cai automaticamente no auto-backup `.bak`
- **Projetos portáteis**: media dentro da pasta do show é guardada como caminho relativo
- **Output guard**: Escape on the stage display requires Ctrl+Shift+Esc (no accidental kills)
- **Show mode (Ctrl+L)**: lock UI, sem context menus/drag/add media acidentais em live
- **Auto-backup rotativo**: 5 cópias com timestamp (`*.bak.yyyyMMdd-HHmmss`)
- **CLI kiosk**: `SmartArenaPro.exe show.stageplayout.json --output --autoplay`
- **`--selftest`**: verificação pré-show automática (toca tudo, layers, exit code + relatório)
- **Frame drops monitor**: contador de vsync perdidos na status bar + OSC
- **Dirty indicator**: the title shows "•" and closing prompts to save
- **Playlists (groups)**: expandable, loopable, auto-chained cue groups
- **Per-cue controls**: play/stop/pause/rewind, mute, fill mode, rotation (0/90/180/270)
- **Cue IDs + color tags**: renumerated by list order, jump-to-cue chains
- **Stream Deck ready**: OSC control of everything (GO, prev, pause, layers, mutes, blend, volume, panic)
- **Companion module included**: presets + HH/MM/SS remaining-time feedback + current cue
- **Codecs**: MP4/MOV/MKV/WebM, H.264/HEVC/ProRes, **HAP** (the show codec)

## Companion / OSC

- OSC listen port: **8010**
- OSC feedback port: **8011** (remaining time: `/smartarenapro/time/hh|mm|ss`)
- Feedback target is configurable in **`companion.json`** (created next to the exe on
  first run): set `FeedbackHost` to the IP of the machine running Companion
- Módulo: `companion-module-smartarenapro/`. Na release: **`Companion-Module-SmartArenaPro-v<versão>.tgz`**
  (único ficheiro do módulo; importar no Companion e reiniciar; aparece como
  "Smart Arena Pro" em Connections → Add connection).
  Segue as convenções oficiais do Companion (`companion/manifest.json` + `companion/HELP.md`).
  Nota: o módulo é **MIT** por requisito do ecossistema Companion; a aplicação
  Smart Arena Pro em si é proprietária (All Rights Reserved).

## Compatibilidade e migração

A app passou a chamar-se Smart Arena Pro. Os identificadores técnicos mudaram com
migração automática, para não partir shows existentes:

- **OSC:** o prefixo oficial é `/smartarenapro/` (ex.: `/smartarenapro/go`). O antigo
  `/stageplayout/` continua aceite, por isso os botões do Companion e do Stream Deck
  já configurados funcionam sem alterações.
- **Projetos:** o formato novo é `.smartarena.json`. Os projetos `.stageplayout.json`
  continuam a abrir, e o auto-backup segue a extensão do ficheiro.
- **Definições:** a pasta de dados passou a `%APPDATA%\SmartArenaPro\`. Se ainda não
  existir, a app lê as definições da pasta antiga `%APPDATA%\SmartPlayCue\`.
- **Companion:** o módulo passou a ter o id `smartarenapro`. Como o Companion associa
  os botões ao id da ligação, é preciso adicionar o módulo novo e reatribuir os botões.
  O módulo antigo pode ser removido depois.
- **Instalador:** o AppId é o mesmo, por isso a atualização substitui a versão anterior.

## Tests

```
dotnet test SmartArenaPro.sln -c Release
```

## Build

```
dotnet build SmartArenaPro.sln -c Release
dotnet publish -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -o publish
```

## License

**Copyright © 2026 Nelson Teixeira, SmartChoice. All Rights Reserved.**

Proprietary software, desenvolvido por Nelson Teixeira (SmartChoice).
Nenhuma parte pode ser copiada, modificada, distribuída ou usada sem
autorização prévia por escrito. Ver [LICENSE](LICENSE).
Componentes de terceiros: [NOTICE.md](NOTICE.md).
