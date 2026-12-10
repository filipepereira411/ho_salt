# ho_salt

Fichas das personagens do canal de animação sul-coreano **Ho salt** — HTML + CSS + JS puro, sem build.

- Elenco: https://hosalt.vercel.app
- Portal de Acesso: https://hosaltauth.vercel.app

## Produção

| Site | URL | Projeto Vercel | Root Directory |
| --- | --- | --- | --- |
| Personagens | https://hosalt.vercel.app | `ho_salt` | `/` |
| Portal de Acesso | https://hosaltauth.vercel.app | `ho_salt_auth` | `auth` |

Os dois projetos estão ligados ao repositório `filipepereira411/ho_salt` e publicam a partir
da branch `main`: **cada push gera um deploy de produção**. O `ho_salt_auth` usa o mesmo
repositório mas com *Root Directory* `auth`.

## Estrutura

| Ficheiro | Descrição |
| --- | --- |
| `index.html` | Elenco de personagens (filtro Todos / Fila da Frente / Fila de Trás), com ficha resumida por cartão. |
| `homem/index.html` | Página do Ho salt "O Homem e Dono dos Gatos" (personagem e criador). |
| `spoon/index.html` | Ficha do **Spoon**, a colher (personagem objeto / meme): identidade, aparições e curiosidades. |
| `rato/index.html` | Página de download das apps **Personagens no rato e no telefone** (PC e Android). |
| `rato/hosaltpersonagens_rato.exe` | Programa Windows (C#, WinForms/GDI+) com os 9 personagens a seguir o cursor. |
| `rato/hosaltpersonagens_telefone.apk` | App Android 5.0+ (~45 KB) com os 9 personagens a seguir o dedo; assinada, sem permissões. |
| `rato/Programa.cs` · `rato/build.ps1` · `rato/icone.ico` | Código-fonte, script de compilação e ícone da versão Windows. |
| `rato/android/` | Projeto Android (Java + Canvas, sem Gradle): `AndroidManifest.xml`, `src/`, `res/`, `build.ps1`, `hosalt.keystore`. |
| `auth/index.html` | Portal de acesso com login de Cliente e de Administrador (dados simulados em `localStorage`). |
| `README.md` | Este documento (documentação completa). |
| `LEIA-ME.md` | Guia rápido de utilização em português. |

URLs diretas: https://hosalt.vercel.app/homem · https://hosalt.vercel.app/spoon ·
https://hosalt.vercel.app/rato · https://hosalt.vercel.app/auth

## Elenco

| Personagem | Onde | Notas |
| --- | --- | --- |
| Ho salt | `homem/` | Homem da cabeça de cristal de sal, pescador, dono (atrapalhado) dos gatos. |
| Curry | `index.html` | Gato laranja, chega sempre primeiro. |
| Sig | `index.html` | Gato cinza, observa em silêncio. |
| Amogus | `index.html` | Gato cinzento das danças em grupo. |
| Salgu | `index.html` | Sphynx cor-de-rosa; "alperce" em coreano. |
| Loaf | `index.html` | Gata bege que se transforma em pão de forma. |
| Half | `index.html` | Metade preta, metade branca. |
| Maya | `index.html` | Gata clara, dança em grupo. |
| Spoon | `spoon/` | Colher cinzenta com olhos de contas: salta, parte a loiça e faz música. Não é um gato. |

## Portal de acesso (demonstração)

Dados guardados no `localStorage` do browser — não há servidor nem base de dados.

| Perfil | E-mail | Palavra-passe |
| --- | --- | --- |
| Cliente | `cliente@hosalt.pt` | `1234` |
| Administrador | `admin@hosalt.pt` | `admin123` |

## Local

Abrir os ficheiros diretamente no browser (os links `/auth`, `/homem`, `/spoon` e `/rato` precisam
de um servidor local), ou:

```powershell
npx serve .
```

## Deploy manual

```powershell
cd "C:\Users\JCPereira\Desktop\Filipe Pereira\sites\ho_salt"
vercel deploy --prod --yes --scope flda-2          # site das personagens
vercel link --yes --scope flda-2 --project ho_salt_auth
vercel deploy --prod --yes --scope flda-2          # portal de acesso (root "auth")
vercel link --yes --scope flda-2 --project ho_salt  # repor o link do root
```

> O deploy do `ho_salt_auth` tem de ser feito a partir da raiz do repositório com o projeto
> linkado (`--root-directory auth` nas definições). A partir de `auth/` a Vercel falha com
> *"The specified Root Directory "auth" does not exist"*.

## Personagens no rato e no telefone

Página: https://hosalt.vercel.app/rato — downloads diretos:
`/rato/hosaltpersonagens_rato.exe` (Windows 10/11, .NET Framework 4.8) e
`/rato/hosaltpersonagens_telefone.apk` (Android 5.0+, ~45 KB).

- Versão Windows: C# / WinForms / GDI+, `rato/Programa.cs`, compilada com `rato/build.ps1`.
- Versão Android: Java + Canvas, projeto em `rato/android/`, compilada sem Gradle por
  `rato/android/build.ps1` (`aapt2` + `javac` + `d8` + `zipalign` + `apksigner`).
- Nenhuma das duas envia dados para a rede nem pede permissões; a de Android só abre o
  YouTube (browser do sistema) com duplo toque num personagem.

## Histórico

| Data | Alteração |
| --- | --- |
| 2026-12-09 | Ficha do Spoon e cartão no elenco (`spoon/`). |
| 2026-12-10 | App de ambiente de trabalho (`rato/`) e versão Android (`rato/hosaltpersonagens_telefone.apk`). |
