---
outline: false
---


<script setup>
import MaterialColorList from '../.vitepress/theme/MaterialColorList.vue';
</script>


# Colors

Wherever a color is needed, use a HEX code, the predefined palette or RGB values. In the example below, all three give the same result:

<<< @/snippets/colors/formats.cs{6,11,16}

![Three identical light blue bars labelled 'HEX code', 'Predefined palette' and 'RGB values'.](/api-reference/colors-formats.webp){.example}


<div id="color-definitions"></div>
<div id="hex-colors"></div>
<div id="shorthand-hex"></div>
<div id="examples"></div>

## HEX codes

| Format      | Example     | Meaning                                       |
|-------------|-------------|-----------------------------------------------|
| `#RRGGBB`   | `#FF8800`   | Red, green and blue, each from 00 to FF       |
| `#AARRGGBB` | `#80FF8800` | Transparency first: 00 is invisible, FF solid |
| `#RGB`      | `#F80`      | Short form of `#FF8800`                       |
| `#ARGB`     | `#8F80`     | Short form of `#88FF8800`                     |

The hash sign is optional, and letter case does not matter.

::: warning
Some programs write transparency at the end: `#RRGGBBAA`. Colors inside [SVG](/api-reference/image/svg.md) files use this order too.
:::


<div id="alpha-channel"></div>

## Transparency

`WithOpacity` makes a color transparent, from 0 (invisible) to 1 (solid).

<<< @/snippets/colors/transparency.cs{7}

![A mountain landscape photo with a dark see-through strip at the bottom and a white caption on it.](/api-reference/colors-transparency.webp){.example}


<div id="material-design-colors"></div>

## Predefined palette

The `Colors` class contains the Google Material Design palette. Each name consists of a color and its shade.

| Shade                       | Recommended use                                           |
|-----------------------------|-----------------------------------------------------------|
| **Medium**                  | Base color                                                |
| **Lighten1** – **Lighten5** | Large areas and backgrounds, 5 is the lightest            |
| **Darken1** – **Darken4**   | Text and headings on a light background, 4 is the darkest |
| **Accent1** – **Accent4**   | Small elements that need attention                        |

`Brown`, `Grey` and `BlueGrey` have no accents. `Colors.Black`, `Colors.White` and `Colors.Transparent` are used without a shade.

<llm-only>

Available colors: `Red`, `Pink`, `Purple`, `DeepPurple`, `Indigo`, `Blue`, `LightBlue`, `Cyan`, `Teal`, `Green`, `LightGreen`, `Lime`, `Yellow`, `Amber`, `Orange`, `DeepOrange`, `Brown`, `Grey`, `BlueGrey`. Example: `Colors.DeepPurple.Lighten3`.

</llm-only>

<MaterialColorList />

::: info Obsolete API in 2026.12
| Obsolete                       | Use instead                      |
|--------------------------------|----------------------------------|
| `Colors.Black.WithAlpha(0.5f)` | `Colors.Black.WithOpacity(0.5f)` |
:::
