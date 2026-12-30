// 左側選單的展開和收合，只有平板（≦ 1280px）用得到
const Shell = document.getElementById('Shell');
const MenuBtn = document.getElementById('MenuBtn');
const Main = document.querySelector('.Main');

function SetMenu(Open) {
    Shell.classList.toggle('NavOpen', Open);
    MenuBtn.setAttribute('aria-expanded', Open);
}

MenuBtn.addEventListener('click', () => SetMenu(!Shell.classList.contains('NavOpen')));
Main.addEventListener('click', () => SetMenu(false));
