quickMenu.defineComponent('ChatBoxHistory.chat-message', {
    template: `
        <div>
            <div class="chatbox-history-message" data-part="message">
                <div class="chatbox-history-message-top">
                    <div class="chatbox-history-message-name" data-part="name"></div>
                    <div class="chatbox-history-message-details">
                        <div data-part="time"></div>
                        <div class="chatbox-history-message-distance" data-part="distance"></div>
                    </div>
                </div>
                <div class="chatbox-history-message-text" data-part="text"></div>
            </div>
        </div>`,

    update(element, state, component) {
        const parts = component.parts;
        quickMenu.setText(parts.name, state.name);
        quickMenu.setText(parts.time, state.time);
        quickMenu.setText(parts.distance, state.distance.toFixed(1) + ' m');
        quickMenu.setShown(parts.distance, state.distance >= 0);
        quickMenu.setText(parts.text, state.text);
        parts.name.style.color = state.colour;
        parts.message.style.borderLeftColor = state.colour;
    }
});
