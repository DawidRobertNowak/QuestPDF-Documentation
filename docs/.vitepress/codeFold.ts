import type { ShikiTransformer } from 'shiki'
import type { Element, ElementContent } from 'hast'

/* `<<< @/snippets/x/y.cs{11 cs fold}`: the body of each local function in the snippet folds behind a "{ … }" pill on the
   line below its signature, as in the Getting started code. A click on the pill opens it, the arrow in the left margin opens and closes it (theme/codeFold.ts).
   A long list of sample data (`terms =` with "[" or "{" on the next line) folds in the same way.
   A method or a list with highlighted lines stays open.
   The folded lines stay in the code: Copy takes them (the pill is `vp-copy-ignore`), and so does llms.txt. */

const signature = /^\s*(?:(?:static|async|private|public)\s+)*[\w<>\[\],?]+\s+\w+\(.*\)\s*$/

const list = /^\s*[^=]+ =(?: new\[\])?\s*$/
const shortestList = 10

const textOf = (node: ElementContent): string =>
    node.type === 'text' ? node.value : node.type === 'element' ? node.children.map(textOf).join('') : ''

const indentOf = (text: string) => text.length - text.trimStart().length

const isLine = (node: ElementContent): node is Element =>
    node.type === 'element' && node.tagName === 'span' && String(node.properties.class ?? '').split(/[\s,]+/).includes('line')

const isHighlighted = (node: ElementContent) =>
    node.type === 'element' && String(node.properties.class ?? '').split(/[\s,]+/).includes('highlighted')

export const foldLocalFunctions: ShikiTransformer = {
    name: 'questpdf:fold-local-functions',
    code(code) {
        if (!/(^|\s)fold(\s|$)/.test(this.options.meta?.__raw ?? ''))
            return

        let fold = 0

        for (let i = 0; i < code.children.length; i++) {
            const line = code.children[i]

            if (!isLine(line))
                continue

            const isList = list.test(textOf(line))

            if (!isList && !signature.test(textOf(line)))
                continue

            /* the body: the next line is "{" (or "[" in a list) at the same indent, up to the closing bracket at that indent */
            const lines = code.children.map((node, at) => ({ node, at })).filter(each => each.at > i && isLine(each.node))
            const open = lines[0]

            const opening = open ? textOf(open.node).trim() : ''
            const closing = opening === '{' ? '}' : isList && opening === '[' ? ']' : undefined

            if (!open || !closing || indentOf(textOf(open.node)) !== indentOf(textOf(line)))
                continue

            const close = lines.find(each => indentOf(textOf(each.node)) === indentOf(textOf(line)) && textOf(each.node).trim().startsWith(closing))

            if (!close || (isList && close.at - open.at <= shortestList))
                continue

            /* a method with highlighted lines is what the example is about: it stays open */
            if (lines.some(each => each.at < close.at && isHighlighted(each.node)))
                continue

            /* the "{ … }" pill takes the place of the body, on a line of its own at the body's indent, so it is never
               out of view in a narrow code block; the line, with the line break before it, goes away when the body opens */
            const hidden = code.children.slice(i + 1, close.at + 1)
            const indent = ' '.repeat(indentOf(textOf(line)))

            const pillLine: Element = {
                type: 'element',
                tagName: 'span',
                properties: { class: ['code-fold-only', 'vp-copy-ignore'], 'data-fold': String(fold) },
                children: [
                    { type: 'text', value: '\n' },
                    {
                        type: 'element',
                        tagName: 'span',
                        properties: { class: 'line' },
                        children: [
                            { type: 'text', value: indent },
                            {
                                type: 'element',
                                tagName: 'button',
                                properties: { type: 'button', class: ['code-fold-pill'], 'data-fold': String(fold), 'aria-label': `Show ${hidden.filter(isLine).length} folded lines` },
                                children: [{ type: 'text', value: `${opening} … ${closing}` }]
                            }
                        ]
                    }
                ]
            }

            /* the arrow has no text (it is drawn in DocPages.css), so Copy does not take it */
            line.children.unshift({
                type: 'element',
                tagName: 'button',
                properties: { type: 'button', class: ['code-fold-arrow'], 'data-fold': String(fold), 'aria-label': isList ? 'Sample data' : 'Method body', 'aria-expanded': 'false' },
                children: []
            })

            code.children.splice(i + 1, hidden.length, pillLine, {
                type: 'element',
                tagName: 'span',
                properties: { class: ['code-fold-lines'], 'data-fold': String(fold), hidden: true },
                children: hidden
            })

            fold++
        }
    }
}
