# NephroGuard Desktop — Design System (`DESIGN.md`)

> Single source of truth for visual tokens, typography, spacing, elevation, and UI ownership inside `NephroEdge.Desktop`. All views MUST consume `{StaticResource ...}` tokens from `Styles/MedTechTheme.axaml` rather than hardcoding hex colors or arbitrary pixel spacing.

## 1. Brand & Cool-Neutral Color Palette (WCAG 2.1 AA Verified)

| Role | Token (`MedTechTheme.axaml`) | Hex | Contrast / Usage |
| :--- | :--- | :--- | :--- |
| **Brand Navy (Primary Ink)** | `BrandNavyBrush` / `InkBrush` | `#0B2545` | `15.4:1` on white — primary titles, KPI values, tutorial chrome |
| **Brand Admiral** | `BrandAdmiralBrush` | `#134074` | `10.1:1` on white — secondary dark pills & accents |
| **Action Teal (Accessible CTA)** | `SafeTealBrush` | `#0D6E64` | **`5.9:1`** with `#FFFFFF` — primary buttons, active indicators |
| **Action Teal Hover** | `SafeTealDarkBrush` | `#09524B` | **`8.4:1`** with `#FFFFFF` — primary CTA hover |
| **Brand Bright Teal (Accent Only)** | `BrandTealAccentBrush` | `#00A896` | Decorative rules, 3–6px accent bars, icon highlights (never white text fill!) |
| **Soft Teal Tint** | `SafeTealSoftBrush` | `#E8F6F4` | Active nav background, safe confirmation tint |
| **Canvas (Chalk White)** | `CanvasBrush` | `#F4F7F6` | Page background behind elevated white cards |
| **Card Surface** | `SurfaceBrush` | `#FFFFFF` | Primary elevated cards (`Border.surface-card`) |
| **Subtle Surface** | `SurfaceSubtleBrush` | `#F1F5F4` | Recessed KPI boxes, empty-state panels (`Border.recessed-box`) |
| **Hairline Border** | `BorderBrush` | `#DCE5E8` | Subtle cool-gray borders |
| **Strong Border** | `BorderStrongBrush` | `#BFD0D6` | Input hover, secondary button borders |
| **Secondary Text (Body)** | `MutedInkBrush` | `#475B6E` | `6.8:1` on white — subtitles, body copy |
| **Tertiary Text (Labels)** | `SubtleInkBrush` | `#5C7185` | `4.9:1` on white — form labels, metadata (de-emphasized vs values) |
| **Clinical High Red** | `HighRedBrush` / `HighRedInkBrush` | `#DC2626` / `#991B1B` | Reserved strictly for life-safety / drug blocks (`IEC 60601-1-8`) |
| **Clinical Amber** | `MediumAmberBrush` / `MediumAmberInkBrush` | `#D97706` / `#92400E` | Moderate risk warnings & isolation tags |

## 2. Constrained Typography Scale (`Inter` + `Cascadia Mono`)
No fractional `.5` or arbitrary pixel sizes. Strictly:
- `12px` — Form labels (`TextBlock.field-label`), uppercase kickers (`TextBlock.kicker`), metadata
- `14px` — Body copy, form input values, buttons, subtitles
- `16px` — Card section titles (`TextBlock.card-title`)
- `20px` — Page titles (`TextBlock.page-title`)
- `24px` — Compact KPI values (`Dry Weight`)
- `36px` — Hero clinical score (`ML Risk %`)

## 3. Constrained Spacing & Radius Scale
- **Spacing:** `4`, `8`, `16`, `24`, `32` px only (tight `4px` label→input, `8px` related sibling controls, `16px` within-card sections & grids, `24px` card padding / major section separation).
- **Corner Radius:** `8px` (inputs, inner boxes, nav items), `12px` (surface cards), `16–20px` (pills & badges).

## 4. Two-Layer Elevation Scale (Refactoring UI Principle 5)
- **Raised Card (`Border.surface-card`):** `BoxShadow="0 1 2 0 #100B2545, 0 4 12 0 #0A0B2545"`
- **Sticky Header (`Border.banner-card`):** `BoxShadow="0 1 3 0 #0D0B2545"`
- **Primary Button (`Button.primary`):** `BoxShadow="0 1 2 0 #260B2545"`
- **Recessed Info Box (`Border.recessed-box`):** Zero shadow, `#F4F7F6` fill, `1px` `#DCE5E8` border.

## 5. Button Hierarchy (3 Levels)
1. **Primary (`Button.pill.primary`):** Solid `#0D6E64` fill, white text, subtle shadow — ONE per screen.
2. **Secondary (`Button.pill.secondary`):** White fill, `1px` `#BFD0D6` border, `#0B2545` text — supporting actions (`Fill Sample`, `Use Standard Settings`, `Show Explanation`).
3. **Tertiary / Ghost (`Button.ghost`):** Transparent fill, muted text, hover tint — low-emphasis actions (`Clear`, `Hide Guide`).
