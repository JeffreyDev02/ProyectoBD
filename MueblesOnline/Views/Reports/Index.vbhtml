@Code
    ViewData("Title") = "Reportes"
End Code

<div class="card-surface">
    <h2 class="page-title">Reportes</h2>
    <p class="section-subtitle">Selecciona el tipo de reporte y ejecuta filtros en una sola pantalla.</p>

    <div class="report-grid">
        <section class="report-card">
            <h5>Ventas diarias por tipo</h5>
            @Using Html.BeginForm("SalesByType", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                    <div class="col-12"><input class="form-control" type="text" name="city" placeholder="Ciudad (opcional)" /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">Generar</button>
            End Using
        </section>

        <section class="report-card">
            <h5>Producto más vendido</h5>
            @Using Html.BeginForm("TopProduct", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                    <div class="col-12"><input class="form-control" type="text" name="city" placeholder="Ciudad (opcional)" /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">Generar</button>
            End Using
        </section>

        <section class="report-card">
            <h5>Compras por cliente</h5>
            @Using Html.BeginForm("PurchasesByClient", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="number" name="userId" placeholder="ID del cliente" required /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">Generar</button>
            End Using
        </section>

        <section class="report-card">
            <h5>Cierre de cajas</h5>
            <p class="product-meta">Consulta consolidada de cierres registrados.</p>
            <a class="btn btn-primary w-100" href="@Url.Action("CashClosures", "Reports")">Ver reporte</a>
        </section>

        <section class="report-card">
            <h5>Marketing - LTV</h5>
            @Using Html.BeginForm("MarketingLtv", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">Generar LTV</button>
            End Using
        </section>

        <section class="report-card">
            <h5>Marketing - Actividad</h5>
            @Using Html.BeginForm("MarketingActivity", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">Generar Actividad</button>
            End Using
        </section>

        <section class="report-card">
            <h5>Marketing - Retención</h5>
            @Using Html.BeginForm("MarketingRetention", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">Generar Retención</button>
            End Using
        </section>

        <section class="report-card">
            <h5>Marketing - Cohorte</h5>
            @Using Html.BeginForm("MarketingCohort", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">Generar Cohorte</button>
            End Using
        </section>

        <section class="report-card">
            <h5>Marketing - Remarketing</h5>
            <p class="product-meta small text-muted mb-2">Rendimiento por fuente de eventos (presencia web/app) y conversiones atribuidas.</p>
            @Using Html.BeginForm("MarketingRemarketing", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">Generar Remarketing</button>
            End Using
        </section>
    </div>
</div>
