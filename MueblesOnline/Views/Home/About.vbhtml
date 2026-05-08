@Code
    ViewData("Title") = UiStrings.Text("About_PageTitle")
End Code

<main aria-labelledby="title">
    <h2 id="title">@UiStrings.Text("About_PageTitle")</h2>
    <h3>@UiStrings.Text("About_Message")</h3>

    <p>@UiStrings.Text("About_Body")</p>
</main>
