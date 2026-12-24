// 帶位安排的畫布：拖曳移動、按鈕縮放
const Board = document.getElementById('Board');
const Canvas = document.getElementById('Canvas');
const ZoomText = document.getElementById('ZoomText');
let Zoom = 100;

function SetZoom(NewZoom) {
    if (NewZoom < 50 || NewZoom > 200) return;

    // 縮放後，畫面中間還是停在同一個地方
    const Ratio = NewZoom / Zoom;
    const HalfWidth = Board.clientWidth / 2;
    const HalfHeight = Board.clientHeight / 2;
    const Left = (Board.scrollLeft + HalfWidth) * Ratio - HalfWidth;
    const Top = (Board.scrollTop + HalfHeight) * Ratio - HalfHeight;

    Zoom = NewZoom;
    Canvas.style.zoom = Zoom + '%';
    ZoomText.textContent = Zoom + '%';
    Board.scrollTo(Left, Top);
}

document.getElementById('ZoomOut').addEventListener('click', () => SetZoom(Zoom - 25));
document.getElementById('ZoomIn').addEventListener('click', () => SetZoom(Zoom + 25));

// 按住滑鼠左鍵拖曳，平板用手指滑動就可以，不用另外寫
Board.addEventListener('mousemove', Mouse => {
    if (Mouse.buttons !== 1) return;
    Board.scrollLeft -= Mouse.movementX;
    Board.scrollTop -= Mouse.movementY;
});
