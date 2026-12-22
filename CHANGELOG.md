# Changelog

All notable changes to this project are listed here.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [1.0.0] - 2026-12-23

First public release. Live at https://prahelika-portfolio.onrender.com

### Added
- Shared layout with a sticky navigation bar, footer and scroll progress line.
- Skip-to-content link for keyboard users.
- Design tokens for colours, type, spacing and motion, with light and dark mode.
- Reusable button, chip, card and tag styles.
- Hero section with name, role, intro, buttons, focus switch, 3D view placeholder and stats row.
- Responsive layout for phones from 360 px wide up to large screens.
- About, skills, experience, projects, education and contact sections, all built from portfolio.json.
- Experience rows and project cards reveal their details on hover, tap or keyboard focus.
- Focus switch (Both, .NET, XR) dims the other track across the page.
- Links ending in ?focus=net or ?focus=xr open the page focused on that track.
- Sections ease into view while scrolling, and skill and project cards tilt under the mouse. Both switch off when the device asks for reduced motion.
- Interactive 3D AR view in the hero: drag to orbit, tap the floor to place anchors. Falls back to a CSS cube when WebGL isn't available.
- Copy button next to the email address.
- Page description, link-preview tags and a preview image for LinkedIn, WhatsApp and other apps.
- Site icon, robots.txt and sitemap.xml.
- Accessibility: links that open a new tab say so to screen readers, decorative symbols are hidden from them, and the skip link moves keyboard focus to the content.
- Faster first load: fonts no longer block the first paint, and Three.js is served from the site itself.
- Docker image for deployment.
- Custom "page not found" page.
- /health endpoint for uptime checks.

[Unreleased]: https://github.com/PD0704/Prahelika.Portfolio/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/PD0704/Prahelika.Portfolio/releases/tag/v1.0.0