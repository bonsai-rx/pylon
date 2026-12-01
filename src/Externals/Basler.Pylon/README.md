# Basler.Pylon reference assembly

`ref/Basler.Pylon.dll` is a reference assembly. It carries only the public API metadata of the managed assembly in the Basler pylon software, with all method bodies removed. It is used only to compile this package and downstream packages against the pylon API. It is never deployed or loaded at runtime, where the assembly of the pylon software installed on the machine is used instead.

## Regenerating

The reference assembly is generated from the managed assembly of an installed pylon software with [Refasmer](https://github.com/JetBrains/Refasmer):

```
dotnet tool install --global JetBrains.Refasmer.CliTool
refasmer --omit-non-api-members true --output ref/Basler.Pylon.dll <pylon>/Development/Assemblies/Basler.Pylon/x64/Basler.Pylon.dll
```

Regenerate it only when changing the minimum supported pylon version. The current reference assembly was generated from pylon 7.1.0, assembly file version 7.1.0.19126.
