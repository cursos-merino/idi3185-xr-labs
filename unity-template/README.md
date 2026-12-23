# Proyecto Unity base

**Estado: proyecto base importado y compilado; todavía no contiene el módulo M1.**

La base se generó con Unity 6.3 LTS `6000.3.30f1`, Editor Apple Silicon,
en una ejecución batch exitosa con Unity Personal. Se conservaron los
`ProjectSettings` reales y se configuró el nuevo Input System.

## Paquetes resueltos

| Paquete | Versión resuelta |
|---|---|
| XR Interaction Toolkit | 3.3.2 |
| XR Core Utilities | 2.6.0 |
| Input System | 1.20.1 |
| Mathematics | 1.3.3 |
| Shader Graph | 17.3.0 |
| Unity UI | 2.0.0 |
| Unity Test Framework | 1.6.0 |

Las versiones están fijadas en `Packages/manifest.json` y su resolución real
quedó registrada en `Packages/packages-lock.json`, generado por Unity durante
la importación. El editor compiló correctamente y terminó la ejecución batch
con éxito. Falta verificar la escena XR y el comportamiento del simulador;
la compilación de paquetes no equivale a esa prueba funcional.

## Reimportar o comprobar el proyecto

Desde la raíz del repositorio, ejecuta en una Terminal con los permisos
normales de tu cuenta:

```bash
"/Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics -quit \
  -projectPath "$PWD/unity-template" \
  -logFile /tmp/idi3185-m1-template-import.log
```

El editor resolverá los paquetes, generará sus metadatos y escribirá
`Packages/packages-lock.json`. Conserva el lockfile generado y los `.meta`
en Git; no incluyas `Library/`, `Temp/`, cachés ni logs.

Los samples Starter Assets y XR Device Simulator ya están importados. La escena
y los tests del piloto M1 se preparan en sus proyectos específicos; esta carpeta
se conserva como base y no contiene la escena resuelta del módulo.

Los samples de Unity conservan su licencia en
`Assets/Samples/XR Interaction Toolkit/3.3.2/LICENSE.md`; no quedan relicenciados
bajo la licencia del código propio del curso.
