$(function () {
    // Variables globales
    let detalles = [];

    // Inicializar fecha y número de factura
    $('#fechaFactura').val(new Date().toISOString().slice(0, 10));
    $('#numeroFactura').val('FAC-' + String(Math.floor(Math.random() * 900000 + 100000)));

    // Mostrar u ocultar campos según naturaleza
    $('#naturaleza').change(function () {
        if (this.value === '-') {
            $('#precioVentaContainer, #totalVentaContainer').show();
        } else {
            $('#precioVentaContainer, #totalVentaContainer').hide();
            $('#precioVenta, #totalVenta').val(0);
        }
        recalcularLinea();
    });

    // Recalcular totales de la línea actual
    $('#unidades, #costos, #precioVenta').on('input', recalcularLinea);
    function recalcularLinea() {
        const uni = parseFloat($('#unidades').val()) || 0;
        const costo = parseFloat($('#costos').val()) || 0;
        const precio = parseFloat($('#precioVenta').val()) || 0;
        $('#totalCosto').val((uni * costo).toFixed(2));
        $('#totalVenta').val((uni * precio).toFixed(2));
    }

    // Modal de búsqueda de NIT
    $('#btnBuscarNIT').click(() => {
        $('#modalNIT').modal('show');
        cargarNITs('');
    });
    $('#filtroNIT').on('input', () => cargarNITs($('#filtroNIT').val()));
    function cargarNITs(filtro) {
        $.getJSON('/Facturas/BuscarClientes', { filtro }, data => {
            const rows = data.map(c => `
                <tr>
                  <td>${c.nitDocumento}</td>
                  <td>${c.nitNombre}</td>
                  <td>
                    <button class="btn btn-sm btn-primary btn-select-nit"
                            data-id="${c.nitId}"
                            data-doc="${c.nitDocumento}"
                            data-nom="${c.nitNombre}"
                            data-cupo="${c.nitCupo}"
                            data-plazo="${c.nitPlazo}">
                      Seleccionar
                    </button>
                  </td>
                </tr>`).join('');
            $('#nitsList').html(rows);
        });
    }
    // Seleccionar NIT
    $(document).on('click', '.btn-select-nit', function () {
        const btn = $(this);
        $('#nitCliente').val(btn.data('doc'));
        $('#nombreCliente').val(btn.data('nom'));
        $('#cupoCliente').val(btn.data('cupo'));
        $('#plazoCliente').val(btn.data('plazo'));
        const hoy = new Date($('#fechaFactura').val());
        hoy.setDate(hoy.getDate() + parseInt(btn.data('plazo')));
        $('#fechaVencimiento').val(hoy.toISOString().slice(0, 10));
        $('#modalNIT').modal('hide');
    });

    // Modal de búsqueda de Artículos
    $('#btnBuscarArticulo').click(() => {
        $('#modalArticulos').modal('show');
        cargarArticulos('');
    });
    $('#filtroArticulos').on('input', () => cargarArticulos($('#filtroArticulos').val()));
    function cargarArticulos(filtro) {
        $.getJSON('/Facturas/BuscarArticulos', { filtro }, data => {
            const rows = data.map(a => `
                <tr>
                  <td>${a.arti_Codigo}</td>
                  <td>${a.art_Nombre}</td>
                  <td>${a.art_Laboratorio}</td>
                  <td>${a.arti_Saldo}</td>
                  <td>${a.arti_Costos}</td>
                  <td>${a.arti_PrecioVenta}</td>
                  <td>
                    <button class="btn btn-sm btn-success btn-select-art"
                            data-cod="${a.arti_Codigo}"
                            data-nom="${a.art_Nombre}"
                            data-lab="${a.art_Laboratorio}"
                            data-sal="${a.arti_Saldo}"
                            data-cos="${a.arti_Costos}"
                            data-pre="${a.arti_PrecioVenta}">
                      Seleccionar
                    </button>
                  </td>
                </tr>`).join('');
            $('#articulosList').html(rows);
        });
    }
    // Seleccionar Artículo
    $(document).on('click', '.btn-select-art', function () {
        const btn = $(this);
        $('#codigoArticulo').val(btn.data('cod'));
        $('#nombreArticulo').val(btn.data('nom'));
        $('#laboratorio').val(btn.data('lab'));
        $('#saldoArticulo').val(btn.data('sal'));
        $('#costos').val(btn.data('cos'));
        $('#precioVenta').val(btn.data('pre'));
        $('#modalArticulos').modal('hide');
        recalcularLinea();
    });

    // Agregar detalle a la grilla
    $('#btnAgregar').click(() => {
        const nat = $('#naturaleza').val();
        const uni = parseFloat($('#unidades').val()) || 0;
        const sal = parseFloat($('#saldoArticulo').val()) || 0;
        const cos = parseFloat($('#costos').val()) || 0;
        const pre = parseFloat($('#precioVenta').val()) || 0;
        let errores = [];
        if (uni <= 0) errores.push('Unidades debe ser > 0');
        if (nat === '-' && uni > sal) errores.push('Supera stock');
        if (nat === '-' && pre < cos) errores.push('Precio < costo');
        if (errores.length) {
            alert(errores.join('\n'));
            return;
        }
        detalles.push({
            codigo: $('#codigoArticulo').val(),
            nombre: $('#nombreArticulo').val(),
            naturaleza: nat,
            unidades: uni,
            costo: cos,
            precio: nat === '-' ? pre : 0,
            totalCosto: uni * cos,
            totalVenta: nat === '-' ? uni * pre : 0
        });
        renderizarTabla();
        limpiarLinea();
    });

    // Renderizar tabla de detalles
    function renderizarTabla() {
        let html = '';
        let totC = 0, totV = 0;
        detalles.forEach((d, i) => {
            html += `<tr>
                <td>${d.codigo}</td>
                <td>${d.nombre}</td>
                <td>${d.naturaleza}</td>
                <td>${d.unidades}</td>
                <td>${d.costo.toFixed(2)}</td>
                <td>${d.precio.toFixed(2)}</td>
                <td>${d.totalCosto.toFixed(2)}</td>
                <td>${d.totalVenta.toFixed(2)}</td>
                <td><button class="btn btn-sm btn-danger" data-index="${i}">X</button></td>
            </tr>`;
            totC += d.totalCosto;
            totV += d.totalVenta;
        });
        $('#detallesBody').html(html);
        $('#totalCostosGeneral').text('$' + totC.toFixed(2));
        $('#totalVentasGeneral').text('$' + totV.toFixed(2));
    }
    // Eliminar línea
    $(document).on('click', '#tablaDetalles button', function () {
        detalles.splice(parseInt($(this).data('index')), 1);
        renderizarTabla();
    });
    // Limpiar inputs de la línea
    function limpiarLinea() {
        $('#codigoArticulo,#nombreArticulo,#laboratorio,#naturaleza,#unidades,#totalCosto,#totalVenta').val('');
        $('#saldoArticulo,#costos,#precioVenta').val('');
        $('#naturaleza').val('');
        $('#precioVentaContainer, #totalVentaContainer').hide();
    }

    // Guardar factura
    $('#btnGuardar').click(() => {
        if (detalles.length < 3) {
            alert('Debe agregar al menos 3 líneas');
            return;
        }
        const payload = {
            NumeroFactura: $('#numeroFactura').val(),
            Fecha: $('#fechaFactura').val(),
            NitDocumento: $('#nitCliente').val(),
            Detalles: detalles
        };
        $.ajax({
            url: '/Facturas/GuardarFactura',
            method: 'post',
            contentType: 'application/json',
            data: JSON.stringify(payload),
            success: resp => {
                if (resp.success) {
                    alert(resp.message);
                    location.reload();
                } else {
                    alert(resp.message);
                }
            }
        });
    });
});
