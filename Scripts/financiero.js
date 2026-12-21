function alternarSidebar() {
    var sidebar = document.getElementById("sidebar");
    if (sidebar) {
        sidebar.classList.toggle("abierta");
    }
}

function mostrarAlerta(idElemento, texto, tipo) {
    var alerta = document.getElementById(idElemento);
    if (!alerta) {
        return;
    }
    alerta.className = "alerta alerta-" + (tipo || "dorado") + " visible";
    alerta.innerHTML = texto;
    // Lleva el foco al primer campo marcado como invalido para que el usuario
    // encuentre el error sin tener que buscarlo.
    var primeroInvalido = document.querySelector(".campo-invalido");
    if (primeroInvalido && typeof primeroInvalido.focus === "function") {
        try {
            primeroInvalido.focus();
        } catch (ex) {
            // Algunos controles no aceptan foco programatico.
        }
    }
}

function ocultarAlerta(idElemento) {
    var alerta = document.getElementById(idElemento);
    if (alerta) {
        alerta.className = "alerta";
        alerta.innerHTML = "";
    }
}

var confirmacionActiva = null;

function crearModalConfirmacion() {
    var modal = document.getElementById("modalConfirmacionFinanciero");
    if (modal) {
        return modal;
    }
    modal = document.createElement("div");
    modal.id = "modalConfirmacionFinanciero";
    modal.className = "modal-confirmacion";
    modal.innerHTML =
        '<div class="modal-confirmacion-tarjeta" role="dialog" aria-modal="true" aria-labelledby="modalConfirmacionTitulo">' +
            '<div class="modal-confirmacion-icono">!</div>' +
            '<h2 id="modalConfirmacionTitulo" class="modal-confirmacion-titulo"></h2>' +
            '<p id="modalConfirmacionMensaje" class="modal-confirmacion-mensaje"></p>' +
            '<div class="modal-confirmacion-acciones">' +
                '<button type="button" id="modalConfirmacionCancelar" class="btn btn-oscuro">Cancelar</button>' +
                '<button type="button" id="modalConfirmacionAceptar" class="btn btn-primario">Continuar</button>' +
            '</div>' +
        '</div>';
    document.body.appendChild(modal);
    document.getElementById("modalConfirmacionCancelar").addEventListener("click", function () { cerrarConfirmacion(false); });
    document.getElementById("modalConfirmacionAceptar").addEventListener("click", function () { cerrarConfirmacion(true); });
    modal.addEventListener("click", function (evento) {
        if (evento.target === modal) {
            cerrarConfirmacion(false);
        }
    });
    document.addEventListener("keydown", function (evento) {
        if (confirmacionActiva && (evento.key === "Escape" || evento.keyCode === 27)) {
            evento.preventDefault();
            cerrarConfirmacion(false);
        }
    });
    return modal;
}

function cerrarConfirmacion(confirmada) {
    var modal = document.getElementById("modalConfirmacionFinanciero");
    if (!modal || !confirmacionActiva) {
        return;
    }
    var pendiente = confirmacionActiva;
    confirmacionActiva = null;
    modal.className = "modal-confirmacion";
    document.body.style.overflow = "";
    if (confirmada && typeof pendiente.aceptar === "function") {
        pendiente.aceptar();
        return;
    }
    if (pendiente.origen && typeof pendiente.origen.focus === "function") {
        try {
            pendiente.origen.focus();
        } catch (ex) {
        }
    }
}

function confirmarAccion(titulo, mensaje, aceptar, origen) {
    if (confirmacionActiva) {
        cerrarConfirmacion(false);
    }
    var modal = crearModalConfirmacion();
    confirmacionActiva = { aceptar: aceptar, origen: origen };
    document.getElementById("modalConfirmacionTitulo").textContent = titulo || "Confirmar accion";
    document.getElementById("modalConfirmacionMensaje").textContent = mensaje || "Desea continuar?";
    modal.className = "modal-confirmacion visible";
    document.body.style.overflow = "hidden";
    document.getElementById("modalConfirmacionAceptar").focus();
    return false;
}

function confirmarAccionConPostback(origen, titulo, mensaje) {
    if (origen && origen.getAttribute("data-confirmado") === "1") {
        origen.removeAttribute("data-confirmado");
        return true;
    }
    return confirmarAccion(titulo, mensaje, function () {
        if (origen) {
            origen.setAttribute("data-confirmado", "1");
            origen.click();
        }
    }, origen);
}

function confirmarFormalizacion(origen) {
    return confirmarAccionConPostback(origen, "Formalizar solicitud",
        "Se creara el prestamo en estado APROBADO. El desembolso se registra en Prestamos.");
}

function confirmarRechazo(origen) {
    return confirmarAccionConPostback(origen, "Rechazar solicitud",
        "La solicitud quedara rechazada y no podra aprobarse desde esta pantalla.");
}

function marcarInvalido(elemento, invalido) {
    if (!elemento) {
        return;
    }
    if (invalido) {
        elemento.classList.add("campo-invalido");
    } else {
        elemento.classList.remove("campo-invalido");
    }
}

function valorControl(id) {
    var elemento = document.getElementById(id);
    if (!elemento) {
        return "";
    }
    return (elemento.value || "").trim();
}

// Cedula panamena estricta: digitos y guiones con el formato 00-0000-00000.
function validarCedulaPanama(cedula) {
    if (!cedula) {
        return false;
    }
    var valor = cedula.trim();
    return valor.length <= 13 && /^\d{1,2}-\d{1,4}-\d{1,5}$/.test(valor);
}

function validarTelefonoPanama(telefono) {
    if (!telefono) {
        return true;
    }
    return /^\d{4}-\d{4}$/.test(telefono.trim());
}

// Fecha maxima de nacimiento: 31/12/2007 (edad minima para pedir un prestamo).
var FECHA_NACIMIENTO_MAXIMA = "2007-12-31";
var FECHA_NACIMIENTO_MINIMA = "1900-01-01";

// Valida un valor de input type=date (yyyy-MM-dd). Devuelve null si es valido o un mensaje de error.
function validarFechaNacimiento(valor) {
    if (valor === "") {
        return "La fecha de nacimiento es obligatoria.";
    }
    var partes = valor.split("-");
    if (partes.length !== 3) {
        return "La fecha de nacimiento no es valida. Use el formato dd/mm/aaaa.";
    }
    var anio = parseInt(partes[0], 10);
    var mes = parseInt(partes[1], 10);
    var dia = parseInt(partes[2], 10);
    var fecha = new Date(anio, mes - 1, dia);
    if (isNaN(fecha.getTime()) || fecha.getFullYear() !== anio || fecha.getMonth() !== mes - 1 || fecha.getDate() !== dia) {
        return "La fecha de nacimiento no es valida. Use el formato dd/mm/aaaa.";
    }
    if (valor < FECHA_NACIMIENTO_MINIMA) {
        return "La fecha de nacimiento no puede ser anterior al 01/01/1900.";
    }
    if (valor > FECHA_NACIMIENTO_MAXIMA) {
        return "La fecha de nacimiento debe ser del 31/12/2007 o anterior (edad minima para pedir un prestamo).";
    }
    return null;
}

function prepararCampoCedula() {
    var txtCedula = document.getElementById("txtCedula");
    if (!txtCedula) {
        return;
    }
    txtCedula.addEventListener("input", function () {
        var valido = this.value.trim() === "" || validarCedulaPanama(this.value);
        marcarInvalido(this, !valido);
    });
}

function validarFormularioCliente() {
    var errores = [];
    var txtNombre = document.getElementById("txtNombre");
    var txtSegundoNombre = document.getElementById("txtSegundoNombre");
    var txtApellidos = document.getElementById("txtApellidos");
    var txtSegundoApellido = document.getElementById("txtSegundoApellido");
    var txtCedula = document.getElementById("txtCedula");
    var txtEmail = document.getElementById("txtEmail");
    var txtTelefono = document.getElementById("txtTelefono");
    var txtFechaNacimiento = document.getElementById("txtFechaNacimiento");
    var txtDireccion = document.getElementById("txtDireccion");
    var txtIngresos = document.getElementById("txtIngresos");
    var txtInformacionLaboral = document.getElementById("txtInformacionLaboral");
    var txtReferencias = document.getElementById("txtReferencias");
    var ddlProvincia = document.getElementById("ddlProvincia");
    var ddlDistrito = document.getElementById("ddlDistrito");
    var ddlCorregimiento = document.getElementById("ddlCorregimiento");

    marcarInvalido(txtNombre, false);
    marcarInvalido(txtSegundoNombre, false);
    marcarInvalido(txtApellidos, false);
    marcarInvalido(txtSegundoApellido, false);
    marcarInvalido(txtCedula, false);
    marcarInvalido(txtEmail, false);
    marcarInvalido(txtTelefono, false);
    marcarInvalido(txtFechaNacimiento, false);
    marcarInvalido(txtDireccion, false);
    marcarInvalido(txtIngresos, false);
    marcarInvalido(txtInformacionLaboral, false);
    marcarInvalido(txtReferencias, false);
    marcarInvalido(ddlProvincia, false);
    marcarInvalido(ddlDistrito, false);
    marcarInvalido(ddlCorregimiento, false);

    var nombre = valorControl("txtNombre");
    var segundoNombre = valorControl("txtSegundoNombre");
    var apellidos = valorControl("txtApellidos");
    var segundoApellido = valorControl("txtSegundoApellido");
    var cedula = valorControl("txtCedula");
    var telefono = valorControl("txtTelefono");
    var direccion = valorControl("txtDireccion");
    var informacionLaboral = valorControl("txtInformacionLaboral");
    var referencias = valorControl("txtReferencias");

    var patronNombre = /^[a-zA-Z\u00C0-\u024F\s'\-]+$/;
    if (nombre.length < 2 || nombre.length > 30 || !patronNombre.test(nombre)) {
        errores.push("El primer nombre es obligatorio (entre 2 y 30 caracteres, solo letras).");
        marcarInvalido(txtNombre, true);
    }
    if (segundoNombre !== "" && (segundoNombre.length < 2 || segundoNombre.length > 30 || !patronNombre.test(segundoNombre))) {
        errores.push("El segundo nombre debe tener entre 2 y 30 caracteres (solo letras) o quedar vacio.");
        marcarInvalido(txtSegundoNombre, true);
    }
    if (apellidos.length < 2 || apellidos.length > 30 || !patronNombre.test(apellidos)) {
        errores.push("El primer apellido es obligatorio (entre 2 y 30 caracteres, solo letras).");
        marcarInvalido(txtApellidos, true);
    }
    if (segundoApellido !== "" && (segundoApellido.length < 2 || segundoApellido.length > 30 || !patronNombre.test(segundoApellido))) {
        errores.push("El segundo apellido debe tener entre 2 y 30 caracteres (solo letras) o quedar vacio.");
        marcarInvalido(txtSegundoApellido, true);
    }
    if (!validarCedulaPanama(cedula)) {
        errores.push("La cedula debe tener el formato 00-0000-00000 (solo numeros y guiones).");
        marcarInvalido(txtCedula, true);
    }
    var email = valorControl("txtEmail");
    if (email !== "" && !/^[^@\s]+@[^@\s]+\.[^@\s]{2,}$/.test(email)) {
        errores.push("El correo electronico no es valido.");
        marcarInvalido(txtEmail, true);
    }
    if (email.length > 120) {
        errores.push("El correo electronico no puede superar 120 caracteres.");
        marcarInvalido(txtEmail, true);
    }
    if (telefono !== "" && !validarTelefonoPanama(telefono)) {
        errores.push("El telefono debe tener el formato 0000-0000.");
        marcarInvalido(txtTelefono, true);
    }
    var fechaNacimientoError = validarFechaNacimiento(valorControl("txtFechaNacimiento"));
    if (fechaNacimientoError) {
        errores.push(fechaNacimientoError);
        marcarInvalido(txtFechaNacimiento, true);
    }
    if (direccion.length > 200) {
        errores.push("La direccion no puede superar 200 caracteres.");
        marcarInvalido(txtDireccion, true);
    }
    if (informacionLaboral.length > 200) {
        errores.push("La informacion laboral no puede superar 200 caracteres.");
        marcarInvalido(txtInformacionLaboral, true);
    }
    if (referencias.length > 300) {
        errores.push("Las referencias no pueden superar 300 caracteres.");
        marcarInvalido(txtReferencias, true);
    }
    var ingresosTexto = valorControl("txtIngresos");
    if (ingresosTexto !== "") {
        var ingresos = parseFloat(ingresosTexto);
        if (isNaN(ingresos) || ingresos < 0 || ingresos > 999999999.99) {
            errores.push("Los ingresos deben estar entre 0.00 y 999,999,999.99.");
            marcarInvalido(txtIngresos, true);
        }
    }
    if (valorControl("ddlProvincia") === "") {
        errores.push("Debe seleccionar la provincia.");
        marcarInvalido(ddlProvincia, true);
    }
    if (valorControl("ddlDistrito") === "") {
        errores.push("Debe seleccionar el distrito.");
        marcarInvalido(ddlDistrito, true);
    }
    if (valorControl("ddlCorregimiento") === "") {
        errores.push("Debe seleccionar el corregimiento.");
        marcarInvalido(ddlCorregimiento, true);
    }

    if (errores.length > 0) {
        mostrarAlerta("alertaCliente", errores.join("<br/>"), "dorado");
        return false;
    }
    ocultarAlerta("alertaCliente");
    return true;
}

// Meses que abarca cada periodo de pago segun la periodicidad.
var MESES_POR_PERIODICIDAD = { MENSUAL: 1, BIMESTRAL: 2, TRIMESTRAL: 3, SEMESTRAL: 6, ANUAL: 12 };
var NOMBRE_PERIODICIDAD = { MENSUAL: "mensual", BIMESTRAL: "bimestral", TRIMESTRAL: "trimestral", SEMESTRAL: "semestral", ANUAL: "anual" };

function mesesPorPeriodicidad(periodicidad) {
    var clave = (periodicidad || "").toUpperCase();
    return MESES_POR_PERIODICIDAD[clave] || 1;
}

function nombrePeriodicidad(periodicidad) {
    var clave = (periodicidad || "").toUpperCase();
    return NOMBRE_PERIODICIDAD[clave] || "mensual";
}

function ejemplosMultiplos(meses) {
    var ejemplos = [];
    for (var k = 1; k <= 4; k++) {
        ejemplos.push(k * meses);
    }
    return ejemplos.join(", ");
}

function textoReglaPlazo(meses, nombre, incluirMensual) {
    if (meses <= 1) {
        return incluirMensual === false ? "" : "Con periodicidad mensual cualquier plazo entero en meses es valido.";
    }
    return "Con periodicidad " + nombre + " el plazo debe ser multiplo de " + meses +
        " meses (por ejemplo: " + ejemplosMultiplos(meses) + ").";
}

function rangoPlazoProducto() {
    var minimo = parseInt(valorControl("hfPlazoMinimo"), 10);
    var maximo = parseInt(valorControl("hfPlazoMaximo"), 10);
    if (isNaN(minimo) || isNaN(maximo) || minimo < 1 || maximo < minimo) {
        return null;
    }
    return { minimo: minimo, maximo: maximo };
}

function textoRangoPlazoProducto() {
    var rango = rangoPlazoProducto();
    if (!rango) {
        return "";
    }
    return "Plazo permitido para este producto: " + rango.minimo + " a " + rango.maximo + " meses.";
}

// El plazo se expresa en meses y debe ser multiplo de los meses de la
// periodicidad para que la cantidad de cuotas sea siempre un entero exacto.
function validarPlazoPeriodicidad(plazo, periodicidad) {
    var meses = mesesPorPeriodicidad(periodicidad);
    if (meses <= 1 || isNaN(plazo)) {
        return null;
    }
    if (plazo % meses !== 0) {
        return "El plazo de " + plazo + " meses no es compatible con la periodicidad " +
            nombrePeriodicidad(periodicidad) + " (cada " + meses + " meses). " +
            "Indique un plazo multiplo de " + meses + " meses (por ejemplo: " +
            ejemplosMultiplos(meses) + ").";
    }
    return null;
}

// Muestra debajo del plazo cuantas cuotas resultan y que valores son validos.
function actualizarAyudaPlazo() {
    var ayuda = document.getElementById("ayudaPlazo");
    if (!ayuda) {
        return;
    }
    var plazo = parseInt(valorControl("txtPlazo"), 10);
    var periodicidad = valorControl("ddlPeriodicidad");
    var meses = mesesPorPeriodicidad(periodicidad);
    var nombre = nombrePeriodicidad(periodicidad);
    var rango = rangoPlazoProducto();
    if (document.getElementById("hfPlazoMinimo") && !rango) {
        ayuda.innerHTML = "Seleccione un producto financiero para ver el plazo permitido.";
        return;
    }
    var prefijo = textoRangoPlazoProducto();
    var regla = textoReglaPlazo(meses, nombre, !rango);
    if (isNaN(plazo) || plazo < 1) {
        ayuda.innerHTML = prefijo + " El plazo se expresa en meses. " + regla;
        return;
    }
    if (rango && (plazo < rango.minimo || plazo > rango.maximo)) {
        ayuda.innerHTML = prefijo + " El plazo de " + plazo + " meses esta fuera del rango permitido. " + regla;
    } else if (plazo % meses !== 0) {
        ayuda.innerHTML = prefijo + " El plazo de " + plazo + " meses no es multiplo de " + meses +
            ". " + regla;
    } else {
        ayuda.innerHTML = prefijo + " Equivale a " + (plazo / meses) + " cuota(s), una cada " + meses +
            " mes(es). " + regla;
    }
}

function prepararAyudaPlazo() {
    var txtPlazo = document.getElementById("txtPlazo");
    var ddlPeriodicidad = document.getElementById("ddlPeriodicidad");
    if (!txtPlazo || !ddlPeriodicidad) {
        return;
    }
    txtPlazo.addEventListener("input", actualizarAyudaPlazo);
    ddlPeriodicidad.addEventListener("change", actualizarAyudaPlazo);
    actualizarAyudaPlazo();
}

function validarSimulador() {
    var errores = [];
    var txtMonto = document.getElementById("txtMonto");
    var txtTasa = document.getElementById("txtTasa");
    var txtPlazo = document.getElementById("txtPlazo");

    marcarInvalido(txtMonto, false);
    marcarInvalido(txtTasa, false);
    marcarInvalido(txtPlazo, false);

    var monto = parseFloat(valorControl("txtMonto"));
    var tasa = parseFloat(valorControl("txtTasa"));
    var plazo = parseInt(valorControl("txtPlazo"), 10);

    if (isNaN(monto) || monto <= 0) {
        errores.push("El monto debe ser mayor que cero.");
        marcarInvalido(txtMonto, true);
    } else if (monto > 999999999.99) {
        errores.push("El monto no puede superar B/. 999,999,999.99.");
        marcarInvalido(txtMonto, true);
    }
    if (isNaN(tasa) || tasa <= 0) {
        errores.push("La tasa de interes debe ser mayor que cero.");
        marcarInvalido(txtTasa, true);
    } else if (tasa > 100) {
        errores.push("La tasa de interes no puede superar 100%.");
        marcarInvalido(txtTasa, true);
    }
    if (isNaN(plazo) || plazo < 1 || plazo > 600) {
        errores.push("El plazo debe estar entre 1 y 600 meses.");
        marcarInvalido(txtPlazo, true);
    } else {
        var errorPlazoSimulador = validarPlazoPeriodicidad(plazo, valorControl("ddlPeriodicidad"));
        if (errorPlazoSimulador) {
            errores.push(errorPlazoSimulador);
            marcarInvalido(txtPlazo, true);
        }
    }

    if (errores.length > 0) {
        mostrarAlerta("alertaSimulador", errores.join("<br/>"), "dorado");
        return false;
    }
    ocultarAlerta("alertaSimulador");
    return true;
}

function validarSolicitud() {
    var errores = [];
    var ddlCliente = document.getElementById("ddlCliente");
    var ddlProducto = document.getElementById("ddlProducto");
    var txtTasa = document.getElementById("txtTasa");
    var txtMonto = document.getElementById("txtMonto");
    var txtPlazo = document.getElementById("txtPlazo");
    var txtObservacion = document.getElementById("txtObservacion");

    marcarInvalido(ddlCliente, false);
    marcarInvalido(ddlProducto, false);
    marcarInvalido(txtTasa, false);
    marcarInvalido(txtMonto, false);
    marcarInvalido(txtPlazo, false);
    marcarInvalido(txtObservacion, false);

    if (valorControl("ddlCliente") === "") {
        errores.push("Debe seleccionar el cliente.");
        marcarInvalido(ddlCliente, true);
    }
    if (valorControl("ddlProducto") === "") {
        errores.push("Debe seleccionar el producto financiero.");
        marcarInvalido(ddlProducto, true);
    }
    var tasa = parseFloat(valorControl("txtTasa"));
    if (isNaN(tasa) || tasa <= 0) {
        errores.push("La tasa anual debe ser mayor que cero.");
        marcarInvalido(txtTasa, true);
    } else if (tasa > 100) {
        errores.push("La tasa anual no puede superar 100%.");
        marcarInvalido(txtTasa, true);
    }
    var monto = parseFloat(valorControl("txtMonto"));
    if (isNaN(monto) || monto <= 0) {
        errores.push("El monto solicitado debe ser mayor que cero.");
        marcarInvalido(txtMonto, true);
    } else if (monto > 999999999.99) {
        errores.push("El monto solicitado no puede superar B/. 999,999,999.99.");
        marcarInvalido(txtMonto, true);
    }
    var plazo = parseInt(valorControl("txtPlazo"), 10);
    if (isNaN(plazo) || plazo < 1 || plazo > 600) {
        errores.push("El plazo debe estar entre 1 y 600 meses.");
        marcarInvalido(txtPlazo, true);
    } else {
        var rango = rangoPlazoProducto();
        if (rango && (plazo < rango.minimo || plazo > rango.maximo)) {
            errores.push("El plazo debe estar entre " + rango.minimo + " y " + rango.maximo +
                " meses para el producto seleccionado.");
            marcarInvalido(txtPlazo, true);
        } else {
            var errorPlazoPeriodicidad = validarPlazoPeriodicidad(plazo, valorControl("ddlPeriodicidad"));
            if (errorPlazoPeriodicidad) {
                errores.push(errorPlazoPeriodicidad);
                marcarInvalido(txtPlazo, true);
            }
        }
    }
    if (valorControl("txtObservacion").length > 250) {
        errores.push("La observacion no puede superar 250 caracteres.");
        marcarInvalido(txtObservacion, true);
    }

    if (errores.length > 0) {
        mostrarAlerta("alertaSolicitud", errores.join("<br/>"), "dorado");
        return false;
    }
    ocultarAlerta("alertaSolicitud");
    return true;
}

function redondearDos(valor) {
    return Math.round((valor + Number.EPSILON) * 100) / 100;
}

// Valida el panel de aprobacion: monto, comision automatica, gastos y justificacion.
function validarAprobacionSolicitud() {
    var errores = [];
    var txtMontoAprobado = document.getElementById("txtMontoAprobado");
    var txtComision = document.getElementById("txtComisionAprobacion");
    var txtGastos = document.getElementById("txtGastosAprobacion");
    var txtObservacion = document.getElementById("txtObservacionAprobacion");

    marcarInvalido(txtMontoAprobado, false);
    marcarInvalido(txtComision, false);
    marcarInvalido(txtGastos, false);
    marcarInvalido(txtObservacion, false);

    var monto = parseFloat(valorControl("txtMontoAprobado"));
    var solicitado = parseFloat(valorControl("hfMontoSolicitadoAprobacion"));
    var porcentaje = parseFloat(valorControl("hfComisionPorcentaje") || "0");
    var gastosSugeridos = parseFloat(valorControl("hfGastosSugeridos") || "0");
    var comision = parseFloat(valorControl("txtComisionAprobacion") || "0");
    var gastos = parseFloat(valorControl("txtGastosAprobacion") || "0");
    var observacion = valorControl("txtObservacionAprobacion");

    if (isNaN(monto) || monto <= 0) {
        errores.push("El monto aprobado debe ser mayor que cero.");
        marcarInvalido(txtMontoAprobado, true);
    } else if (monto > 999999999.99) {
        errores.push("El monto aprobado no puede superar B/. 999,999,999.99.");
        marcarInvalido(txtMontoAprobado, true);
    } else if (!isNaN(solicitado) && monto > solicitado) {
        errores.push("El monto aprobado no puede superar el monto solicitado (B/. " + solicitado.toFixed(2) + ").");
        marcarInvalido(txtMontoAprobado, true);
    }
    if (isNaN(porcentaje) || porcentaje < 0 || porcentaje > 100) {
        errores.push("El porcentaje de comision del producto no es valido.");
    }
    var comisionEsperada = isNaN(monto) || isNaN(porcentaje) ? 0 : redondearDos(monto * porcentaje / 100);
    if (isNaN(comision) || Math.abs(comision - comisionEsperada) > 0.01) {
        errores.push("La comision se calcula automaticamente segun el porcentaje del producto.");
        marcarInvalido(txtComision, true);
    }
    if (isNaN(gastos) || gastos < 0) {
        errores.push("Los gastos asociados no pueden ser negativos.");
        marcarInvalido(txtGastos, true);
    }
    if (!isNaN(gastosSugeridos) && !isNaN(gastos) && Math.abs(gastos - gastosSugeridos) > 0.01 && observacion === "") {
        errores.push("Debe justificar los gastos asociados cuando se modifican.");
        marcarInvalido(txtGastos, true);
        marcarInvalido(txtObservacion, true);
    }
    if (!isNaN(monto) && monto > 0 && !isNaN(comision) && !isNaN(gastos) && (comision + gastos) >= monto) {
        errores.push("La comision y los gastos deben ser menores que el monto aprobado.");
        marcarInvalido(txtComision, true);
        marcarInvalido(txtGastos, true);
    }
    if (observacion.length > 250) {
        errores.push("La observacion no puede superar 250 caracteres.");
        marcarInvalido(txtObservacion, true);
    }

    if (errores.length > 0) {
        mostrarAlerta("alertaSolicitud", errores.join("<br/>"), "dorado");
        return false;
    }
    ocultarAlerta("alertaSolicitud");
    return true;
}

// Valida la fecha del desembolso antes de enviar el formulario.
function validarDesembolsoPrestamo() {
    var errores = [];
    var campo = document.getElementById("txtFechaDesembolso");
    marcarInvalido(campo, false);

    var valor = valorControl("txtFechaDesembolso");
    var hoy = new Date();
    var hoyTexto = hoy.getFullYear() + "-" +
        ("0" + (hoy.getMonth() + 1)).slice(-2) + "-" +
        ("0" + hoy.getDate()).slice(-2);

    if (valor === "") {
        errores.push("Debe indicar la fecha de desembolso.");
        marcarInvalido(campo, true);
    } else if (!/^\d{4}-\d{2}-\d{2}$/.test(valor)) {
        errores.push("La fecha de desembolso no es valida.");
        marcarInvalido(campo, true);
    } else {
        var partes = valor.split("-");
        var anio = parseInt(partes[0], 10);
        var mes = parseInt(partes[1], 10);
        var dia = parseInt(partes[2], 10);
        var fecha = new Date(anio, mes - 1, dia);
        if (isNaN(fecha.getTime()) || fecha.getFullYear() !== anio || fecha.getMonth() !== mes - 1 || fecha.getDate() !== dia) {
            errores.push("La fecha de desembolso no es valida.");
            marcarInvalido(campo, true);
        } else if (valor > hoyTexto) {
            errores.push("La fecha de desembolso no puede ser futura.");
            marcarInvalido(campo, true);
        } else {
            var minimo = campo ? campo.getAttribute("min") : null;
            if (minimo && valor < minimo) {
                errores.push("La fecha de desembolso no puede ser anterior a la fecha de aprobacion.");
                marcarInvalido(campo, true);
            }
        }
    }

    if (errores.length > 0) {
        mostrarAlerta("alertaPrestamo", errores.join("<br/>"), "dorado");
        return false;
    }
    ocultarAlerta("alertaPrestamo");
    return true;
}

// Recalcula comision y neto mientras se edita la aprobacion.
function actualizarCalculoAprobacion() {
    var comisionControl = document.getElementById("txtComisionAprobacion");
    var neto = document.getElementById("lblNetoAprobacion");
    if (!comisionControl || !neto) {
        return;
    }
    var monto = parseFloat(valorControl("txtMontoAprobado") || "0");
    var porcentaje = parseFloat(valorControl("hfComisionPorcentaje") || "0");
    var gastos = parseFloat(valorControl("txtGastosAprobacion") || "0");
    if (isNaN(monto)) { monto = 0; }
    if (isNaN(porcentaje)) { porcentaje = 0; }
    if (isNaN(gastos)) { gastos = 0; }
    var comision = redondearDos(monto * porcentaje / 100);
    var resultado = redondearDos(monto - comision - gastos);
    if (resultado < 0) { resultado = 0; }
    comisionControl.value = comision.toFixed(2);
    neto.value = resultado.toFixed(2);
}

function prepararCalculoAprobacion() {
    var campos = ["txtMontoAprobado", "txtGastosAprobacion"];
    for (var i = 0; i < campos.length; i++) {
        var campo = document.getElementById(campos[i]);
        if (campo) {
            campo.addEventListener("input", actualizarCalculoAprobacion);
            campo.addEventListener("blur", actualizarCalculoAprobacion);
        }
    }
    actualizarCalculoAprobacion();
}

function validarProducto() {
    var errores = [];
    var txtNombre = document.getElementById("txtNombre");
    var txtDescripcion = document.getElementById("txtDescripcion");
    var txtMontoMinimo = document.getElementById("txtMontoMinimo");
    var txtMontoMaximo = document.getElementById("txtMontoMaximo");
    var txtTasaBase = document.getElementById("txtTasaBase");
    var txtComisionFija = document.getElementById("txtComisionFija");
    var txtComisionPorcentaje = document.getElementById("txtComisionPorcentaje");
    var txtGastosFijos = document.getElementById("txtGastosFijos");
    var txtPlazoMinimo = document.getElementById("txtPlazoMinimo");
    var txtPlazoMaximo = document.getElementById("txtPlazoMaximo");
    var ddlMetodoProducto = document.getElementById("ddlMetodoProducto");

    marcarInvalido(txtNombre, false);
    marcarInvalido(txtDescripcion, false);
    marcarInvalido(txtMontoMinimo, false);
    marcarInvalido(txtMontoMaximo, false);
    marcarInvalido(txtTasaBase, false);
    marcarInvalido(txtComisionFija, false);
    marcarInvalido(txtComisionPorcentaje, false);
    marcarInvalido(txtGastosFijos, false);
    marcarInvalido(txtPlazoMinimo, false);
    marcarInvalido(txtPlazoMaximo, false);
    marcarInvalido(ddlMetodoProducto, false);

    var nombre = valorControl("txtNombre");
    if (nombre.length < 3 || nombre.length > 80) {
        errores.push("El nombre del producto debe tener entre 3 y 80 caracteres.");
        marcarInvalido(txtNombre, true);
    }
    if (valorControl("txtDescripcion").length > 250) {
        errores.push("La descripcion no puede superar 250 caracteres.");
        marcarInvalido(txtDescripcion, true);
    }

    var montoMinimo = parseFloat(valorControl("txtMontoMinimo"));
    var montoMaximo = parseFloat(valorControl("txtMontoMaximo"));
    if (valorControl("txtMontoMinimo") !== "" && (isNaN(montoMinimo) || montoMinimo < 0)) {
        errores.push("El monto minimo no puede ser negativo.");
        marcarInvalido(txtMontoMinimo, true);
    }
    if (valorControl("txtMontoMaximo") === "" || isNaN(montoMaximo) || montoMaximo <= 0) {
        errores.push("Debe indicar un monto maximo mayor que cero.");
        marcarInvalido(txtMontoMaximo, true);
    } else if (montoMaximo > 999999999.99) {
        errores.push("El monto maximo no puede superar B/. 999,999,999.99.");
        marcarInvalido(txtMontoMaximo, true);
    } else if (valorControl("txtMontoMinimo") !== "" && montoMinimo > montoMaximo) {
        errores.push("El monto minimo no puede superar el monto maximo.");
        marcarInvalido(txtMontoMinimo, true);
    }

    var tasa = parseFloat(valorControl("txtTasaBase"));
    if (valorControl("txtTasaBase") === "" || isNaN(tasa) || tasa <= 0) {
        errores.push("La tasa base debe ser mayor que cero.");
        marcarInvalido(txtTasaBase, true);
    } else if (tasa > 100) {
        errores.push("La tasa base no puede superar 100%.");
        marcarInvalido(txtTasaBase, true);
    }

    var comisionFija = parseFloat(valorControl("txtComisionFija") || "0");
    var comisionPorcentaje = parseFloat(valorControl("txtComisionPorcentaje") || "0");
    var gastosFijos = parseFloat(valorControl("txtGastosFijos") || "0");
    if (isNaN(comisionFija) || comisionFija < 0) {
        errores.push("La comision fija historica no puede ser negativa.");
        marcarInvalido(txtComisionFija, true);
    }
    if (isNaN(comisionPorcentaje) || comisionPorcentaje < 0 || comisionPorcentaje > 100) {
        errores.push("El porcentaje de comision debe estar entre 0 y 100.");
        marcarInvalido(txtComisionPorcentaje, true);
    }
    if (isNaN(gastosFijos) || gastosFijos < 0) {
        errores.push("Los gastos fijos no pueden ser negativos.");
        marcarInvalido(txtGastosFijos, true);
    }
    var comisionMaxima = !isNaN(montoMaximo) && !isNaN(comisionPorcentaje) ? redondearDos(montoMaximo * comisionPorcentaje / 100) : 0;
    if (!isNaN(montoMaximo) && montoMaximo > 0 && (comisionMaxima + gastosFijos) >= montoMaximo) {
        errores.push("La comision porcentual y los gastos fijos deben ser menores que el monto maximo.");
        marcarInvalido(txtComisionPorcentaje, true);
        marcarInvalido(txtGastosFijos, true);
    }

    var metodo = valorControl("ddlMetodoProducto");
    if (metodo === "InteresCompuesto") {
        errores.push("El interes compuesto no se permite en contratos (Ley 42/2001).");
        marcarInvalido(ddlMetodoProducto, true);
    }

    var plazoMinimo = parseInt(valorControl("txtPlazoMinimo"), 10);
    var plazoMaximo = parseInt(valorControl("txtPlazoMaximo"), 10);
    if (isNaN(plazoMinimo) || plazoMinimo < 1 || plazoMinimo > 600) {
        errores.push("El plazo minimo debe estar entre 1 y 600 meses.");
        marcarInvalido(txtPlazoMinimo, true);
    }
    if (isNaN(plazoMaximo) || plazoMaximo < 1 || plazoMaximo > 600) {
        errores.push("El plazo maximo debe estar entre 1 y 600 meses.");
        marcarInvalido(txtPlazoMaximo, true);
    } else if (!isNaN(plazoMinimo) && plazoMaximo < plazoMinimo) {
        errores.push("El plazo maximo no puede ser menor que el plazo minimo.");
        marcarInvalido(txtPlazoMaximo, true);
    }
    if (metodo === "InteresSimple" && !isNaN(plazoMaximo) && plazoMaximo > 26) {
        errores.push("El interes simple solo se permite en productos con plazo maximo de hasta 26 meses.");
        marcarInvalido(txtPlazoMaximo, true);
        marcarInvalido(ddlMetodoProducto, true);
    }

    if (errores.length > 0) {
        mostrarAlerta("alertaProducto", errores.join("<br/>"), "dorado");
        return false;
    }
    ocultarAlerta("alertaProducto");
    return true;
}

function validarUsuario() {
    var errores = [];
    var txtUsuario = document.getElementById("txtUsuario");
    var txtNombreCompleto = document.getElementById("txtNombreCompleto");
    var txtEmail = document.getElementById("txtEmail");
    var txtClave = document.getElementById("txtClave");
    var hfUsuarioId = document.getElementById("hfUsuarioId");

    marcarInvalido(txtUsuario, false);
    marcarInvalido(txtNombreCompleto, false);
    marcarInvalido(txtEmail, false);
    marcarInvalido(txtClave, false);

    var usuario = valorControl("txtUsuario");
    if (usuario.length < 3 || usuario.length > 30 || !/^[a-zA-Z0-9._-]+$/.test(usuario)) {
        errores.push("El usuario debe tener entre 3 y 30 caracteres (letras, numeros, punto, guion o guion bajo).");
        marcarInvalido(txtUsuario, true);
    }
    var nombre = valorControl("txtNombreCompleto");
    if (nombre.length < 3 || nombre.length > 120) {
        errores.push("El nombre completo es obligatorio (entre 3 y 120 caracteres).");
        marcarInvalido(txtNombreCompleto, true);
    }
    var email = valorControl("txtEmail");
    if (email !== "" && !/^[^@\s]+@[^@\s]+\.[^@\s]{2,}$/.test(email)) {
        errores.push("El correo electronico no es valido.");
        marcarInvalido(txtEmail, true);
    }
    if (email.length > 120) {
        errores.push("El correo electronico no puede superar 120 caracteres.");
        marcarInvalido(txtEmail, true);
    }

    var esNuevo = !hfUsuarioId || hfUsuarioId.value === "0";
    var clave = valorControl("txtClave");
    if (esNuevo && clave.length < 6) {
        errores.push("La clave debe tener al menos 6 caracteres.");
        marcarInvalido(txtClave, true);
    }
    if (clave.length > 80) {
        errores.push("La clave no puede superar 80 caracteres.");
        marcarInvalido(txtClave, true);
    }

    if (errores.length > 0) {
        mostrarAlerta("alertaUsuario", errores.join("<br/>"), "dorado");
        return false;
    }
    ocultarAlerta("alertaUsuario");
    return true;
}

function validarPago() {
    var errores = [];
    var txtNumero = document.getElementById("txtNumeroPrestamo");
    var ddlCuota = document.getElementById("ddlCuota");
    var txtOtrosCargos = document.getElementById("txtOtrosCargos");
    var txtObservacion = document.getElementById("txtObservacion");
    var txtTotalPagar = document.getElementById("txtTotalPagar");

    marcarInvalido(txtNumero, false);
    marcarInvalido(ddlCuota, false);
    marcarInvalido(txtOtrosCargos, false);
    marcarInvalido(txtObservacion, false);

    var numero = valorControl("txtNumeroPrestamo");
    if (numero === "" || numero.length > 20) {
        errores.push("Ingrese el numero de prestamo.");
        marcarInvalido(txtNumero, true);
    }

    if (valorControl("ddlCuota") === "") {
        errores.push("Seleccione la cuota que desea pagar.");
        marcarInvalido(ddlCuota, true);
    }

    var otrosTexto = valorControl("txtOtrosCargos");
    if (otrosTexto === "") {
        otrosTexto = "0";
    }
    var otros = parseFloat(otrosTexto);
    if (isNaN(otros) || otros < 0) {
        errores.push("Los otros cargos no pueden ser negativos.");
        marcarInvalido(txtOtrosCargos, true);
    } else if (otros > 999999999.99) {
        errores.push("Los otros cargos no pueden superar B/. 999,999,999.99.");
        marcarInvalido(txtOtrosCargos, true);
    }

    if (valorControl("txtObservacion").length > 200) {
        errores.push("La observacion no puede superar 200 caracteres.");
        marcarInvalido(txtObservacion, true);
    }

    var total = parseFloat(valorControl("txtTotalPagar"));
    if (!txtTotalPagar || isNaN(total) || total <= 0) {
        errores.push("No se pudo calcular el total a cobrar. Vuelva a seleccionar la cuota.");
    }

    if (errores.length > 0) {
        mostrarAlerta("alertaPago", errores.join("<br/>"), "dorado");
        return false;
    }
    ocultarAlerta("alertaPago");
    return true;
}

function validarAnticipo() {
    var errores = [];
    var txtMonto = document.getElementById("txtMontoAnticipo");
    var ddlModo = document.getElementById("ddlModoAnticipo");
    var txtObservacion = document.getElementById("txtObservacionAnticipo");

    marcarInvalido(txtMonto, false);
    marcarInvalido(ddlModo, false);
    marcarInvalido(txtObservacion, false);

    var textoMonto = valorControl("txtMontoAnticipo");
    var monto = parseFloat(textoMonto);
    if (textoMonto === "" || isNaN(monto) || monto < 0.01 || monto > 999999999.99) {
        errores.push("Ingrese un monto de anticipo entre 0.01 y 999,999,999.99.");
        marcarInvalido(txtMonto, true);
    }

    if (valorControl("ddlModoAnticipo") === "") {
        errores.push("Seleccione el modo de anticipo.");
        marcarInvalido(ddlModo, true);
    }

    if (valorControl("txtObservacionAnticipo").length > 200) {
        errores.push("La observacion no puede superar 200 caracteres.");
        marcarInvalido(txtObservacion, true);
    }

    if (errores.length > 0) {
        mostrarAlerta("alertaPago", errores.join("<br/>"), "dorado");
        return false;
    }
    ocultarAlerta("alertaPago");
    return true;
}

function confirmarCancelacion(origen) {
    return confirmarAccionConPostback(origen, "Cancelar prestamo",
        "Se liquidara capital, intereses devengados y mora. El prestamo quedara CANCELADO y no admitira mas pagos.");
}

// Recalcula el total a cobrar (cuota + mora + otros cargos) mientras el cajero
// escribe los otros cargos. El servidor vuelve a calcularlo al registrar el pago.
function prepararCalculoTotalPago() {
    var otros = document.getElementById("txtOtrosCargos");
    var total = document.getElementById("txtTotalPagar");
    var monto = document.getElementById("txtMontoCuota");
    var mora = document.getElementById("txtMora");
    if (!otros || !total || !monto || !mora) {
        return;
    }

    var actualizar = function () {
        var base = parseFloat(valorControl("txtMontoCuota")) || 0;
        var moraCuota = parseFloat(valorControl("txtMora")) || 0;
        var cargos = parseFloat(valorControl("txtOtrosCargos"));
        if (isNaN(cargos) || cargos < 0) {
            cargos = 0;
        }
        total.value = (base + moraCuota + cargos).toFixed(2);
    };

    otros.addEventListener("input", actualizar);
    otros.addEventListener("blur", actualizar);
}

// ---------------------------------------------------------------------------
// Restricciones de caracteres por campo.
// En cada carga de pagina, prepararRestriccionesPagina() engancha los
// filtros (tecla + pegado + validacion en vivo) a los campos conocidos.
// Las funciones soloXxx() y sanitizarXxx() tambien pueden usarse desde el
// markup con onkeypress/oninput si se necesita un campo ad-hoc.
// ---------------------------------------------------------------------------

function esTeclaControl(evento) {
    if (!evento) {
        return false;
    }
    var permitidas = ["Backspace", "Tab", "Enter", "Escape", "End", "Home",
        "ArrowLeft", "ArrowUp", "ArrowRight", "ArrowDown", "Insert", "Delete"];
    if (permitidas.indexOf(evento.key) !== -1) {
        return true;
    }
    return evento.ctrlKey || evento.metaKey || evento.altKey;
}

function obtenerCaracter(evento) {
    if (evento.key && evento.key.length === 1) {
        return evento.key;
    }
    if (typeof evento.charCode === "number" && evento.charCode > 0) {
        return String.fromCharCode(evento.charCode);
    }
    return "";
}

function restringirTecla(evento, patron) {
    if (esTeclaControl(evento)) {
        return true;
    }
    var caracter = obtenerCaracter(evento);
    if (caracter === "") {
        return false;
    }
    return patron.test(caracter);
}

// Letras con o sin acentos, enie, espacio, apostrofe o guion.
var PATRON_TECLA_LETRA = /[a-zA-Z\u00C0-\u024F\s'\-]/;
var PATRON_TECLA_DECIMAL = /[0-9.]/;
var PATRON_TECLA_ENTERO = /[0-9]/;
var PATRON_TECLA_CEDULA = /[0-9\-]/;
var PATRON_TECLA_TELEFONO = /[0-9+\- ]/;
var PATRON_TECLA_PRESTAMO = /[0-9A-Za-z\-]/;
var PATRON_TECLA_USUARIO = /[0-9A-Za-z._\-]/;
var PATRON_TECLA_EMAIL = /[0-9A-Za-z@._+\-]/;

function soloLetras(evento) {
    return restringirTecla(evento, PATRON_TECLA_LETRA);
}

function soloNumeros(evento) {
    return restringirTecla(evento, PATRON_TECLA_DECIMAL);
}

function soloEnteros(evento) {
    return restringirTecla(evento, PATRON_TECLA_ENTERO);
}

function soloCedula(evento) {
    return restringirTecla(evento, PATRON_TECLA_CEDULA);
}

function soloTelefono(evento) {
    return restringirTecla(evento, PATRON_TECLA_TELEFONO);
}

function soloNumeroPrestamo(evento) {
    return restringirTecla(evento, PATRON_TECLA_PRESTAMO);
}

function soloUsuario(evento) {
    return restringirTecla(evento, PATRON_TECLA_USUARIO);
}

function soloEmail(evento) {
    return restringirTecla(evento, PATRON_TECLA_EMAIL);
}

// Limpia el valor completo, conservando la posicion del cursor cuando es posible.
function aplicarLimpieza(elemento, limpieza) {
    if (!elemento) {
        return;
    }
    var posicion = null;
    try {
        posicion = elemento.selectionStart;
    } catch (ex) {
        posicion = null;
    }
    var original = elemento.value;
    var limpio = limpieza(original);
    if (limpio !== original) {
        elemento.value = limpio;
        if (posicion !== null) {
            try {
                var nuevaPosicion = Math.max(0, posicion - (original.length - limpio.length));
                elemento.setSelectionRange(nuevaPosicion, nuevaPosicion);
            } catch (ex) {
                // Algunos tipos de input (number, email) no permiten seleccion.
            }
        }
    }
}

function limpiarValor(elemento, filtroCaracter, opciones) {
    if (!elemento) {
        return;
    }
    var valor = elemento.value || "";
    if (valor === "") {
        return;
    }
    var limpio = "";
    var i;
    for (i = 0; i < valor.length; i++) {
        var c = valor.charAt(i);
        if (filtroCaracter(c)) {
            limpio += c;
        }
    }
    if (opciones) {
        if (opciones.decimales) {
            var partes = limpio.split(".");
            if (partes.length > 1) {
                limpio = partes[0] + "." + partes.slice(1).join("").substring(0, opciones.decimales);
            }
        }
        if (opciones.soloMayusculas) {
            limpio = limpio.toUpperCase();
        }
        if (opciones.soloInicio) {
            limpio = limpiarSoloEnInicio(limpio, opciones.soloInicio);
        }
    }
    // En inputs type=number, asignar un valor con punto final ("123.") vacia
    // el campo; en ese caso se deja que el navegador maneje el valor.
    if (elemento.type === "number" && limpio.charAt(limpio.length - 1) === ".") {
        return;
    }
    if (limpio !== elemento.value) {
        var posicion = null;
        try {
            posicion = elemento.selectionStart;
        } catch (ex2) {
            posicion = null;
        }
        elemento.value = limpio;
        if (posicion !== null) {
            try {
                var nueva = Math.max(0, Math.min(posicion, limpio.length));
                elemento.setSelectionRange(nueva, nueva);
            } catch (ex3) {
                // Input sin soporte de seleccion.
            }
        }
    }
}

// Deja el caracter permitido (ej. "+") solo en la primera posicion del valor.
function limpiarSoloEnInicio(valor, caracter) {
    if (!valor) {
        return valor;
    }
    var cuerpo = valor.split(caracter).join("");
    if (valor.charAt(0) === caracter) {
        return caracter + cuerpo;
    }
    return cuerpo;
}

function contarDigitosAntes(texto, posicion) {
    var total = 0;
    for (var i = 0; i < posicion && i < texto.length; i++) {
        if (/[0-9]/.test(texto.charAt(i))) {
            total++;
        }
    }
    return total;
}

function posicionTrasDigitos(texto, cantidad) {
    if (cantidad <= 0) {
        return 0;
    }
    var vistos = 0;
    for (var i = 0; i < texto.length; i++) {
        if (/[0-9]/.test(texto.charAt(i))) {
            vistos++;
            if (vistos === cantidad) {
                return i + 1;
            }
        }
    }
    return texto.length;
}

function aplicarFormatoConGuiones(elemento, maxDigitos, formatear) {
    if (!elemento) {
        return;
    }
    var original = elemento.value || "";
    var posicion = null;
    try {
        posicion = elemento.selectionStart;
    } catch (ex) {
        posicion = null;
    }
    var digitosAntes = posicion === null ? null : contarDigitosAntes(original, posicion);
    var digitos = original.replace(/[^0-9]/g, "").substring(0, maxDigitos);
    var formateado = formatear(digitos);
    if (formateado === original) {
        return;
    }
    elemento.value = formateado;
    if (digitosAntes !== null) {
        var nueva = posicionTrasDigitos(formateado, digitosAntes);
        try {
            elemento.setSelectionRange(nueva, nueva);
        } catch (ex2) {
            // Input sin soporte de seleccion.
        }
    }
}

function formatearCedulaDigitos(digitos) {
    if (!digitos) {
        return "";
    }
    if (digitos.length > 11) {
        return digitos;
    }
    var primerLargo = 1;
    if (digitos.length >= 2) {
        var dos = digitos.substring(0, 2);
        if (dos === "00" || (dos.charAt(0) === "1" && dos.charAt(1) >= "0" && dos.charAt(1) <= "3")) {
            primerLargo = 2;
        }
    }
    var segundoLargo = primerLargo === 2 ? 4 : (digitos.length > 9 ? 4 : 3);
    var primero = digitos.substring(0, primerLargo);
    var resto = digitos.substring(primerLargo);
    if (resto === "") {
        return primero;
    }
    var segundo = resto.substring(0, segundoLargo);
    var tercero = resto.substring(segundoLargo);
    var resultado = primero + "-" + segundo;
    if (tercero !== "") {
        resultado += "-" + tercero;
    }
    return resultado;
}

function formatearTelefonoDigitos(digitos) {
    if (!digitos) {
        return "";
    }
    if (digitos.length > 8) {
        return digitos;
    }
    if (digitos.length <= 4) {
        return digitos;
    }
    return digitos.substring(0, 4) + "-" + digitos.substring(4);
}

function formatearCedulaPanama(elemento) {
    aplicarFormatoConGuiones(elemento, 13, formatearCedulaDigitos);
}

function formatearTelefonoPanama(elemento) {
    aplicarFormatoConGuiones(elemento, 9, formatearTelefonoDigitos);
}

function sanitizarSoloLetras(elemento) {
    aplicarLimpieza(elemento, function (valor) {
        return valor.replace(/[^a-zA-Z\u00C0-\u024F\s'\-]/g, "").replace(/\s{2,}/g, " ");
    });
}

function sanitizarSoloDecimales(elemento) {
    limpiarValor(elemento, function (c) { return /[0-9.]/.test(c); }, { decimales: 2 });
}

function sanitizarSoloEnteros(elemento) {
    limpiarValor(elemento, function (c) { return /[0-9]/.test(c); });
}

function sanitizarSoloCedula(elemento) {
    limpiarValor(elemento, function (c) { return /[0-9\-]/.test(c); });
}

function sanitizarSoloTelefono(elemento) {
    limpiarValor(elemento, function (c) { return /[0-9+\- ]/.test(c); }, { soloInicio: "+" });
}

function sanitizarNumeroPrestamo(elemento) {
    limpiarValor(elemento, function (c) { return /[0-9A-Za-z\-]/.test(c); }, { soloMayusculas: true });
}

function sanitizarUsuario(elemento) {
    limpiarValor(elemento, function (c) { return /[0-9A-Za-z._\-]/.test(c); });
}

function sanitizarEmail(elemento) {
    limpiarValor(elemento, function (c) { return /[0-9A-Za-z@._+\-]/.test(c); });
}

// Intercepta el pegado para aplicar la limpieza antes de que el navegador
// inserte el texto (necesario en campos tipo number).
function interceptarPegado(elemento, limpiezaTexto) {
    if (!elemento) {
        return;
    }
    elemento.addEventListener("paste", function (evento) {
        var datos = (evento.clipboardData || window.clipboardData);
        if (!datos) {
            return;
        }
        var texto = datos.getData("text") || "";
        var limpio = limpiezaTexto(texto);
        if (elemento.type === "number") {
            evento.preventDefault();
            var base = (elemento.value || "").replace(/[^0-9.]/g, "");
            var resultado = (base + limpio).replace(/[^0-9.]/g, "");
            var partes = resultado.split(".");
            if (partes.length > 1) {
                resultado = partes[0] + "." + partes.slice(1).join("").substring(0, 2);
            }
            if (resultado.charAt(resultado.length - 1) === ".") {
                resultado = resultado.substring(0, resultado.length - 1);
            }
            elemento.value = resultado;
            return;
        }
        if (limpio !== texto) {
            evento.preventDefault();
            var inicio = elemento.selectionStart || 0;
            var fin = elemento.selectionEnd || 0;
            elemento.value = (elemento.value || "").substring(0, inicio) + limpio + (elemento.value || "").substring(fin);
            try {
                var nuevaPosicion = inicio + limpio.length;
                elemento.setSelectionRange(nuevaPosicion, nuevaPosicion);
            } catch (ex) {
                // Sin soporte de seleccion.
            }
        }
    });
}

// Bloquea las teclas que introducen notacion cientifica o signos en los
// campos numericos (e, E, +, -). El pegado tambien se limpia.
function bloquearNotacionCientifica(campo) {
    if (!campo) {
        return;
    }
    campo.addEventListener("keydown", function (evento) {
        if (esTeclaControl(evento)) {
            return;
        }
        var caracter = obtenerCaracter(evento);
        if (caracter !== "" && /[eE+\-]/.test(caracter)) {
            evento.preventDefault();
        }
    });
}

function prepararCampoLetras(id) {
    var campo = document.getElementById(id);
    if (!campo) {
        return;
    }
    campo.addEventListener("input", function () { sanitizarSoloLetras(campo); });
    campo.addEventListener("blur", function () {
        campo.value = (campo.value || "").replace(/\s{2,}/g, " ").trim();
    });
}

function prepararCampoDecimal(id, decimales) {
    var campo = document.getElementById(id);
    if (!campo) {
        return;
    }
    campo.addEventListener("input", function () {
        limpiarValor(campo, function (c) { return /[0-9.]/.test(c); }, { decimales: decimales });
    });
    interceptarPegado(campo, function (texto) {
        return texto.replace(/[^0-9.]/g, "");
    });
    bloquearNotacionCientifica(campo);
}

function prepararCampoEntero(id) {
    var campo = document.getElementById(id);
    if (!campo) {
        return;
    }
    campo.addEventListener("input", function () {
        limpiarValor(campo, function (c) { return /[0-9]/.test(c); });
    });
    interceptarPegado(campo, function (texto) {
        return texto.replace(/[^0-9]/g, "");
    });
    bloquearNotacionCientifica(campo);
}

function prepararCampoCedulaGeneral(id) {
    var campo = document.getElementById(id);
    if (!campo) {
        return;
    }
    campo.addEventListener("input", function () {
        if (campo.getAttribute("data-formato") === "panama") {
            formatearCedulaPanama(campo);
        } else {
            sanitizarSoloCedula(campo);
        }
        var valor = (campo.value || "").trim();
        marcarInvalido(campo, valor !== "" && !validarCedulaPanama(valor));
    });
    campo.addEventListener("blur", function () {
        if (campo.getAttribute("data-formato") === "panama") {
            formatearCedulaPanama(campo);
        }
        var valor = (campo.value || "").trim();
        marcarInvalido(campo, valor !== "" && !validarCedulaPanama(valor));
    });
}

function prepararCampoTelefonoGeneral(id) {
    var campo = document.getElementById(id);
    if (!campo) {
        return;
    }
    campo.addEventListener("input", function () {
        if (campo.getAttribute("data-formato") === "panama") {
            formatearTelefonoPanama(campo);
        } else {
            sanitizarSoloTelefono(campo);
        }
        var valor = (campo.value || "").trim();
        marcarInvalido(campo, valor !== "" && !validarTelefonoPanama(valor));
    });
    campo.addEventListener("blur", function () {
        if (campo.getAttribute("data-formato") === "panama") {
            formatearTelefonoPanama(campo);
        }
        var valor = (campo.value || "").trim();
        marcarInvalido(campo, valor !== "" && !validarTelefonoPanama(valor));
    });
}

function prepararCampoPatron(id, patron, mensajeError) {
    var campo = document.getElementById(id);
    if (!campo) {
        return;
    }
    var revisar = function () {
        var valor = (campo.value || "").trim();
        marcarInvalido(campo, valor !== "" && !patron.test(valor));
    };
    campo.addEventListener("input", revisar);
    campo.addEventListener("blur", revisar);
    if (mensajeError) {
        campo.setAttribute("title", mensajeError);
    }
}

function prepararCampoNumeroPrestamo(id) {
    prepararCampoPatron(id, /^PRST-\d{6}$/i, "Formato esperado: PRST-000001");
}

function prepararCampoUsuarioGeneral(id) {
    prepararCampoPatron(id, /^[a-zA-Z0-9._\-]+$/, "Solo letras, numeros, punto, guion o guion bajo.");
}

function prepararCampoEmailGeneral(id) {
    prepararCampoPatron(id, /^[^@\s]+@[^@\s]+\.[^@\s]{2,}$/, "Correo electronico no valido.");
}

// Aplica las restricciones segun el campo que este en la pagina actual.
function prepararRestriccionesCampo(id) {
    var letras = { txtNombre: true, txtSegundoNombre: true, txtApellidos: true, txtSegundoApellido: true, txtNombreCompleto: true };
    var decimales = { txtMonto: true, txtTasa: true, txtOtrosCargos: true, txtIngresos: true, txtMontoMinimo: true, txtMontoMaximo: true, txtTasaBase: true, txtComisionFija: true, txtComisionPorcentaje: true, txtGastosFijos: true, txtMontoAprobado: true, txtComisionAprobacion: true, txtGastosAprobacion: true };
    var enteros = { txtPlazo: true, txtPlazoMinimo: true, txtPlazoMaximo: true };

    if (letras[id]) {
        prepararCampoLetras(id);
    } else if (decimales[id]) {
        prepararCampoDecimal(id, 2);
    } else if (enteros[id]) {
        prepararCampoEntero(id);
    } else if (id === "txtCedula") {
        prepararCampoCedulaGeneral(id);
    } else if (id === "txtTelefono") {
        prepararCampoTelefonoGeneral(id);
    } else if (id === "txtNumeroPrestamo") {
        prepararCampoNumeroPrestamo(id);
    } else if (id === "txtUsuario") {
        prepararCampoUsuarioGeneral(id);
    } else if (id === "txtEmail") {
        prepararCampoEmailGeneral(id);
    }
}

// Proteccion contra doble envio: una vez que el formulario comienza a
// enviarse, se ignoran los clics posteriores hasta que la pagina se recargue
// (WebForms siempre responde el postback con una carga completa).
// Importante: NO se deshabilitan los botones, porque en WebForms el boton de
// envio debe viajar en el POST para que ASP.NET sepa que boton lo origino.
function bloquearDobleEnvio(formulario) {
    if (!formulario || formulario.getAttribute("data-bloqueo-envio") === "1") {
        return;
    }
    formulario.setAttribute("data-bloqueo-envio", "1");
    var enEnvio = false;
    formulario.addEventListener("submit", function () {
        enEnvio = true;
    });
    formulario.addEventListener("click", function (evento) {
        if (enEnvio) {
            evento.preventDefault();
            if (evento.stopImmediatePropagation) {
                evento.stopImmediatePropagation();
            }
            return false;
        }
    }, true);
}

// Se ejecuta en cada carga de pagina (incluye postbacks completos).
(function () {
    function iniciar() {
        prepararRestriccionesPagina();
        var formularios = document.getElementsByTagName("form");
        for (var f = 0; f < formularios.length; f++) {
            bloquearDobleEnvio(formularios[f]);
        }
    }
    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", iniciar);
    } else {
        iniciar();
    }
})();

function prepararRestriccionesPagina() {
    var ids = ["txtNombre", "txtSegundoNombre", "txtApellidos", "txtSegundoApellido", "txtNombreCompleto",
        "txtMonto", "txtTasa", "txtOtrosCargos", "txtIngresos", "txtMontoMinimo", "txtMontoMaximo", "txtTasaBase",
        "txtComisionFija", "txtComisionPorcentaje", "txtGastosFijos",
        "txtMontoAprobado", "txtComisionAprobacion", "txtGastosAprobacion",
        "txtPlazo", "txtPlazoMinimo", "txtPlazoMaximo",
        "txtCedula", "txtTelefono", "txtNumeroPrestamo", "txtUsuario", "txtEmail"];
    for (var i = 0; i < ids.length; i++) {
        prepararRestriccionesCampo(ids[i]);
    }
    prepararCalculoAprobacion();
    prepararCalculoTotalPago();
    prepararAyudaPlazo();
}
