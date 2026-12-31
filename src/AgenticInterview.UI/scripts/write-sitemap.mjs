// Runs after every build: lists the prerendered pages that search engines may index in sitemap.xml.
import { readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';

const root = resolve(import.meta.dirname, '../dist/agentic-interview.ui/browser');
const attribute = (html, pattern) => html.match(pattern)?.[1];

const pages = readdirSync(root, { recursive: true })
  .filter((file) => file.endsWith('index.html'))
  .map((file) => readFileSync(join(root, file), 'utf8'))
  .map((html) => ({
    url: attribute(html, /<link rel="canonical" href="([^"]+)"/),
    robots: attribute(html, /<meta name="robots" content="([^"]+)"/),
    modified: attribute(html, /"dateModified":"([^"]+)"/),
  }))
  // Redirects have no canonical address, and tools are marked as "noindex".
  .filter(({ url, robots }) => url && !robots?.startsWith('noindex'))
  .toSorted((a, b) => a.url.localeCompare(b.url));

if (pages.length < 20) {
  throw new Error(`Only ${pages.length} pages were prerendered. Something is wrong with the build.`);
}

const entries = pages.map(
  ({ url, modified }) => `  <url><loc>${url}</loc>${modified ? `<lastmod>${modified}</lastmod>` : ''}</url>`,
);
writeFileSync(
  join(root, 'sitemap.xml'),
  `<?xml version="1.0" encoding="UTF-8"?>\n<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">\n${entries.join('\n')}\n</urlset>\n`,
);
console.log(`sitemap.xml lists ${pages.length} pages.`);
