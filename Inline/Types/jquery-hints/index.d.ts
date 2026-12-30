/// <reference types="jquery" />

/** 常用事件，其他事件名稱照樣可以自己輸入 */
type EventHint = 'click' | 'dblclick' | 'change' | 'input' | 'submit' | 'focus' | 'blur' | 'keydown' | 'keyup' | 'mouseenter' | 'mouseleave' | 'scroll' | 'resize';

interface JQuery<TElement = HTMLElement> {
    /** 綁定事件。 */
    on<TType extends EventHint>(events: TType, handler: JQuery.TypeEventHandler<TElement, undefined, TElement, TElement, TType> | false): this;
    /** 綁定事件，selector 是之後才加進來的子元素也適用的選擇器。 */
    on<TType extends EventHint>(events: TType, selector: JQuery.Selector, handler: JQuery.TypeEventHandler<TElement, undefined, any, any, TType> | false): this;
}

// 用 Required 讓 VS 補成 url 而不是 url?；加上 | object 才能只填需要的選項
interface AjaxHint {
    type: 'GET' | 'POST' | 'PUT' | 'PATCH' | 'DELETE' | (string & {});
    method: 'GET' | 'POST' | 'PUT' | 'PATCH' | 'DELETE' | (string & {});
    dataType: 'json' | 'html' | 'text' | 'xml' | 'script' | (string & {});
    /** 請求成功時執行，data 是伺服器回傳的資料。 */
    success(data: any, textStatus: JQuery.Ajax.SuccessTextStatus, jqXHR: JQuery.jqXHR): void;
    /** 請求失敗時執行，原因可看 jqXHR.status 和 jqXHR.responseText。 */
    error(jqXHR: JQuery.jqXHR, textStatus: JQuery.Ajax.ErrorTextStatus, errorThrown: string): void;
    /** 不論成功或失敗，結束時都會執行。 */
    complete(jqXHR: JQuery.jqXHR, textStatus: JQuery.Ajax.TextStatus): void;
    /** 送出前執行，回傳 false 會取消請求。 */
    beforeSend(jqXHR: JQuery.jqXHR, settings: JQuery.AjaxSettings): void | false;
}

interface JQueryStatic {
    /** 發送 Ajax 請求。 */
    ajax<TContext = any>(settings: (Required<Omit<JQuery.AjaxSettings<TContext>, keyof AjaxHint>> & AjaxHint) | object): JQuery.jqXHR;
}
