// Recomendaciones de la barra de búsqueda: mientras se escribe, consulta al servidor
// (Catalogo/Sugerencias) y muestra una lista desplegable. Se puede navegar con las
// flechas, elegir con Enter o con el clic, y cerrar con Escape.
(function () {
    var entrada = document.getElementById('gg-busqueda');
    var lista = document.getElementById('gg-sugerencias');
    if (!entrada || !lista) { return; }

    var url = entrada.getAttribute('data-url');
    var temporizador = null;
    var consultaActual = '';
    var activo = -1;

    function cerrar() {
        lista.hidden = true;
        lista.innerHTML = '';
        activo = -1;
    }

    function marcarActivo(indice) {
        var items = lista.querySelectorAll('li');
        for (var i = 0; i < items.length; i++) {
            items[i].classList.toggle('activo', i === indice);
        }
        activo = indice;
    }

    function pintar(sugerencias, consulta) {
        lista.innerHTML = '';
        activo = -1;

        if (!sugerencias.length) { lista.hidden = true; return; }

        sugerencias.forEach(function (s) {
            var li = document.createElement('li');
            li.setAttribute('data-url', s.url);

            var texto = document.createElement('span');
            texto.className = 'gg-sug-texto';
            texto.textContent = s.texto;           // textContent: nunca se interpreta como HTML

            var detalle = document.createElement('small');
            detalle.className = 'gg-sug-detalle';
            detalle.textContent = s.detalle;

            li.appendChild(texto);
            li.appendChild(detalle);
            li.addEventListener('mousedown', function (e) {   // mousedown: se ejecuta antes de que el campo pierda el foco
                e.preventDefault();
                window.location.href = s.url;
            });
            lista.appendChild(li);
        });

        // Última fila: buscar exactamente lo escrito
        var buscar = document.createElement('li');
        buscar.className = 'gg-sug-buscar';
        buscar.textContent = 'Buscar "' + consulta + '"';
        buscar.addEventListener('mousedown', function (e) {
            e.preventDefault();
            entrada.form.submit();
        });
        lista.appendChild(buscar);

        lista.hidden = false;
    }

    entrada.addEventListener('input', function () {
        clearTimeout(temporizador);
        var consulta = entrada.value.trim();
        consultaActual = consulta;

        if (consulta.length < 2) { cerrar(); return; }

        // Espera 200 ms sin teclear antes de preguntar (evita una consulta por cada letra)
        temporizador = setTimeout(function () {
            fetch(url + '?q=' + encodeURIComponent(consulta))
                .then(function (r) { return r.json(); })
                .then(function (datos) {
                    if (consulta !== consultaActual) { return; }   // llegó tarde: ya se escribió otra cosa
                    pintar(datos, consulta);
                })
                .catch(cerrar);
        }, 200);
    });

    entrada.addEventListener('keydown', function (e) {
        var items = lista.querySelectorAll('li');
        if (lista.hidden || !items.length) { return; }

        if (e.key === 'ArrowDown') {
            e.preventDefault();
            marcarActivo((activo + 1) % items.length);
        } else if (e.key === 'ArrowUp') {
            e.preventDefault();
            marcarActivo((activo - 1 + items.length) % items.length);
        } else if (e.key === 'Enter' && activo >= 0) {
            var destino = items[activo].getAttribute('data-url');
            if (destino) {
                e.preventDefault();
                window.location.href = destino;
            }
        } else if (e.key === 'Escape') {
            cerrar();
        }
    });

    entrada.addEventListener('blur', cerrar);
})();
