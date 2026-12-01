<p align="center">
  <img src="https://raw.githubusercontent.com/Goblanch/mw-settings-wizard/main/Documentation~/Images/banner.png" alt="MiradorWorks Settings Wizard" width="100%">
</p>

<p align="center">
  <a href="https://openupm.com/packages/com.miradorworks.settings/"><img src="https://img.shields.io/npm/v/com.miradorworks.settings?label=openupm&registry_uri=https://package.openupm.com" alt="openupm"></a>
  <a href="https://openupm.com/packages/com.miradorworks.settings/"><img src="https://img.shields.io/badge/dynamic/json?color=brightgreen&label=downloads&query=%24.downloads&suffix=%2Fmonth&url=https%3A%2F%2Fpackage.openupm.com%2Fdownloads%2Fpoint%2Flast-month%2Fcom.miradorworks.settings" alt="downloads"></a>
  <img src="https://img.shields.io/badge/Unity-6000.0%2B-black?logo=unity" alt="Unity 6000.0+">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-blue" alt="MIT"></a>
</p>

# MiradorWorks Settings Wizard

> 🇪🇸 Español · [🇬🇧 English](#english)

Sistema de ajustes de juego para Unity: eliges qué ajustes tiene tu juego, añades los tuyos heredando de una clase y tu UI los pinta sin cambios.

## Características

- **Solo los ajustes que necesitas:** cada juego elige los suyos en un `SettingsProfile`.
- **Ampliable:** un ajuste nuevo es una clase que hereda de `ToggleSetting`, `RangeSetting` o `ChoiceSetting`, sin tocar el paquete ni la UI.
- **Ajustes de juego sin código** (sensibilidad, dificultad…) creados desde el menú Create y leídos por id: `settings.Get<float>("controls.mouse.sensitivity")`.
- **Sin UI impuesta:** el paquete da datos y eventos. Incluye un menú de ejemplo.
- **Aplicar y revertir:** ajustes inmediatos o diferidos, con confirmación y reversión automática.
- **Presets** (Bajo, Medio, Alto…) con detección automática de "Personalizado".
- **Audio** con AudioMixer o AudioListener, ampliable a otros motores de audio.
- **Idioma y textos localizables** con Unity Localization.
- **Guardado intercambiable:** JSON por defecto, o tu sistema de guardado con `ISettingsStorage`.
- **URP sin tocar tus assets:** los ajustes gráficos modifican una copia en runtime del URP Asset.
- **Sin singletons ni estado estático.**

## Ajustes incluidos

| Pantalla | Gráficos | Audio | General |
| --- | --- | --- | --- |
| Modo de pantalla | Calidad de texturas | Volumen por canal | Idioma |
| Resolución | Render scale (URP) | Silencio | |
| VSync | Calidad de sombras (URP) | | |
| Límite de FPS | Antialiasing MSAA (URP) | | |
| | Preset de calidad | | |

## Requisitos

- Unity `6000.0` o superior.
- `com.unity.localization` `1.5.x` (se instala solo).
- URP `17.x` para los ajustes de URP (opcional).
- PC: Windows, macOS y Linux.

## Instalación

**Con OpenUPM** (recomendado):

```bash
openupm add com.miradorworks.settings
```

O a mano, en `Packages/manifest.json`:

```json
{
  "scopedRegistries": [
    {
      "name": "package.openupm.com",
      "url": "https://package.openupm.com",
      "scopes": ["com.miradorworks"]
    }
  ],
  "dependencies": {
    "com.miradorworks.settings": "0.2.0"
  }
}
```

**Con URL de Git:** Window → Package Manager → + → Install package from git URL…

```text
https://github.com/Goblanch/mw-settings-wizard.git#v0.2.0
```

Si tu proyecto no tiene Localization configurado: **Edit → Project Settings → Localization → Create**.

## Uso rápido

1. **Crea el perfil:** clic derecho en el Project → **Create → Mirador Works → Settings → Default Profile**. Se crea la carpeta `Game Settings` con todos los ajustes, categorías y presets.
2. **Crea el servicio** en el arranque del juego:

   ```csharp
   using MiradorWorks.Settings;
   using UnityEngine;

   public sealed class GameBootstrap : MonoBehaviour
   {
       [SerializeField] SettingsProfile settingsProfile;

       public SettingsService Settings { get; private set; }

       void Start()
       {
           Settings = new SettingsService(settingsProfile, new JsonFileSettingsStorage());
           Settings.Initialize();
       }

       void OnDestroy() => Settings?.Dispose();
   }
   ```

3. **Conecta tu UI** con `Get`, `Set` y los eventos `ValueChanged` y `ConfirmationRequested`, o parte del sample **Basic Menu** (Package Manager → Samples).
4. **Lee los ajustes desde el juego** por id: `settings.Get<bool>("controls.invert-y")`.

## Un ajuste propio

```csharp
using MiradorWorks.Settings;
using UnityEngine;

[CreateAssetMenu(menuName = "My Game/Settings/Detail Distance")]
public sealed class DetailDistanceSetting : RangeSetting
{
    public DetailDistanceSetting()
        : base(min: 0.5f, max: 2f, step: 0.25f, defaultValue: 1f, valueFormat: RangeValueFormat.Multiplier, decimals: 2) { }

    public override void Apply(float value, SettingsApplyContext context) => QualitySettings.lodBias = value;
}
```

Crea el asset, ponle un id y añádelo al perfil. Si el ajuste solo lo lee el juego, ni siquiera necesitas una clase: usa **Create → Mirador Works → Settings → Game**.

## Documentación

- [Manual de uso](Documentation~/Manual.es.md): instalación, uso, UI, guardado y cómo ampliarlo.
- [Documento de diseño](Documentation~/DESIGN.md): decisiones y especificación.
- [Changelog](CHANGELOG.md)

## Licencia

[MIT](LICENSE) © Mirador Works

---

<a id="english"></a>

# MiradorWorks Settings Wizard

> [🇪🇸 Español](#miradorworks-settings-wizard) · 🇬🇧 English

Game settings system for Unity: pick the settings your game needs, add your own by inheriting from a class, and your UI renders them without changes.

## Features

- **Only the settings you need:** each game picks its own in a `SettingsProfile`.
- **Extensible:** a new setting is a class inheriting from `ToggleSetting`, `RangeSetting` or `ChoiceSetting`, with no changes to the package or the UI.
- **Game settings without code** (sensitivity, difficulty…) created from the Create menu and read by id: `settings.Get<float>("controls.mouse.sensitivity")`.
- **No UI imposed:** the package provides data and events. A sample menu is included.
- **Apply and revert:** immediate or deferred settings, with confirmation and automatic revert.
- **Presets** (Low, Medium, High…) with automatic "Custom" detection.
- **Audio** with AudioMixer or AudioListener, extensible to other audio engines.
- **Language and localizable texts** with Unity Localization.
- **Pluggable saving:** JSON by default, or your own save system through `ISettingsStorage`.
- **URP without touching your assets:** graphics settings modify a runtime copy of the URP Asset.
- **No singletons or static state.**

## Included settings

| Display | Graphics | Audio | General |
| --- | --- | --- | --- |
| Display mode | Texture quality | Volume per channel | Language |
| Resolution | Render scale (URP) | Mute | |
| VSync | Shadow quality (URP) | | |
| Frame rate limit | MSAA anti-aliasing (URP) | | |
| | Quality preset | | |

## Requirements

- Unity `6000.0` or newer.
- `com.unity.localization` `1.5.x` (installed automatically).
- URP `17.x` for the URP settings (optional).
- PC: Windows, macOS and Linux.

## Installation

**With OpenUPM** (recommended):

```bash
openupm add com.miradorworks.settings
```

Or by hand, in `Packages/manifest.json`:

```json
{
  "scopedRegistries": [
    {
      "name": "package.openupm.com",
      "url": "https://package.openupm.com",
      "scopes": ["com.miradorworks"]
    }
  ],
  "dependencies": {
    "com.miradorworks.settings": "0.2.0"
  }
}
```

**With a Git URL:** Window → Package Manager → + → Install package from git URL…

```text
https://github.com/Goblanch/mw-settings-wizard.git#v0.2.0
```

If your project does not have Localization set up yet: **Edit → Project Settings → Localization → Create**.

## Quick start

1. **Create the profile:** right-click in the Project window → **Create → Mirador Works → Settings → Default Profile**. It creates a `Game Settings` folder with every setting, category and preset.
2. **Create the service** at your game's entry point:

   ```csharp
   using MiradorWorks.Settings;
   using UnityEngine;

   public sealed class GameBootstrap : MonoBehaviour
   {
       [SerializeField] SettingsProfile settingsProfile;

       public SettingsService Settings { get; private set; }

       void Start()
       {
           Settings = new SettingsService(settingsProfile, new JsonFileSettingsStorage());
           Settings.Initialize();
       }

       void OnDestroy() => Settings?.Dispose();
   }
   ```

3. **Hook up your UI** with `Get`, `Set` and the `ValueChanged` and `ConfirmationRequested` events, or start from the **Basic Menu** sample (Package Manager → Samples).
4. **Read settings from game code** by id: `settings.Get<bool>("controls.invert-y")`.

## Your own setting

```csharp
using MiradorWorks.Settings;
using UnityEngine;

[CreateAssetMenu(menuName = "My Game/Settings/Detail Distance")]
public sealed class DetailDistanceSetting : RangeSetting
{
    public DetailDistanceSetting()
        : base(min: 0.5f, max: 2f, step: 0.25f, defaultValue: 1f, valueFormat: RangeValueFormat.Multiplier, decimals: 2) { }

    public override void Apply(float value, SettingsApplyContext context) => QualitySettings.lodBias = value;
}
```

Create the asset, give it an id and add it to the profile. If only the game reads the setting, you do not even need a class: use **Create → Mirador Works → Settings → Game**.

## Documentation

- [User manual](Documentation~/Manual.md): installation, usage, UI, saving and extending it.
- [Design document](Documentation~/DESIGN.md) (Spanish): decisions and specification.
- [Changelog](CHANGELOG.md)

## License

[MIT](LICENSE) © Mirador Works
