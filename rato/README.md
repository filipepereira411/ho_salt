# Personagens no rato e no telefone

Os personagens do **Ho salt** a viverem no teu dia a dia, estilo *Bonzi Buddy*:

| Plataforma | Ficheiro | O que faz |
| --- | --- | --- |
| PC (Windows 10/11) | `hosaltpersonagens_rato.exe` | Janela transparente sempre por cima, que deixa passar os cliques; os 9 personagens seguem o cursor. |
| Telefone (Android 5.0+) | `hosaltpersonagens_telefone.apk` | Ecrã inteiro; os 9 personagens seguem o dedo, com a mesma física e as mesmas falas. |

Ambas falam em balões em português, têm o elenco completo e dicas de *helper*.

Página de download: **https://hosalt.vercel.app/rato**

## Ficheiros

| Ficheiro | O que é |
| --- | --- |
| `hosaltpersonagens_rato.exe` | Programa Windows já compilado (só precisa do .NET Framework 4.8, que o sistema já tem). |
| `hosaltpersonagens_telefone.apk` | App Android assinada, ~45 KB, sem permissões e sem acesso à rede. |
| `Programa.cs` | Fonte da versão Windows (C# / WinForms / GDI+, sem dependências externas). |
| `build.ps1` | Volta a compilar o `.exe` com o `csc.exe` do .NET Framework. |
| `icone.ico` | Ícone da app de Windows e da bandeja (cabeça de cristal de sal). |
| `android/` | Projeto Android completo (Java + Canvas, sem Gradle nem bibliotecas): `AndroidManifest.xml`, `res/`, `src/`, `build.ps1`, `hosalt.keystore`. |

## Utilização — PC

1. Duplo-clique em `hosaltpersonagens_rato.exe` (há uma cópia no Ambiente de Trabalho).
2. Os 9 personagens aparecem junto ao cursor e seguem-no pela área de trabalho.
3. Ícone na bandeja do sistema (junto ao relógio):
   - **Falar agora** — um deles diz uma frase;
   - **Todos os personagens** / nome de um personagem — mostrar todos ou só um;
   - **Tamanho** — Pequeno / Médio / Grande;
   - **Mostrar/Ocultar** — esconde sem fechar;
   - **Iniciar com o Windows** — liga/desliga a entrada em `HKCU\...\Run`;
   - **Abrir elenco (site)** / **Canal do YouTube**;
   - **Sair** — fecha de vez.
4. Clique num personagem (passa pelo ambiente de trabalho): ele fala.
   Duplo-clique: abre o canal https://www.youtube.com/@ho_salt.
5. De vez em quando largam uma dica (*helpers*): água, pausa para os olhos, postura, commit.

## Utilização — telefone

1. Abrir https://hosalt.vercel.app/rato no telefone e transferir o `.apk`.
2. Abrir o ficheiro transferido. Se o Android pedir, autorizar *instalar de fontes
   desconhecidas* para o browser ou para o gestor de ficheiros.
3. Arrastar o dedo: os nove perseguem-no com física de mola e balanço.
4. Tocar num personagem para ele falar; duplo toque abre o canal do YouTube.
5. O botão *Voltar* fecha a app. Não há definições a configurar nem permissões a conceder.

## Personagens

Ho salt, Curry, Sig, Amogus, Salgu, Loaf, Half, Maya e **Spoon** (a colher), com
as cores e manias descritas em https://hosalt.vercel.app.

## Notas técnicas — Windows

- A janela tem ~700×520 px (escala médio) e acompanha o cursor: só essa área é
  redesenhada, o que mantém o consumo baixo.
- Transparência real por pixel (`UpdateLayeredWindow`, `WS_EX_LAYERED`), sem cor
  de máscara, e `WS_EX_TRANSPARENT` para os cliques atravessarem a janela.
- O clique nos personagens é detetado por um *low-level mouse hook* (`WH_MOUSE_LL`).
- Instância única (mutex) — abrir duas vezes não duplica a bandeja.
- Só redesenha quando há movimento ou fala; parado, praticamente não gasta CPU.

## Notas técnicas — Android

- Um único `Activity` (`MainActivity`) e uma `View` (`Palco`) que desenha em `Canvas`;
  sem AppCompat, sem bibliotecas, sem Gradle.
- Física de mola igual à da versão Windows; o primeiro personagem persegue o dedo e
  os restantes orbitam-no em anel, com balanço em `sin`.
- Nenhuma permissão no manifesto: não usa internet (`INTERNET` só seria necessária
  para o duplo toque, que abre o YouTube por `Intent` no browser do sistema).
- `minSdk 21` (Android 5.0) e `targetSdk 34`; funciona em qualquer arquitetura
  (não tem código nativo) — só um `classes.dex`.
- Assinado com `android/hosalt.keystore` (chave de fãs, palavra-passe `hosalt123`):
  manter o mesmo keystore para futuras atualizações instalarem por cima.

## Recompilar

Windows:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Android (requer Android SDK + JDK 21; não precisa de Gradle):

```powershell
powershell -ExecutionPolicy Bypass -File .\android\build.ps1
```

O script usa `aapt2`, `javac`, `d8`, `zipalign` e `apksigner` do SDK e escreve
`hosaltpersonagens_telefone.apk` nesta pasta. Se alterar o ícone de Windows, repita
a compilação com `/win32icon:icone.ico`; os ícones Android estão em
`android/res/mipmap-*/ic_launcher.png`.
