// 手機版左側選單的開關
const Shell = document.getElementById('Shell');
const MenuBtn = document.getElementById('MenuBtn');
const Scrim = document.getElementById('Scrim');

function SetMenu(Open) {
    Shell.classList.toggle('NavOpen', Open);
    MenuBtn.setAttribute('aria-expanded', Open);
}

MenuBtn.addEventListener('click', () => SetMenu(true));
Scrim.addEventListener('click', () => SetMenu(false));
