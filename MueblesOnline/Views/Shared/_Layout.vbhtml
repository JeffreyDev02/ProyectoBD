<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>@ViewBag.Title - Muebles Online</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:ital,wght@0,400;0,500;0,600;0,700;1,400&display=swap" rel="stylesheet" />
    @Styles.Render("~/Content/css")
    @Scripts.Render("~/bundles/modernizr")
</head>
<body>
    @Code
        Dim authUser = TryCast(Session("AuthUser"), MueblesOnline.AuthenticatedUserViewModel)
        Dim isAdmin = authUser IsNot Nothing AndAlso AppCatalogSettings.IsAdministrator(authUser.RoleId, authUser.UserType)
        Dim purchaseSuccessOrderId = If(TempData("PurchaseSuccessOrderId"), Nothing)
        Dim purchaseSuccessTotal = TryCast(TempData("PurchaseSuccessTotal"), String)
        Dim purchaseSuccessLines = TryCast(TempData("PurchaseSuccessLines"), String())
    End Code
    <header class="top-nav">
        <div class="top-nav-inner">
            <a class="top-brand" href="@Url.Action("Index", "Home")">Muebles Online</a>
            <nav class="top-menu">
                <a class="top-link" href="@Url.Action("Index", "Home")">Inicio</a>
                <a class="top-link" href="@Url.Action("Index", "Catalog")">Catálogo</a>
                <a class="top-link" href="@Url.Action("Index", "Cart")">Carrito</a>
                @If Session("AuthUser") Is Nothing Then
                    @<a class="top-link" href="@Url.Action("Login", "Account")">Login</a>
                Else
                    @If isAdmin Then
                        @<div class="dropdown top-nav-group">
                            <button type="button" class="top-link top-link-dropdown dropdown-toggle" id="topMenuClients" data-bs-toggle="dropdown" aria-expanded="false">Clientes</button>
                            <ul class="dropdown-menu dropdown-menu-dark top-nav-dropdown-menu" aria-labelledby="topMenuClients">
                                <li><a class="dropdown-item" href="@Url.Action("Index", "Clients")">Administración de clientes</a></li>
                                <li><a class="dropdown-item" href="@Url.Action("Index", "ProfessionsAdmin")">Profesiones</a></li>
                            </ul>
                        </div>
                        @<a class="top-link" href="@Url.Action("Index", "UsersAdmin")">Usuarios</a>
                        @<div class="dropdown top-nav-group">
                            <button type="button" class="top-link top-link-dropdown dropdown-toggle" id="topMenuProducts" data-bs-toggle="dropdown" aria-expanded="false">Productos</button>
                            <ul class="dropdown-menu dropdown-menu-dark top-nav-dropdown-menu" aria-labelledby="topMenuProducts">
                                <li><a class="dropdown-item" href="@Url.Action("Index", "ProductsAdmin")">Administración de productos</a></li>
                                <li><a class="dropdown-item" href="@Url.Action("Index", "CategoriesAdmin")">Categorías</a></li>
                            </ul>
                        </div>
                        @<a class="top-link" href="@Url.Action("Index", "Prices")">Precios/Stock</a>
                        @<a class="top-link" href="@Url.Action("Index", "Reports")">Reportes</a>
                    End If
                    @<a class="top-link" href="@Url.Action("Profile", "Account")">Mi perfil</a>
                    @<a class="top-link" href="@Url.Action("ChangePassword", "Account")">Cambiar clave</a>
                    @<a class="top-link" href="@Url.Action("Logout", "Account")">Salir</a>
                End If
            </nav>
        </div>
    </header>
    <main class="page-main body-content">
        @If TempData("SuccessMessage") IsNot Nothing Then
            @<div class="alert alert-success mt-3">@TempData("SuccessMessage")</div>
        End If
        @If TempData("ErrorMessage") IsNot Nothing Then
            @<div class="alert alert-danger mt-3">@TempData("ErrorMessage")</div>
        End If
        @If TempData("InfoMessage") IsNot Nothing Then
            @<div class="alert alert-warning mt-3">@TempData("InfoMessage")</div>
        End If
        @RenderBody()
        <hr class="page-divider" />
        <footer class="site-footer text-center">
            <p>&copy; @DateTime.Now.Year · Muebles Online</p>
        </footer>
    </main>

    @Scripts.Render("~/bundles/jquery")
    @* Bootstrap dropdowns need Popper: load bundle explicitly (avoid stale ~/bundles/bootstrap resolving to bootstrap.js without Popper). *@
    <script src="@Url.Content("~/Scripts/bootstrap.bundle.min.js")" type="text/javascript"></script>
    <script type="text/javascript">
        (function () {
            // #region agent log
            function __navDdLog(message, data, hypothesisId) {
                fetch('http://127.0.0.1:7636/ingest/b575fad4-06d8-49ec-823b-2ccb4a00247b', { method: 'POST', headers: { 'Content-Type': 'application/json', 'X-Debug-Session-Id': 'b44066' }, body: JSON.stringify({ sessionId: 'b44066', location: '_Layout.vbhtml:navDd', message: message, data: data || {}, timestamp: Date.now(), hypothesisId: hypothesisId || 'H0', runId: 'nav-dd-verify' }) }).catch(function () { });
            }
            // #endregion
            __navDdLog('bootstrap probe', {
                hasWindowBootstrap: typeof window.bootstrap !== 'undefined',
                hasDropdown: typeof window.bootstrap !== 'undefined' && typeof window.bootstrap.Dropdown !== 'undefined',
                hasPopperGlobal: typeof window.Popper !== 'undefined'
            }, 'H1');
            try {
                var srcList = [];
                for (var si = 0; si < document.scripts.length; si++) {
                    var sc = document.scripts[si].src;
                    if (sc) { srcList.push(sc); }
                }
                __navDdLog('script tags', {
                    count: document.scripts.length,
                    withSrc: srcList,
                    bootstrapLoadsBundle: srcList.some(function (u) { return /bootstrap\.bundle(\.min)?\.js/i.test(u); })
                }, 'H1');
            } catch (e1) {
                __navDdLog('script enumeration error', { err: String(e1) }, 'H2');
            }
            window.addEventListener('error', function (ev) {
                __navDdLog('window.error', { message: String(ev.message || ''), file: String(ev.filename || ''), line: ev.lineno, col: ev.colno }, 'H2');
            });
            document.addEventListener('DOMContentLoaded', function () {
                var t = document.getElementById('topMenuClients');
                var ul = t ? t.nextElementSibling : null;
                var inner = document.querySelector('.top-nav-inner');
                var nav = document.querySelector('.top-menu');
                __navDdLog('toggle dom', {
                    toggleFound: !!t,
                    toggleTag: t ? t.tagName : null,
                    dataBsToggle: t ? t.getAttribute('data-bs-toggle') : null,
                    menuFound: !!(ul && ul.classList && ul.classList.contains('dropdown-menu')),
                    innerOverflow: inner ? window.getComputedStyle(inner).overflow : null,
                    navOverflow: nav ? window.getComputedStyle(nav).overflow : null
                }, 'H5');
                if (!t || !ul) { return; }
                t.addEventListener('click', function () {
                    window.setTimeout(function () {
                        var rect = ul.getBoundingClientRect();
                        __navDdLog('after clients toggle click', {
                            ariaExpanded: t.getAttribute('aria-expanded'),
                            menuHasShow: ul.classList.contains('show'),
                            menuDisplay: window.getComputedStyle(ul).display,
                            menuVisibility: window.getComputedStyle(ul).visibility,
                            menuOpacity: window.getComputedStyle(ul).opacity,
                            rectH: rect.height,
                            rectW: rect.width
                        }, 'H3');
                    }, 100);
                });
            });
        })();
    </script>
    @If purchaseSuccessOrderId IsNot Nothing Then
        @<div class="modal fade" id="purchaseSuccessModal" tabindex="-1" aria-labelledby="purchaseSuccessModalLabel" aria-hidden="true">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-header border-0 pb-0">
                        <h5 class="modal-title" id="purchaseSuccessModalLabel">COMPRA EXITOSA</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                    </div>
                    <div class="modal-body pt-2">
                        <p class="mb-1"><strong>Referencia:</strong> @purchaseSuccessOrderId</p>
                        <p class="mb-1"><strong>Valor:</strong> @purchaseSuccessTotal</p>
                        <p class="mb-1"><strong>Descripción:</strong></p>
                        @If purchaseSuccessLines IsNot Nothing AndAlso purchaseSuccessLines.Length > 0 Then
                            @<ul class="mb-0">
                                @For Each line In purchaseSuccessLines
                                    @<li>@line</li>
                                Next
                            </ul>
                        Else
                            @<p class="mb-0">Compra desde portal web.</p>
                        End If
                    </div>
                    <div class="modal-footer border-0 pt-0">
                        <button type="button" class="btn btn-primary" data-bs-dismiss="modal">Aceptar</button>
                    </div>
                </div>
            </div>
        </div>
        @<script type="text/javascript">
             (function () {
                 var modalEl = document.getElementById('purchaseSuccessModal');
                 if (!modalEl || typeof bootstrap === 'undefined' || !bootstrap.Modal) return;
                 var modal = bootstrap.Modal.getOrCreateInstance(modalEl);
                 modal.show();
             })();
        </script>
    End If
    @RenderSection("scripts", required:=False)
</body>
</html>
