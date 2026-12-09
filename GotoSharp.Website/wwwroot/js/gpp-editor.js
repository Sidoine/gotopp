window.gotoSharpEditor = {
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
