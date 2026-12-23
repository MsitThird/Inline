// 手機版左側選單的開關
const shell = document.getElementById('shell');
const menuBtn = document.getElementById('menuBtn');
const scrim = document.getElementById('scrim');

function setMenu(open) {
    shell.classList.toggle('navOpen', open);
    menuBtn.setAttribute('aria-expanded', open);
}

menuBtn.addEventListener('click', () => setMenu(true));
scrim.addEventListener('click', () => setMenu(false));
