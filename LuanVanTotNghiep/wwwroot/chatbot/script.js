document.addEventListener('DOMContentLoaded', () => {
    const chatbotToggler = document.querySelector('.chatbot-toggler');
    const closeBtn = document.querySelector('.close-btn');
    const chatbox = document.querySelector('.chatbox');
    const chatInput = document.querySelector('.chat-input textarea');
    const sendBtn = document.querySelector('#send-btn');

    // Hiển thị/ẩn chatbot khi nhấn nút toggler
    chatbotToggler.addEventListener('click', () => {
        document.body.classList.toggle('show-chatbot');
    });

    // Ẩn chatbot khi nhấn nút đóng
    closeBtn.addEventListener('click', () => {
        document.body.classList.remove('show-chatbot');
    });

    // Gửi tin nhắn khi nhấn nút gửi hoặc phím Enter
    sendBtn.addEventListener('click', handleChat);
    chatInput.addEventListener('keydown', (e) => {
        if (e.key === 'Enter' && !e.shiftKey && chatInput.value.trim()) {
            e.preventDefault();
            handleChat();
        }
    });

    function handleChat() {
        const message = chatInput.value.trim();
        if (!message) return;

        addMessage('outgoing', message);
        chatInput.value = '';
        showTyping(); 

        fetch('/query', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ query: message })
        })
            .then(response => response.json())
            .then(data => {
                removeTyping(); 
                if (data.error) {
                    addMessage('incoming', 'Lỗi: ' + data.error);
                } else {
                    addMessage('incoming', data.response);
                }
            })
            .catch(error => {
                removeTyping();
                addMessage('incoming', 'Lỗi: Không kết nối được với server');
            });
    }

    function addMessage(type, text) {
        const li = document.createElement('li');
        li.classList.add('chat', type);
        let content = type === 'incoming' ? '<span class="material-symbols-outlined">smart_toy</span>' : '';
        content += `<p>${text.replace(/\n/g, '<br>')}</p>`;
        li.innerHTML = content;
        chatbox.appendChild(li);
        chatbox.scrollTo(0, chatbox.scrollHeight);
    }

    // Hiển thị biểu tượng loading 3 chấm
    function showTyping() {
        const li = document.createElement('li');
        li.classList.add('chat', 'incoming');
        li.id = 'typing-indicator';
        li.innerHTML = `
            <span class="material-symbols-outlined">smart_toy</span>
            <div class="typing-indicator">
                <span>.</span><span>.</span><span>.</span>
            </div>
        `;
        chatbox.appendChild(li);
        chatbox.scrollTo(0, chatbox.scrollHeight);
    }

    // Gỡ bỏ biểu tượng loading
    function removeTyping() {
        const typingIndicator = document.getElementById('typing-indicator');
        if (typingIndicator) {
            chatbox.removeChild(typingIndicator);
        }
    }
});
