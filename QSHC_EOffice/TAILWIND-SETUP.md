# QSHC E-Office - Tailwind CSS Setup

## Prerequisites
- Node.js 18+ installed
- npm

## Quick Start

### 1. Install Dependencies
```bash
cd QSHC_EOffice
npm install
```
This will automatically:
- Install Tailwind CSS and plugins
- Install Alpine.js
- Copy Alpine.js to `wwwroot/lib/alpinejs/`

### 2. Build Tailwind CSS
```bash
# Production build (minified)
npm run css:build

# Development (with watch mode)
npm run css:watch

# Full build (Alpine.js + CSS)
npm run build
```

### 3. Run the Application
```bash
dotnet run
```

## Font Setup (Kanit)

Font files are already downloaded in `wwwroot/fonts/kanit/`:
- Kanit-Light.woff2 (300)
- Kanit-Regular.woff2 (400)
- Kanit-Medium.woff2 (500)
- Kanit-SemiBold.woff2 (600)
- Kanit-Bold.woff2 (700)
- Kanit-Italic.woff2

If you need to re-download fonts:
1. Go to https://fonts.google.com/specimen/Kanit
2. Download and extract woff2 files to `wwwroot/fonts/kanit/`

## Directory Structure
```
QSHC_EOffice/
??? wwwroot/
?   ??? css/
?   ?   ??? input.css        # Tailwind source (edit this)
?   ?   ??? tailwind.css     # Compiled output (auto-generated)
?   ??? fonts/
?   ?   ??? kanit/           # Kanit font files (.woff2)
?   ??? lib/
?       ??? alpinejs/
?           ??? alpine.min.js # Copied from node_modules
??? node_modules/
?   ??? alpinejs/            # Alpine.js source
??? tailwind.config.js       # Tailwind configuration
??? package.json             # NPM scripts and dependencies
??? TAILWIND-SETUP.md        # This file
```

## NPM Scripts
| Script | Description |
|--------|-------------|
| `npm run css:build` | Build minified CSS for production |
| `npm run css:watch` | Watch mode for development |
| `npm run css:dev` | Build CSS without minification |
| `npm run copy:alpine` | Copy Alpine.js to wwwroot |
| `npm run build` | Full build (Alpine + CSS) |

## Features
- **No CDN Required**: All assets are local for intranet deployment
- **Responsive Design**: All pages work on mobile, tablet, and desktop
- **Thai Font (Kanit)**: Beautiful Thai typography loaded locally
- **Alpine.js from NPM**: JavaScript library managed via npm
- **Component Classes**: Reusable CSS components

## Custom Components Available

### Buttons
```html
<button class="btn-primary">Primary</button>
<button class="btn-secondary">Secondary</button>
<button class="btn-success">Success</button>
<button class="btn-danger">Danger</button>
<button class="btn-outline">Outline</button>
<button class="btn-ghost">Ghost</button>
```

### Forms
```html
<div class="form-group">
    <label class="form-label">Label</label>
    <input class="form-input" type="text" />
    <span class="form-error">Error message</span>
</div>
```

### Cards
```html
<div class="card">
    <div class="card-header">
        <h3 class="card-title">Title</h3>
    </div>
    <div class="card-body">Content</div>
    <div class="card-footer">Footer</div>
</div>
```

### Tables
```html
<div class="table-container">
    <table class="table">
        <thead>
            <tr><th>Header</th></tr>
        </thead>
        <tbody>
            <tr><td>Data</td></tr>
        </tbody>
    </table>
</div>
```

### Alerts & Badges
```html
<div class="alert-success">Success message</div>
<div class="alert-danger">Error message</div>
<span class="badge-primary">Badge</span>
```

### Toast Notifications
```html
<div class="toast-success">Success!</div>
<div class="toast-error">Error!</div>
```

### Layout
```html
<div class="page-container">
    <div class="page-header">
        <h1 class="page-title">Page Title</h1>
        <p class="page-subtitle">Subtitle</p>
    </div>
    <!-- Content -->
</div>
```

### Responsive Grids
```html
<div class="grid-responsive">...</div>   <!-- 1-2-3-4 columns -->
<div class="grid-responsive-2">...</div> <!-- 1-2 columns -->
<div class="grid-responsive-3">...</div> <!-- 1-2-3 columns -->
```

## Development Notes
- Always run `npm run css:build` after modifying `input.css` or views
- Use `npm run css:watch` during development for auto-rebuild
- The `postinstall` script auto-copies Alpine.js after `npm install`
- Font files use relative paths from the CSS file (`../fonts/kanit/`)
