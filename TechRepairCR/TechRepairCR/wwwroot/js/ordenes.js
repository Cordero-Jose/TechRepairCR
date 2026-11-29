$(function () {
    'use strict';

    var apiUrl = '/api/ordenes';
    var ordenes = [];
    var ordenEditandoId = null;
    var ordenEliminandoId = null;

    var modalEditar = bootstrap.Modal.getOrCreateInstance($('#orden-editar-modal')[0]);
    var modalEliminar = bootstrap.Modal.getOrCreateInstance($('#orden-eliminar-modal')[0]);

    var estados = {
        Pendiente: { texto: 'Pendiente', badge: 'bg-secondary' },
        EnReparacion: { texto: 'En reparación', badge: 'bg-warning text-dark' },
        Reparado: { texto: 'Reparado', badge: 'bg-info text-dark' },
        Entregado: { texto: 'Entregado', badge: 'bg-success' }
    };

    var formatoMoneda = new Intl.NumberFormat('es-CR', { style: 'currency', currency: 'CRC', minimumFractionDigits: 0, maximumFractionDigits: 2 });

    function mostrarAlerta(tipo, mensaje) {
        var $alerta = $('<div class="alert alert-dismissible fade show" role="alert"></div>')
            .addClass('alert-' + tipo)
            .text(mensaje)
            .append('<button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Cerrar"></button>');
        $('#ordenes-alertas').empty().append($alerta);
    }

    function mensajeDeError(xhr) {
        switch (xhr.status) {
            case 401: return 'Su sesión expiró. Inicie sesión nuevamente.';
            case 403: return 'No tiene permisos para realizar esta acción.';
            case 404: return 'La orden no existe o ya fue eliminada.';
            case 409: return (xhr.responseJSON && xhr.responseJSON.detail) || 'La operación no se puede realizar en el estado actual de la orden.';
            case 400: return (xhr.responseJSON && xhr.responseJSON.detail) || 'Los datos enviados no son válidos.';
            default: return 'Ocurrió un error inesperado. Intente nuevamente más tarde.';
        }
    }

    function actualizarContadores() {
        $.each(estados, function (clave) {
            var total = ordenes.filter(function (o) { return o.estado === clave; }).length;
            $('#contador-' + clave).text(total);
        });
    }

    function renderTabla() {
        var filtro = $('#filtro-estado').val();
        var visibles = filtro ? ordenes.filter(function (o) { return o.estado === filtro; }) : ordenes;
        var $tbody = $('#ordenes-tbody').empty();

        if (visibles.length === 0) {
            $tbody.append('<tr><td colspan="5" class="text-center text-muted">No hay órdenes para mostrar.</td></tr>');
            return;
        }

        $.each(visibles, function (_, orden) {
            var info = estados[orden.estado] || { texto: orden.estado, badge: 'bg-secondary' };
            var $fila = $('<tr></tr>');

            $fila.append($('<td></td>').text(orden.equipo));
            $fila.append($('<td></td>').text(orden.clienteNombre || ''));
            $fila.append($('<td></td>').text(formatoMoneda.format(orden.costoEstimado)));
            $fila.append($('<td></td>').append($('<span class="badge"></span>').addClass(info.badge).text(info.texto)));

            var $accion = $('<td class="text-end"></td>');
            var $botones = $('<div class="d-inline-flex gap-1"></div>');
            if (orden.estado !== 'Entregado') {
                $botones.append(
                    $('<button type="button" class="btn btn-sm btn-outline-primary btn-avanzar">Avanzar estado</button>')
                        .attr('data-id', orden.id)
                );
            }
            $botones.append(
                $('<button type="button" class="btn btn-sm btn-quiet btn-editar">Editar</button>')
                    .attr('data-id', orden.id)
            );
            if (orden.estado === 'Pendiente') {
                $botones.append(
                    $('<button type="button" class="btn btn-sm btn-quiet-danger btn-eliminar">Eliminar</button>')
                        .attr('data-id', orden.id)
                );
            }
            $accion.append($botones);
            $fila.append($accion);
            $tbody.append($fila);
        });
    }

    function cargarOrdenes() {
        return $.ajax({ url: apiUrl, method: 'GET', dataType: 'json' })
            .done(function (data) {
                ordenes = data;
                actualizarContadores();
                renderTabla();
            })
            .fail(function (xhr) {
                $('#ordenes-tbody').html('<tr><td colspan="5" class="text-center text-muted">No se pudieron cargar las órdenes.</td></tr>');
                mostrarAlerta('danger', mensajeDeError(xhr));
            });
    }

    $('#filtro-estado').on('change', renderTabla);

    $('#ordenes-tbody').on('click', '.btn-avanzar', function () {
        var $boton = $(this).prop('disabled', true);
        var id = $boton.data('id');

        $.ajax({ url: apiUrl + '/' + encodeURIComponent(id) + '/estado', method: 'PUT', dataType: 'json' })
            .done(function () {
                mostrarAlerta('success', 'El estado de la orden se actualizó correctamente.');
                cargarOrdenes();
            })
            .fail(function (xhr) {
                $boton.prop('disabled', false);
                mostrarAlerta('danger', mensajeDeError(xhr));
                cargarOrdenes();
            });
    });

    function buscarOrden(id) {
        return ordenes.filter(function (o) { return o.id === id; })[0];
    }

    $('#ordenes-tbody').on('click', '.btn-editar', function () {
        var orden = buscarOrden(Number($(this).data('id')));
        if (!orden) { return; }

        ordenEditandoId = orden.id;
        $('#editar-alertas').empty();
        $('#editar-cliente').text(orden.clienteNombre || '');
        $('#editar-tipo').text(orden.tipoServicioNombre || '');
        $('#editar-equipo').val(orden.equipo);
        $('#editar-descripcion').val(orden.descripcionProblema);
        $('#editar-costo').val(orden.costoEstimado);
        modalEditar.show();
    });

    $('#form-editar-orden').on('submit', function (e) {
        e.preventDefault();
        if (!this.reportValidity()) { return; }

        var orden = buscarOrden(ordenEditandoId);
        if (!orden) { return; }

        var datos = {
            clienteId: orden.clienteId,
            tipoServicioId: orden.tipoServicioId,
            equipo: $('#editar-equipo').val().trim(),
            descripcionProblema: $('#editar-descripcion').val().trim(),
            costoEstimado: parseFloat($('#editar-costo').val())
        };

        var $guardar = $('#editar-guardar').prop('disabled', true);

        $.ajax({
            url: apiUrl + '/' + encodeURIComponent(ordenEditandoId),
            method: 'PUT',
            contentType: 'application/json',
            data: JSON.stringify(datos),
            dataType: 'json'
        })
            .done(function () {
                modalEditar.hide();
                mostrarAlerta('success', 'La orden se actualizó correctamente.');
                cargarOrdenes();
            })
            .fail(function (xhr) {
                $('#editar-alertas').empty().append(
                    $('<div class="alert alert-danger" role="alert"></div>').text(mensajeDeError(xhr))
                );
            })
            .always(function () {
                $guardar.prop('disabled', false);
            });
    });

    $('#ordenes-tbody').on('click', '.btn-eliminar', function () {
        var orden = buscarOrden(Number($(this).data('id')));
        if (!orden) { return; }

        ordenEliminandoId = orden.id;
        $('#eliminar-equipo').text(orden.equipo);
        modalEliminar.show();
    });

    $('#eliminar-confirmar').on('click', function () {
        var $confirmar = $(this).prop('disabled', true);

        $.ajax({ url: apiUrl + '/' + encodeURIComponent(ordenEliminandoId), method: 'DELETE', dataType: 'json' })
            .done(function () {
                mostrarAlerta('success', 'La orden se eliminó correctamente.');
            })
            .fail(function (xhr) {
                mostrarAlerta('danger', mensajeDeError(xhr));
            })
            .always(function () {
                $confirmar.prop('disabled', false);
                modalEliminar.hide();
                cargarOrdenes();
            });
    });

    cargarOrdenes();
});
