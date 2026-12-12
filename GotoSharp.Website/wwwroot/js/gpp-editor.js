let pendingSource = null;
let sourceSaveTimer = null;
const sourceStorageKey = "gotopp.playground.source.v1";
const guruLevelStorageKey = "gotopp.playground.guruLevel.v1";

function flushPendingSource() {
    if (pendingSource === null) return;
    try { localStorage.setItem(sourceStorageKey, pendingSource); }
    catch { /* Storage can be unavailable or full; editing should still work. */ }
    pendingSource = null;
}

window.addEventListener("pagehide", flushPendingSource);

window.gotoSharpEditor = {
    loadGuruLevel: function () {
        try {
            const value = Number.parseInt(localStorage.getItem(guruLevelStorageKey), 10);
            return Number.isInteger(value) && value >= 0 && value <= 3 ? value : null;
        }
        catch { return null; }
    },
    saveGuruLevel: function (level) {
        if (!Number.isInteger(level) || level < 0 || level > 3) return;
        try { localStorage.setItem(guruLevelStorageKey, String(level)); }
        catch { /* Storage can be unavailable; the current selection still works. */ }
    },
    loadSource: function () {
        try { return localStorage.getItem(sourceStorageKey); }
        catch { return null; }
    },
    saveSource: function (source) {
        pendingSource = source ?? "";
        clearTimeout(sourceSaveTimer);
        sourceSaveTimer = setTimeout(flushPendingSource, 150);
    },
    attach: function (editor) {
        if (!editor || editor.dataset.gppAttached) return;
        editor.dataset.gppAttached = "true";
        const overlay = editor.parentElement.querySelector(".editor-highlight");
        const lineNumbers = editor.closest(".editor-wrap").querySelector(".line-numbers");
        editor.addEventListener("scroll", () => {
            overlay.scrollTop = editor.scrollTop;
            overlay.scrollLeft = editor.scrollLeft;
            lineNumbers.style.transform = `translateY(${-editor.scrollTop}px)`;
        }, { passive: true });
    },
    insertAtCaret: function (editor, text) {
        if (!editor) return;
        const start = editor.selectionStart ?? editor.value.length;
        const end = editor.selectionEnd ?? start;
        const before = editor.value.slice(0, start);
        const wordStart = before.search(/[A-Za-zÀ-ÖØ-öø-ÿ0-9_]*$/);
        const replaceStart = wordStart < 0 ? start : wordStart;
        editor.setRangeText(text, replaceStart, end, "end");
        editor.dispatchEvent(new InputEvent("input", { bubbles: true, inputType: "insertText", data: text }));
        editor.focus();
    }
};
