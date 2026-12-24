// 左側選單的展開和收合
const Shell = document.getElementById('Shell');
const MenuBtn = document.getElementById('MenuBtn');
const Scrim = document.getElementById('Scrim');

function SetMenu(Open) {
    Shell.classList.toggle('NavOpen', Open);
    MenuBtn.setAttribute('aria-expanded', Open);
}

MenuBtn.addEventListener('click', () => SetMenu(!Shell.classList.contains('NavOpen')));
Scrim.addEventListener('click', () => SetMenu(false));
