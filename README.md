# Art portfolio: Blazor WebAssembly on GitHub Pages

A static portfolio site written in C# with Blazor WebAssembly. No server, no custom domain.

- Gallery with Paintings / Drawings filter
- Full-screen viewer: swipe left/right to change piece, pinch or scroll to zoom, double-tap to zoom, drag to pan, swipe down to close
- Keyboard: ← → to browse, + − 0 to zoom, Esc to close
- Deploys itself to GitHub Pages on every push

## 1. Make it yours (5 minutes)

Everything you'd want to change lives in two JSON files:

| File | What it controls |
|---|---|
| `wwwroot/data/site.json` | Your name, tagline, About text, email, Instagram |
| `wwwroot/data/artworks.json` | Every piece: title, medium, category, alt text, order |

**Check `artworks.json` first.** I guessed titles and mediums from the photos. Fix any that are wrong.

To add a piece: put a full-size JPG (about 1800 px on the long edge) in `wwwroot/images/full/` and a smaller one (about 640 px wide) in `wwwroot/images/thumbs/`, both named `<id>.jpg`, then add an entry to `artworks.json` with the same `id` and the image's real `width` and `height`. The order in the file is the order on the site. Set `"featured": true` on the piece you want in the hero.

## 2. Run it locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download), then:

```
dotnet run
```

Open the address it prints.

## 3. Put it online (free)

1. Create a new GitHub repository (any name).
2. Push this folder to it (`main` branch).
3. In the repo: **Settings → Pages → Build and deployment → Source: GitHub Actions**.
4. Watch the **Actions** tab. When the run goes green, your site is at:
   - `https://<your-username>.github.io/<repo-name>/`
   - or just `https://<your-username>.github.io/` if you name the repo `<your-username>.github.io`

The workflow in `.github/workflows/deploy.yml` fixes the base path for you.

## Project layout

```
Program.cs                 app startup
App.razor                  router
Layout/MainLayout.razor    header, footer
Pages/Home.razor           hero, filters, grid
Pages/About.razor
Pages/Contact.razor
Components/Lightbox.razor  swipe / pinch / zoom viewer, all in C#
Services/ContentService.cs loads the JSON
wwwroot/js/portfolio.js    two tiny helpers (viewport size, scroll lock)
wwwroot/css/app.css        palette and styles
```

## Colors

Pulled from your work: ink `#18242E`, wall `#E9EEF0`, cobalt `#2B55A5`, parakeet `#EDB821`. They're variables at the top of `wwwroot/css/app.css`.

## If something looks off

- **Blank page, or console error about `blazor.webassembly.js`:** your SDK's template may use a different script line. Create a throwaway project with `dotnet new blazorwasm`, and copy the `<script src="_framework/...">` line (and the `importmap` line if present) from its `index.html`.
- **Images missing after deploy:** the base path wasn't rewritten. Check the workflow's "Prepare for GitHub Pages" step.
- **Refreshing `/about` gives a 404 page:** the workflow copies `index.html` to `404.html` to prevent this. Make sure that step ran.
