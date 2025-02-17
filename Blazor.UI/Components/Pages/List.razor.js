export function postBoundsRectFromListView() {
    var message = { height: document.body.scrollHeight, width: document.body.scrollWidth };

    //debugger;

    // window.top refers to parent window which is our hosting iframe
    window.top.postMessage(message, "*");

    console.log(`postBoundsRectFromListView sent width/height:${message.width}/${message.height}`);
    return JSON.stringify(message);
}


export function showPrompt(message) {
    return prompt(message, 'Type anything here');
}