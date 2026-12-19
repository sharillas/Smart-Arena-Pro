# Auditoria Smart Arena Pro (v2.7.0)

Data: 2026-12-18. Âmbito: repo `H:\Smart-Cue`, ramo `main`.

## 1. Método e limites

- Inventário de ficheiros e linhas de código (PowerShell).
- Pesquisa de padrões de risco em `src/` (catch vazios, `Dispatcher.Invoke`, `lock`, `async void`, `MessageBox`).
- Build `Release` com `AnalysisLevel=latest-recommended` (129 avisos) e `latest-all` (351 avisos).
- Testes `dotnet test` (25 testes).
- **Limite:** não foi feita revisão linha a linha de todo o código, nem análise de tempo de execução, nem testes com show real. As regras de código morto (`IDE0051`, `IDE0060`, etc.) são sugestões por defeito e não aparecem como avisos de build; a deteção de código morto fica por fazer com uma configuração `.editorconfig` que as eleve.

## 2. Números

| Métrica | Valor |
|---|---|
| Ficheiros rastreados pelo git | 105 (dos quais 7 são DLL do FFmpeg) |
| Ficheiros no disco (sem `.git`) | 5.448 |
| Linhas de C# em `src/` | 8.555 |
| Linhas de código próprio (todas as linguagens, sem artefactos) | 26.044 |
| `MainWindow.xaml.cs` | 2.175 linhas (o maior ficheiro) |
| Testes | 25, todos a passar |
| Build | 0 erros; 129 avisos (`latest-recommended`), 351 linhas de aviso (`latest-all`) |

## 3. Avisos do analisador (`latest-recommended`, 185 avisos únicos)

| Código | Nº | Significado | Risco em live |
|---|---|---|---|
| CA1806 | 51 | Código de retorno de chamadas nativas ignorado | **Alto** (ver 4.2) |
| CA1707 | 50 | Nomes com underscore (sobretudo nos testes) | Baixo |
| CA1051 | 39 | Campos públicos (em vez de propriedades) | Baixo |
| CA1869 | 11 | `JsonSerializerOptions` criado a cada chamada | Baixo |
| CA1805 | 9 | Inicializações desnecessárias | Baixo |
| CA1305 | 6 | Formatação sem `CultureInfo` | Médio (sistema em PT/locale diferente) |
| CA1310 | 5 | `StartsWith` sem `StringComparison` | Médio (mesmo motivo) |
| CA1852 / CA1861 / CA1838 / CA2201 | 11 | Diversos | Baixo |

## 4. Achados por prioridade

### 4.1 Alta: erros silenciosos

- **Blocos `catch { }` vazios (11 em `src/`):** `MainWindow.xaml.cs` 97 e 371; `FFDecoder.cs` 374–376 e 681; `AudioDeviceService.cs` 22; `CompanionControl.cs` 139; `VideoLog.cs` 40; e outros. Um erro engolido em live não deixa rasto.
- **Códigos de retorno do FFmpeg ignorados (19 sítios em `FFDecoder.cs`):** `avcodec_send_packet` (linhas 323–324), `avcodec_parameters_to_context` (142, 249), `av_seek_frame` (229), `av_opt_set_*` (255–260), `sws_scale` (586). Se um clip falhar, o erro não aparece e o ecrã pode ficar parado ou com imagem errada, sem alarme.
- **Retornos ignorados em `App.xaml.cs` (39, 63, 118–119):** `DwmSetWindowAttribute` e afins.

### 4.2 Alta: bloqueios e modais no caminho da UI

- **18 chamadas síncronas a `Dispatcher.Invoke` em `MainWindow.xaml.cs` (818–877)** e **20 `lock`**. Se uma thread de decodificação esperar pela UI enquanto a UI espera por um `lock`, o programa bloqueia (deadlock).
- **`MessageBox.Show` no handler global de exceções (`App.xaml.cs` 67–90):** a app marca a exceção como tratada e abre um diálogo modal. Em live, o operador fica preso ao diálogo e o estado pode estar corrompido. O README promete "UI errors never kill the show", mas o comportamento real é bloqueante.
- **`RunSelfTest` é `async void` (`MainWindow.xaml.cs` 284):** as exceções não tratadas ali escapam ao `try` do chamador.

### 4.3 Média: arquitetura

- **Um só processo para UI, decodificação e composição.** Uma exceção ou um bloqueio na UI pode parar a saída. O VIDEOHOST já resolve isto com motor e studio separados por IPC e um watchdog (`src/engine`, `src/watchdog`).
- **`MainWindow.xaml.cs` com 2.175 linhas** mistura UI, estado de show, playlist, OSC e áudio. É o principal risco de manutenção.
- **Layers limitadas:** até 4 layers (`LayerState.cs`, `LayerVm.cs`, `D3DCompositor.cs`). Não há slices, máscaras nem saídas externas por layer.

### 4.4 Média: cobertura de testes

- 25 testes cobrem OSC, playlist e `ProjectStore`.
- Não há testes para decodificação, composição, layers, transições nem corte de energia. São exatamente os caminhos que correm em live.

### 4.5 Baixa: repo e disco

- **Três `.git` aninhados:** raiz, `VIDEOHOST-PLAYER/` e `SmartPlayer_old_Project/`. Os commits de uma parte não aparecem na outra.
- **7 DLL do FFmpeg (~130 MB) versionadas em `thirdparty/`.** Ficam no histórico para sempre. Convém mover para release ou Git LFS.
- **Artefactos no disco (não rastreados, mas ocupam ~1,3 GB):** `publish/` (574 MB, com `FFmpeg/FFmpeg/` duplicado), `release-assets/` (457 MB, com instaladores 2.6.8 e 2.7.0 e o `.tgz` do módulo 2.6.2), `dist/` (284 MB).
- **Código antigo dentro do repo:** `SmartPlayer_old_Project/` (226 MB, Python, obsoleto, com `build/` e `__pycache__/`). O README diz que as versões antigas estão "arquivadas fora do repo", o que não é verdade.
- **Documentação desatualizada:** o README indica o módulo Companion como v2.6.2, mas o CI menciona a v2.6.9.

### 4.6 Baixa: ícone

- `src/SmartArenaPro.App/Assets/app-icon.svg` é um glifo genérico (triângulo de play dentro de uma seta circular). Já foi trocado várias vezes entre 2.6.3 e 2.7.0. Ver proposta em `docs/icon-propostas/`.

## 5. Plano para um motor fiável em live

Fases (por ordem de impacto):

1. **Eliminar erros silenciosos (1 semana).** Substituir os 11 `catch` vazios por registo com contexto. Tratar todos os códigos de retorno do FFmpeg e levar falhas de decodificação a um alarme visível no operador.
2. **Remover bloqueios (1 semana).** Trocar os `Dispatcher.Invoke` síncronos por `BeginInvoke`. Substituir o `MessageBox` do handler global por um indicador não modal. Tornar `RunSelfTest` um `Task` com tratamento de erros.
3. **Separar a saída da UI (3–4 semanas).** Mover decodificação e composição para um processo de motor com watchdog, como o VIDEOHOST. Em caso de falha, a saída fica no último frame e o motor é reiniciado com o último estado.
4. **Testes de caminho crítico (2 semanas).** Testes de decodificação com ficheiros reais (HAP, ProRes, NotchLC, H.264, WebM), de transição e de carga. Soak test de 8 horas com 80 clips.
5. **Limpeza (paralela).** Remover `SmartPlayer_old_Project/` do repo, eliminar os `.git` aninhados, mover DLL e artefactos para fora do git, e atualizar o README.

## 6. Layers como alternativa ao Resolume Arena

A versão atual faz compositing de até 4 layers com alfa e blend Normal/Add. Não tem matriz de clips, slices (mapeamento de quad), máscaras nem saídas externas por layer.

**Recomendação:** não construir "todas as funções" do Arena de raiz. Um produto assim leva anos a uma equipa. Em vez disso:

- Definir um âmbito fechado: matriz de clips, layers com transformação, máscaras, slices por saída, saídas NDI e Spout, OSC e MIDI.
- Reescrever só o núcleo de render (cena → layers → slices → saídas) em D3D11 e manter a UI, o OSC e o Companion.
- Consolidar os motores. Hoje há três (C#, C++ e Python), e o Smart Player é um quarto projeto em curso. Escolher um só antes de investir em layers.
