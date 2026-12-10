# LEIA-ME — Ho salt

Guia rápido. A documentação completa está no [README.md](README.md).

## O que é

Sítio de fãs do canal de animação sul-coreano **Ho salt**: fichas das personagens,
página do criador, ficha do Spoon (a colher), portal de acesso de demonstração e as apps
dos personagens a seguir o cursor (PC) ou o dedo (telefone).

## Abrir

| O quê | Link |
| --- | --- |
| Elenco | https://hosalt.vercel.app |
| O Homem e Dono dos Gatos | https://hosalt.vercel.app/homem |
| Spoon, a colher | https://hosalt.vercel.app/spoon |
| Apps: PC (.exe) e telefone (.apk) | https://hosalt.vercel.app/rato |
| Portal de Acesso | https://hosalt.vercel.app/auth · https://hosaltauth.vercel.app |

## Portal de acesso (demo)

| Perfil | E-mail | Palavra-passe |
| --- | --- | --- |
| Cliente | `cliente@hosalt.pt` | `1234` |
| Administrador | `admin@hosalt.pt` | `admin123` |

Os dados ficam no `localStorage` do browser — não há servidor nem base de dados.

## Apps "Personagens no rato e no telefone"

Em https://hosalt.vercel.app/rato há dois botões — um para PC e outro para telefone.

**PC (.exe):**

1. Transferir `hosaltpersonagens_rato.exe` e executar (SmartScreen: *Mais informações →
   Executar assim mesmo*).
2. Ícone na bandeja junto ao relógio: falar, mostrar todos/só um, tamanho,
   iniciar com o Windows, sair.
3. Clique num personagem → fala; duplo-clique → canal do YouTube.

Requisitos: Windows 10/11 com .NET Framework 4.8. Não precisa de instalação.
Recompilar: `powershell -ExecutionPolicy Bypass -File .\rato\build.ps1`.

**Telefone (.apk):**

1. Transferir `hosaltpersonagens_telefone.apk` e abrir o ficheiro; se o Android pedir,
   autorizar *instalar de fontes desconhecidas*.
2. Arrastar o dedo: os nove seguem-no. Tocar num personagem → fala; duplo toque → YouTube.
3. Botão *Voltar* fecha a app. Requisitos: Android 5.0 ou superior, qualquer modelo.
   Sem permissões e sem acesso à rede.

Recompilar (precisa do Android SDK + JDK 21):
`powershell -ExecutionPolicy Bypass -File .\rato\android\build.ps1`.

## Local

```powershell
cd "C:\Users\JCPereira\Desktop\Filipe Pereira\sites\ho_salt"
npx serve .
```

## Publicar

```powershell
git push            # o deploy de produção é automático (Vercel ligado a main)
```

Projetos Vercel: `ho_salt` (root `/`) e `ho_salt_auth` (root `auth`), ambos ligados ao
repositório `filipepereira411/ho_salt`.
