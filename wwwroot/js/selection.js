document.addEventListener('DOMContentLoaded', function () {
    const createBtn = document.getElementById('createSelectionBtn');
    const newSelectionInput = document.getElementById('newSelectionName');
    const selectionListContainer = document.getElementById('selectionList');

    // Получаем антифрогери токен из скрытого поля, вставленного в форму
    const tokenInput = document.querySelector('.create-selection input[name="__RequestVerificationToken"]');
    const requestVerificationToken = tokenInput ? tokenInput.value : '';

    createBtn.addEventListener('click', function () {
        const name = newSelectionInput.value.trim();
        if (!name) {
            alert('Введите название новой подборки');
            return;
        }
        createBtn.disabled = true;

        // Формируем данные в виде URL-encoded параметров
        const params = new URLSearchParams();
        params.append('name', name);

        fetch('/Profile/CreateSelection', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'RequestVerificationToken': requestVerificationToken
            },
            body: params.toString()
        })
            .then(response => {
                if (response.ok)
                    return response.json();
                throw new Error('Ошибка создания подборки');
            })
            .then(data => {
                /*
                  Ожидается, что сервер вернёт JSON вида:
                  { id: <новый идентификатор>, name: "<название подборки>" }
                */
                // Создаем новый элемент подборки и добавляем его в начало списка
                const newDiv = document.createElement('div');
                newDiv.classList.add('selection-item');
                newDiv.setAttribute('data-selection-id', data.id);
                newDiv.innerHTML = `
                <h3>${data.name}</h3>
                <p class="empty-selection">Подборка пуста.</p>
                <div class="selection-actions">
                    <button class="delete-selection-btn" data-selection-id="${data.id}">Удалить подборку</button>
                </div>
            `;
                selectionListContainer.prepend(newDiv);
                newSelectionInput.value = '';
            })
            .catch(err => {
                console.error(err);
                alert('Ошибка при создании подборки.');
            })
            .finally(() => {
                createBtn.disabled = false;
            });
    });

    // Делегируем событие для кнопок удаления
    selectionListContainer.addEventListener('click', function (e) {
        if (e.target && e.target.classList.contains('delete-selection-btn')) {
            if (confirm('Удалить подборку?')) {
                const selectionId = e.target.getAttribute('data-selection-id');
                const params = new URLSearchParams();
                params.append('id', selectionId);
                fetch('/Profile/DeleteSelection', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/x-www-form-urlencoded',
                        'RequestVerificationToken': requestVerificationToken
                    },
                    body: params.toString()
                })
                    .then(response => {
                        if (response.ok) {
                            // Удаляем элемент из DOM
                            const selectionItem = e.target.closest('.selection-item');
                            if (selectionItem) {
                                selectionItem.remove();
                            }
                        } else {
                            throw new Error('Ошибка удаления подборки');
                        }
                    })
                    .catch(err => {
                        console.error(err);
                        alert('Ошибка при удалении подборки');
                    });
            }
        }
    });
});
