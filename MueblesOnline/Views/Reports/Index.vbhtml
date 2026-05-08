@Code
    ViewData("Title") = UiStrings.Text("Report_PageTitle")
End Code

<div class="card-surface">
    <h2 class="page-title">@UiStrings.Text("Report_PageTitle")</h2>
    <p class="section-subtitle">@UiStrings.Text("Report_IndexSubtitle")</p>

    <div class="report-grid">
        <section class="report-card">
            <h5>@UiStrings.Text("Report_CardSalesByType")</h5>
            @Using Html.BeginForm("SalesByType", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                    <div class="col-12"><input class="form-control" type="text" name="city" placeholder="@UiStrings.Text("Report_PlaceholderCityOptional")" /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">@UiStrings.Text("Report_Generate")</button>
            End Using
        </section>

        <section class="report-card">
            <h5>@UiStrings.Text("Report_CardTopProduct")</h5>
            @Using Html.BeginForm("TopProduct", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                    <div class="col-12"><input class="form-control" type="text" name="city" placeholder="@UiStrings.Text("Report_PlaceholderCityOptional")" /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">@UiStrings.Text("Report_Generate")</button>
            End Using
        </section>

        <section class="report-card">
            <h5>@UiStrings.Text("Report_CardPurchasesByClient")</h5>
            @Using Html.BeginForm("PurchasesByClient", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="number" name="userId" placeholder="@UiStrings.Text("Report_PlaceholderClientId")" required /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">@UiStrings.Text("Report_Generate")</button>
            End Using
        </section>

        <section class="report-card">
            <h5>@UiStrings.Text("Report_CardCashClosures")</h5>
            <p class="product-meta">@UiStrings.Text("Report_CardCashClosuresDesc")</p>
            <a class="btn btn-primary w-100" href="@Url.Action("CashClosures", "Reports")">@UiStrings.Text("Report_ViewCashClosures")</a>
        </section>

        <section class="report-card">
            <h5>@UiStrings.Text("Report_CardMarketingLtv")</h5>
            @Using Html.BeginForm("MarketingLtv", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">@UiStrings.Text("Report_GenerateLtv")</button>
            End Using
        </section>

        <section class="report-card">
            <h5>@UiStrings.Text("Report_CardMarketingActivity")</h5>
            @Using Html.BeginForm("MarketingActivity", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">@UiStrings.Text("Report_GenerateActivity")</button>
            End Using
        </section>

        <section class="report-card">
            <h5>@UiStrings.Text("Report_CardMarketingRetention")</h5>
            @Using Html.BeginForm("MarketingRetention", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">@UiStrings.Text("Report_GenerateRetention")</button>
            End Using
        </section>

        <section class="report-card">
            <h5>@UiStrings.Text("Report_CardMarketingCohort")</h5>
            @Using Html.BeginForm("MarketingCohort", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">@UiStrings.Text("Report_GenerateCohort")</button>
            End Using
        </section>

        <section class="report-card">
            <h5>@UiStrings.Text("Report_CardMarketingRemarketing")</h5>
            <p class="product-meta small text-muted mb-2">@UiStrings.Text("Report_CardRemarketingHint")</p>
            @Using Html.BeginForm("MarketingRemarketing", "Reports", FormMethod.Get)
                @<div class="row g-2 mb-2">
                    <div class="col-12"><input class="form-control" type="date" name="startDate" required /></div>
                    <div class="col-12"><input class="form-control" type="date" name="endDate" required /></div>
                </div>
                @<button class="btn btn-primary w-100" type="submit">@UiStrings.Text("Report_GenerateRemarketing")</button>
            End Using
        </section>
    </div>
</div>
