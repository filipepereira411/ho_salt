# ho_salt

Fichas das personagens do canal de animação sul-coreano **Ho salt** — HTML + CSS + JS puro, sem build.

## Produção

| Site | URL | Projeto Vercel | Root Directory |
| --- | --- | --- | --- |
| Personagens | https://hosalt.vercel.app | `ho_salt` | `/` |
| Portal de Acesso | https://hosaltauth.vercel.app | `ho_salt_auth` | `auth` |

Ambos os projetos estão ligados a este repositório e publicam a partir da branch `main`
(cada push gera um deploy de produção).

## Estrutura

| Ficheiro | Descrição |
| --- | --- |
| `index.html` | Elenco de personagens (filtro Fila da Frente / Fila de Trás). |
| `homem/index.html` | Página do Ho salt "O Homem e Dono dos Gatos" (personagem e criador). |
| `spoon/index.html` | Ficha do Spoon, a colher (personagem objeto / meme). |
| `auth/index.html` | Portal de acesso com login de Cliente e de Administrador (dados simulados em `localStorage`). |

Também disponível em https://hosalt.vercel.app/homem, https://hosalt.vercel.app/spoon e https://hosalt.vercel.app/auth.

## Local

Abrir os ficheiros no browser, ou:

```powershell
npx serve .
```
