# Prahelika.Portfolio

[![CI](https://github.com/PD0704/Prahelika.Portfolio/actions/workflows/ci.yml/badge.svg)](https://github.com/PD0704/Prahelika.Portfolio/actions/workflows/ci.yml)

My career portfolio website, built with **ASP.NET Core 10 Razor Pages**.

It presents my work as a software developer in two tracks, **.NET** and **XR**, with my experience, projects, education and contact details. Visitors can switch the page focus between the two tracks and interact with a small 3D AR-style scene.

> 🚧 Work in progress. The live link will be added here at v1.0.0.

## Tech stack

- ASP.NET Core 10, Razor Pages, C#
- xUnit for tests
- Three.js for the 3D scene
- Hosted on Render (free plan)

## Project structure

| Folder | What's in it |
|---|---|
| `Prahelika.Portfolio.Web` | The website |
| `Prahelika.Portfolio.Tests` | Unit and integration tests |
| `docs/design` | The design draft the site is built from |

## Design

The site is built from [`docs/design/portfolio-draft.html`](docs/design/portfolio-draft.html). Download it and open it in a browser to see the target design.

## Run it locally

1. Clone the repo and open `Prahelika.Portfolio.slnx` in Visual Studio.
2. Set `Prahelika.Portfolio.Web` as the startup project and press F5.

## License

MIT. See [LICENSE](LICENSE).