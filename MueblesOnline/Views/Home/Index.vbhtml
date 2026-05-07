@Code
    ViewData("Title") = "Muebles Online"
End Code

<main>
    <section class="hero-panel">
        <h1>Muebles de los Alpes</h1>
        <p class="lead mb-3">Portal web de ventas con catálogo, carrito, pago simulado y reportes administrativos.</p>
        <a class="btn btn-light me-2" href="@Url.Action("Index", "Catalog")">Ver catálogo</a>
        <a class="btn btn-outline-light" href="@Url.Action("Login", "Account")">Ingresar</a>
    </section>

    <div class="row g-3">
        <section class="col-md-4">
            <div class="feature-card">
                <h3>Clientes</h3>
                <p>Registro, consulta, actualización y eliminación con reglas de negocio y validaciones.</p>
            </div>
        </section>
        <section class="col-md-4">
            <div class="feature-card">
                <h3>Productos</h3>
                <p>Gestión de catálogo, referencias únicas, precios y existencias desde Oracle.</p>
            </div>
        </section>
        <section class="col-md-4">
            <div class="feature-card">
                <h3>Compras</h3>
                <p>Flujo de carrito y checkout con orden, factura, descuento de inventario y correo de confirmación.</p>
            </div>
        </section>
    </div>
</main>
