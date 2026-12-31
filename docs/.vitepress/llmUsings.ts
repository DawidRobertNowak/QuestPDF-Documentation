import {existsSync, readdirSync, readFileSync, writeFileSync} from 'node:fs'
import {join} from 'node:path'

/*
 * Code examples omit their using directives. An IDE suggests them to a person, an AI agent has to guess.
 * This adds them to the Markdown version of each page and to llms-full.txt. The website itself does not change.
 */

const commonUsings = [
    'using QuestPDF.Fluent; // Document, layout and text methods',
    'using QuestPDF.Helpers; // Colors, PageSizes, Placeholders',
    'using QuestPDF.Infrastructure; // IContainer, IDocument, Color, TextStyle, LicenseType',
];

/* added only to pages that use one of these types: in code, or in the text for `anywhere` */
const rareUsings = [
    { types: /\bFontManager\b/, using: 'using QuestPDF.Drawing; // FontManager' },
    { types: /\b(DynamicContext|GenerateDynamicImageDelegatePayload)\b/, using: 'using QuestPDF.Elements; // DynamicContext, GenerateDynamicImageDelegatePayload' },
    { types: /\bShowInCompanion/, anywhere: true, using: 'using QuestPDF.Companion; // ShowInCompanion' },
    { types: /\bDocument(Compose|Drawing|Layout|Operation)Exception\b/, anywhere: true, using: 'using QuestPDF.Drawing.Exceptions; // DocumentLayoutException, DocumentDrawingException' },
    { types: /\bSK(Canvas|Bitmap|Paint|Color)\b/, using: 'using SkiaSharp; // SKCanvas, SKBitmap, SKPaint, from the SkiaSharp NuGet package' },
];

const csharpBlock = /^ *```(?:cs|csharp)\b.*\n[\s\S]*?^ *```/gm;

function getNote(usings: string[]) {
    return `The C# examples need these directives, even when they do not show them:\n\n\`\`\`csharp\n${usings.join('\n')}\n\`\`\``;
}

export function addUsingsForLlms(outDir: string) {
    const pages = readdirSync(outDir, { recursive: true, encoding: 'utf-8' }).filter(x => x.endsWith('.md'));
    let updated = 0;

    for (const page of pages) {
        const path = join(outDir, page);
        const content = readFileSync(path, 'utf-8');
        const code = content.match(csharpBlock)?.join('\n');

        if (!code)
            continue;

        const usings = [...commonUsings, ...rareUsings.filter(x => x.types.test(x.anywhere ? content : code)).map(x => x.using)];
        const result = content.replace(/^# .+$/m, heading => `${heading}\n\n${getNote(usings)}`);

        if (result === content)
            throw new Error(`Cannot add using directives to ${page}: the page has no title.`);

        writeFileSync(path, result);
        updated++;
    }

    if (updated === 0)
        throw new Error('Cannot add using directives: no Markdown pages with C# code found.');

    const fullPath = join(outDir, 'llms-full.txt');

    if (existsSync(fullPath))
        writeFileSync(fullPath, `${getNote([...commonUsings, ...rareUsings.map(x => x.using)])}\n\n${readFileSync(fullPath, 'utf-8')}`);
}
