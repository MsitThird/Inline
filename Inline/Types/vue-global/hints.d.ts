import '@vue/runtime-core';

declare module '@vue/runtime-core' {
    interface App<HostElement = any> {
        /** 把 Vue 掛到頁面上的元素。大小寫要和 HTML 的 id 一致。 */
        mount(rootContainer: '#App' | (string & {})): ComponentPublicInstance;
    }
}
