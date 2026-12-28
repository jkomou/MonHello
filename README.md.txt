# Démo interop C / WPF

Application WPF (MVVM) qui appelle une fonction C via P/Invoke.

Prérequis : Windows x64, SDK .NET 10, outils C++ de Visual Studio.

Dans « x64 Native Tools Command Prompt », à la racine du projet :

```
cd native
cl /W4 /LD hello.c hello_exports.c /Fe:hello.dll /link /DEF:hello.def
cd ..
dotnet test HelloTests
dotnet run --project HelloWpf
```