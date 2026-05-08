@Code
    ViewData("Title") = UiStrings.Text("Home_PageTitle")
End Code

<main>
    <section class="hero-panel">
        <h1>@UiStrings.Text("Home_HeroTitle")</h1>
        <p class="lead mb-3">@UiStrings.Text("Home_Lead")</p>
        <a class="btn btn-light me-2" href="@Url.Action("Index", "Catalog")">@UiStrings.Text("Home_BtnCatalog")</a>
        <a class="btn btn-outline-light" href="@Url.Action("Login", "Account")">@UiStrings.Text("Home_BtnLogin")</a>
    </section>

    <div class="row g-3">
        <section class="col-md-4">
            <div class="feature-card">
                <h3>@UiStrings.Text("Home_FeatureClientsTitle")</h3>
                <p>@UiStrings.Text("Home_FeatureClientsBody")</p>
            </div>
        </section>
        <section class="col-md-4">
            <div class="feature-card">
                <h3>@UiStrings.Text("Home_FeatureProductsTitle")</h3>
                <p>@UiStrings.Text("Home_FeatureProductsBody")</p>
            </div>
        </section>
        <section class="col-md-4">
            <div class="feature-card">
                <h3>@UiStrings.Text("Home_FeaturePurchasesTitle")</h3>
                <p>@UiStrings.Text("Home_FeaturePurchasesBody")</p>
            </div>
        </section>
    </div>
</main>
