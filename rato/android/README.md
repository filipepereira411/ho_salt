# App Android — Ho salt no telefone

Projeto Android mínimo (sem Gradle, sem bibliotecas) com os personagens do Ho salt
a seguir o dedo. Compila com o Android SDK + JDK e produz
`../hosaltpersonagens_telefone.apk`.

## Estrutura

| Caminho | O que é |
| --- | --- |
| `AndroidManifest.xml` | Pacote `pt.hosalt.personagens`, `minSdk 21`, `targetSdk 34`, uma única activity. |
| `src/pt/hosalt/personagens/MainActivity.java` | Activity: ecrã inteiro, cores das barras, abrir o canal no browser. |
| `src/pt/hosalt/personagens/Palco.java` | View: fundo, física de mola, toque, balões de fala, dicas. |
| `src/pt/hosalt/personagens/Bicho.java` | Modelo de um personagem. |
| `src/pt/hosalt/personagens/Desenho.java` | Desenho em `Canvas` (gato, Ho salt, colher, pão, metade, sphynx). |
| `res/mipmap-*/ic_launcher.png` | Ícone da app (cabeça de cristal de sal). |
| `hosalt.keystore` | Chave de assinatura (alias `hosalt`, palavra-passe `hosalt123`). |
| `build.ps1` | Compila, alinha e assina o APK. |

## Compilar

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Requer `ANDROID_HOME` (ou o SDK em `%LOCALAPPDATA%\Android\Sdk`) com
`build-tools/36.0.0` e `platforms/android-36`. O `javac` e o `keytool` têm de estar
no `PATH` (JDK 21).

O APK final fica em `..\hosaltpersonagens_telefone.apk`. O passo de assinatura usa
`hosalt.keystore`; para publicar atualizações, mantenha este ficheiro — se mudar de
chave, o Android recusa instalar por cima da versão anterior.

## Testar

```powershell
adb install -r ..\hosaltpersonagens_telefone.apk
adb shell am start -n pt.hosalt.personagens/.MainActivity
```
