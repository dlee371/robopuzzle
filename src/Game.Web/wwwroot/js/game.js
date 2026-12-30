// Keeps one row of the command list visible. Only the list scrolls, never the page.
// Blazor has no way to scroll an element, so this has to be JavaScript.
export function revealRow(list, index) {
    const row = list?.children[index];
    if (!row) return;
    const above = row.offsetTop - list.scrollTop;
    const below = above + row.offsetHeight - list.clientHeight;
    if (above < 0) list.scrollTop += above;
    else if (below > 0) list.scrollTop += below;
}
