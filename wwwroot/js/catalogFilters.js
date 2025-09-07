function debounce(func, delay) {
    var timeoutId;
    return function () {
        clearTimeout(timeoutId);
        timeoutId = setTimeout(function () {
            func.apply(null, arguments);
        }, delay);
    };
}

function doFiltersAjax() {
    var form = document.getElementById("filtersForm");
    if (!form) {
        console.error("Форма с id 'filtersForm' не найдена.");
        return;
    }
    var urlQuery = new URLSearchParams(new FormData(form)).toString();
    var url = form.action + "?" + urlQuery + "&partial=true";
    console.log("URL запроса:", url);
    fetch(url, { headers: { "X-Requested-With": "XMLHttpRequest" } })
        .then(function (response) {
            console.log("Ответ сервера:", response.status, response.statusText);
            return response.text();
        })
        .then(function (html) {
            console.log("Полученный HTML (первые 150 символов):", html.substring(0, 150) + "...");
            var filmGrid = document.getElementById("filmGrid");
            if (!filmGrid) {
                console.error("Элемент с id 'filmGrid' не найден.");
                return;
            }
            filmGrid.style.transition = "opacity 0.2s";
            filmGrid.style.opacity = "0";
            setTimeout(function () {
                filmGrid.innerHTML = html;
                filmGrid.style.opacity = "1";
                console.log("filmGrid обновлён.");
            }, 200);
        })
        .catch(function (err) {
            console.error("Ошибка получения фильмов:", err);
        });
}

document.addEventListener("DOMContentLoaded", function () {
    console.log("DOM загружен. Инициализация объединённого скрипта.");

    var form = document.getElementById("filtersForm");
    if (form) {
        form.addEventListener("submit", function (e) {
            e.preventDefault();
            console.log("Форма отправлена.");
            doFiltersAjax();
        });
    } else {
        console.error("Форма 'filtersForm' не найдена!");
    }

    var customSelects = document.querySelectorAll(".custom-filters select");
    customSelects.forEach(function (select) {
        select.addEventListener("change", function () {
            this.style.background = this.value
                ? "linear-gradient(145deg, #34046c, #2a0357)"
                : "linear-gradient(145deg, #1a1a1a, #2d2d2d)";
        });
    });

    var releaseYearElem = document.getElementById("release-year");
    if (releaseYearElem) {
        releaseYearElem.addEventListener("change", function () {
            console.log("Год выпуска изменён:", this.value);
            doFiltersAjax();
        });
    } else {
        console.warn("Элемент 'release-year' не найден.");
    }

    var ratingElem = document.getElementById("rating");
    if (ratingElem) {
        ratingElem.addEventListener("change", function () {
            console.log("Рейтинг изменён:", this.value);
            doFiltersAjax();
        });
    } else {
        console.warn("Элемент 'rating' не найден.");
    }

    var searchInput = document.querySelector(".search-input");
    if (searchInput) {
        searchInput.addEventListener("input", debounce(function () {
            console.log("Поисковый ввод:", this.value);
            doFiltersAjax();
        }, 300));
    } else {
        console.warn("Элемент 'search-input' не найден.");
    }

    var filterBar = document.querySelector(".filter-bar");
    if (!filterBar) {
        console.error("Контейнер с классом 'filter-bar' не найден.");
        return;
    }

    filterBar.addEventListener("click", function (e) {
        console.log("Событие click от элемента:", e.target);
        var btn = e.target.closest(".genre-btn");
        if (!btn) {
            console.log("Клик произошёл вне жанровой кнопки.");
            return;
        }

        var value = btn.getAttribute("data-value");
        console.log("Делегированный клик. Нажата кнопка с data-value:", value);

        if (value === "") {
            Array.from(filterBar.querySelectorAll(".genre-btn")).forEach(function (b) {
                b.classList.remove("active");
                console.log("Снято active с кнопки, data-value:", b.getAttribute("data-value"));
            });
            btn.classList.add("active");
            console.log("Установлено active для 'Все категории'.");
        } else {
            var allBtn = filterBar.querySelector(".genre-btn[data-value='']");
            if (allBtn) {
                allBtn.classList.remove("active");
                console.log("Снято active с кнопки 'Все категории'.");
            }
            if (btn.classList.contains("active")) {
                btn.classList.remove("active");
                console.log("active снято с кнопки с data-value:", value);
            } else {
                btn.classList.add("active");
                console.log("active добавлено к кнопке с data-value:", value);
            }
        }

        var selectedGenres = Array.from(filterBar.querySelectorAll(".genre-btn"))
            .filter(function (b) {
                return b.getAttribute("data-value") !== "" && b.classList.contains("active");
            })
            .map(function (b) {
                return b.getAttribute("data-value");
            });
        console.log("Выбранные жанры:", selectedGenres.join(", "));

        var genresHidden = document.getElementById("genresHidden");
        if (genresHidden) {
            genresHidden.value = selectedGenres.join(",");
            console.log("Обновлено значение genresHidden:", genresHidden.value);
        } else {
            console.error("Элемент 'genresHidden' не найден.");
        }

        doFiltersAjax();
    });
});
