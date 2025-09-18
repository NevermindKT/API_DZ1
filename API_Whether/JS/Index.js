< !DOCTYPE html >
    <html lang="ru">
        <head>
            <meta charset="UTF-8">
                <title>Погода</title>
        </head>
        <body>
            <h1>Поиск погоды</h1>
            <input type="text" id="cityInput" placeholder="Введите город..." />
            <button id="searchBtn">Найти</button>

            <pre id="result"></pre>

            <script>
        document.getElementById("searchBtn").addEventListener("click", async () => {
            const city = document.getElementById("cityInput").value.trim();
                const resultBox = document.getElementById("result");

                if (!city) {
                    resultBox.textContent = "Введите название города!";
                return;
            }

                try {
                const response = await fetch(`/api/weather?searchCity=${encodeURIComponent(city)}`);

                if (!response.ok) {
                    const errorText = await response.text();
                resultBox.textContent = "Ошибка: " + errorText;
                return;
                }

                const data = await response.json();
                resultBox.textContent = JSON.stringify(data, null, 2);
            } catch (err) {
                    resultBox.textContent = "Ошибка сети: " + err.message;
            }
        });
            </script>
        </body>
    </html>