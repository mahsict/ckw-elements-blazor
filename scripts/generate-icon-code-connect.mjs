/**
 * Generates the Code Connect batch file for all icons.
 *
 * Maps the Figma manifest to the generated Razor components without building .NET.
 *
 * Usage: pnpm figma:icons
 */
import { readFileSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import manifest from '../packages/icons/svg/manifest.json' with { type: 'json' };

const fileUrl = 'https://www.figma.com/design/wGx1Y74QZIsy40UATyN6bI/CKW-Elements';
const outFile = fileURLToPath(
  new URL('../packages/icons/code-connect/icons.figma.batch.json', import.meta.url),
);

const components = manifest.map((icon) => {
  const name =
    'Icon' +
    icon.name
      .split('-')
      .map((part) => part[0].toUpperCase() + part.slice(1))
      .join('');
  return {
    url: `${fileUrl}?node-id=${icon.figmaNodeId.replace(':', '-')}`,
    name,
    id: `icon-${icon.name}`,
    source: `src/Ckw.Elements.Blazor/Icons/Generated/${name}.razor`,
    component: name,
  };
});

const output = `${JSON.stringify({ templateFile: './icons.figma.batch.ts', components }, null, 2)}\n`;
if (process.argv.includes('--check')) {
  if (readFileSync(outFile, 'utf8') !== output)
    throw new Error('Run pnpm figma:icons to refresh the icon mappings.');
} else {
  writeFileSync(outFile, output);
}
