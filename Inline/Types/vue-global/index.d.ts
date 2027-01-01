/// <reference path="./hints.d.ts" />

// 用 Required 讓 VS 補成 setup 而不是 setup?；加上 | object 才能只填需要的選項
interface VueHint {
    /** 建立 Vue 應用程式，之後用 .mount('#App') 掛到頁面上。 */
    createApp(rootComponent: Required<import('vue').ComponentOptions> | object, rootProps?: Record<string, unknown> | null): import('vue').App<Element>;
    /** 監看資料，改變時執行 cb。 */
    watch<T>(source: import('vue').WatchSource<T>, cb: import('vue').WatchCallback<T, T>, options: Required<import('vue').WatchOptions> | object): import('vue').WatchHandle;
}

declare const Vue: VueHint & typeof import('vue');
